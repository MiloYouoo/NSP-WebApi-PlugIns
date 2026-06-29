using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom
{
    internal static class MesBomMapper
    {
        private const string FixedStatus = "0";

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

        public static MesBomImportRequest Map(MesBomDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.MaterialNumber))
            {
                throw new InvalidOperationException("物料编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("物料清单编码不能为空。");
            }

            if (row.Children == null || row.Children.Count == 0)
            {
                throw new InvalidOperationException("物料清单无标准件子项，无法同步至 MES。");
            }

            return new MesBomImportRequest
            {
                MaterialCode = row.MaterialNumber.Trim(),
                Version = row.Number.Trim(),
                ProductRate = MapProductRate(row.YieldRate),
                CustomFields = MapCustomFields(row),
                Status = FixedStatus,
                BomInputMaterials = MapInputMaterials(row.Children)
            };
        }

        private static IList<MesBomCustomFieldItem> MapCustomFields(MesBomDbRow row)
        {
            return new List<MesBomCustomFieldItem>
            {
                new MesBomCustomFieldItem
                {
                    FieldCode = MesBomCustomFieldCodes.ListType,
                    FieldValue = MapCheckbox(row.IsDsscdd)
                },
                new MesBomCustomFieldItem
                {
                    FieldCode = MesBomCustomFieldCodes.CommerceType,
                    FieldValue = MapCheckbox(row.IsNspSfxh)
                }
            };
        }

        private static IList<MesBomInputMaterialItem> MapInputMaterials(IList<MesBomChildDbRow> children)
        {
            var items = new List<MesBomInputMaterialItem>();
            foreach (MesBomChildDbRow child in children)
            {
                if (string.IsNullOrWhiteSpace(child.MaterialNumber))
                {
                    throw new InvalidOperationException("子项物料编码不能为空。");
                }

                items.Add(new MesBomInputMaterialItem
                {
                    Seq = child.Seq?.Trim() ?? string.Empty,
                    MaterialCode = child.MaterialNumber.Trim(),
                    InputAmountNumerator = FormatAmount(child.Numerator),
                    InputAmountDenominator = FormatAmount(child.Denominator),
                    LossRate = FormatAmount(child.ScrapRate)
                });
            }

            return items;
        }

        private static string MapProductRate(string yieldRate)
        {
            if (string.IsNullOrWhiteSpace(yieldRate))
            {
                return "0";
            }

            if (decimal.TryParse(yieldRate.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value) ||
                decimal.TryParse(yieldRate.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out value))
            {
                return FormatAmount(value);
            }

            return yieldRate.Trim();
        }

        private static bool MapCheckbox(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string text = value.Trim();
            return text == "1" ||
                   text.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                   text.Equals("Y", StringComparison.OrdinalIgnoreCase);
        }

        private static string FormatAmount(decimal value)
        {
            if (value == decimal.Truncate(value))
            {
                return value.ToString("0.0", CultureInfo.InvariantCulture);
            }

            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }
    }
}
