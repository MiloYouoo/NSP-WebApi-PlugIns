using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan
{
    internal static class MesAlternativePlanMapper
    {
        private const string FixedAmount = "1";
        private const string DefaultUseUpperLimitRatio = "100";
        private const int FixedSpecificBom = 1;

        public static string GetBomId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FID", "BomId" };
            foreach (string key in keys)
            {
                try
                {
                    object val = entity[key];
                    if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                    {
                        return val.ToString();
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        public static string BuildPlanCode(string bomVersion, string childSeq)
        {
            if (string.IsNullOrWhiteSpace(bomVersion))
            {
                throw new InvalidOperationException("物料清单版本不能为空。");
            }

            if (string.IsNullOrWhiteSpace(childSeq))
            {
                throw new InvalidOperationException("物料清单子项行号不能为空。");
            }

            return bomVersion.Trim() + "_" + childSeq.Trim();
        }

        public static string ExtractBomMaterialCode(string bomNumber)
        {
            if (string.IsNullOrWhiteSpace(bomNumber))
            {
                return string.Empty;
            }

            string text = bomNumber.Trim();
            int versionIndex = text.IndexOf("_V", StringComparison.OrdinalIgnoreCase);
            return versionIndex > 0 ? text.Substring(0, versionIndex) : text;
        }

        public static MesAlternativePlanImportRequest Map(MesAlternativePlanDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Code))
            {
                throw new InvalidOperationException("替代方案编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("替代方案名称不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.BomVersion))
            {
                throw new InvalidOperationException("物料清单版本不能为空。");
            }

            if (row.MainItem == null || string.IsNullOrWhiteSpace(row.MainItem.MaterialNumber))
            {
                throw new InvalidOperationException("物料清单子项主物料不能为空，编码=" + row.Code);
            }

            if (row.SubItems == null || row.SubItems.Count == 0)
            {
                throw new InvalidOperationException("替代物料不能为空，编码=" + row.Code);
            }

            string planCode = row.Code.Trim();
            return new MesAlternativePlanImportRequest
            {
                Code = planCode,
                Name = row.Name.Trim(),
                BomMaterialCode = row.BomMaterialCode?.Trim() ?? string.Empty,
                BomVersion = row.BomVersion.Trim(),
                SubstitutionStrategy = MapSubstitutionStrategy(row.SubstitutionStrategy),
                SpecificBom = FixedSpecificBom,
                OriginalAlternativeMaterials = MapOriginalMaterial(planCode, row.MainItem),
                AlternativeMaterials = MapAlternativeMaterials(planCode, row.SubItems)
            };
        }

        private static IList<MesAlternativePlanOriginalMaterialItem> MapOriginalMaterial(
            string planCode,
            MesAlternativePlanMainItemDbRow mainItem)
        {
            return new List<MesAlternativePlanOriginalMaterialItem>
            {
                new MesAlternativePlanOriginalMaterialItem
                {
                    AlternativePlanCode = planCode,
                    OriginalAlternativeMaterialCode = mainItem.MaterialNumber.Trim(),
                    AmountNumerator = FixedAmount,
                    AmountDenominator = FixedAmount,
                    Unit = mainItem.UnitName?.Trim() ?? string.Empty
                }
            };
        }

        private static IList<MesAlternativePlanAlternativeMaterialItem> MapAlternativeMaterials(
            string planCode,
            IList<MesAlternativePlanSubItemDbRow> subItems)
        {
            var items = new List<MesAlternativePlanAlternativeMaterialItem>();
            foreach (MesAlternativePlanSubItemDbRow subItem in subItems)
            {
                if (string.IsNullOrWhiteSpace(subItem.MaterialNumber))
                {
                    throw new InvalidOperationException("替代物料编码不能为空，替代方案编码=" + planCode);
                }

                items.Add(new MesAlternativePlanAlternativeMaterialItem
                {
                    AlternativePlanCode = planCode,
                    AlternativeMaterialCode = subItem.MaterialNumber.Trim(),
                    AmountNumerator = FixedAmount,
                    AmountDenominator = FixedAmount,
                    Priority = string.IsNullOrWhiteSpace(subItem.Priority) ? "1" : subItem.Priority.Trim(),
                    Unit = subItem.UnitName?.Trim() ?? string.Empty,
                    UseUpperLimitRatio = DefaultUseUpperLimitRatio
                });
            }

            return items;
        }

        private static string MapSubstitutionStrategy(string replacePolicy)
        {
            if (string.IsNullOrWhiteSpace(replacePolicy))
            {
                return string.Empty;
            }

            string text = replacePolicy.Trim();
            switch (text)
            {
                case "混用替代":
                case "整批替代":
                case "手工替代":
                case "整批+混用替代":
                    return text;
            }

            if (TryParseReplacePolicyValue(text, out int policyValue))
            {
                switch (policyValue)
                {
                    case 1:
                        return "混用替代";
                    case 2:
                        return "整批替代";
                    case 3:
                        return "手工替代";
                    case 4:
                        return "整批+混用替代";
                }
            }

            throw new InvalidOperationException("无法识别替代策略显示名称，FREPLACEPOLICY=" + text);
        }

        private static bool TryParseReplacePolicyValue(string text, out int policyValue)
        {
            policyValue = 0;
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out policyValue))
            {
                return true;
            }

            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal decimalValue))
            {
                policyValue = Convert.ToInt32(decimalValue);
                return true;
            }

            return false;
        }
    }
}
