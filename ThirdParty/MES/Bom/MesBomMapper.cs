using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom
{
    internal static class MesBomMapper
    {
        private const string FixedProductRate = "130";
        private const int CreateStatus = 0;
        private const int UpdateStatus = 1;
        private const int FixedDefaultVersion = 1;
        private const string FixedInputProcessNum = "10";
        private const string FixedInputBoundType = "比例";
        private const string FixedLowerLimit = "0";
        private const string FixedUpperLimit = "50";
        private const string FixedFeedingControlLineSeq = "1";
        private const int InputMaterialSeqStart = 10;
        private const int InputMaterialSeqStep = 10;
        private const int InputMaterialLineSeqBase = 1000;
        private const string NoIssueType = "7";
        private const int PickModeIssue = 1;
        private const int PickModeNoIssue = 2;
        private const int SpecificProcessInputYes = 1;
        private const int SpecificProcessInputNo = 0;

        private static readonly int[] FixedReportingMethods = { 1, 3, 5, 6 };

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

        /// <summary>非虚拟件物料清单新增请求体映射。</summary>
        public static MesBomImportRequest MapCreateNonVirtual(MesBomDbRow row)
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

            if (string.IsNullOrWhiteSpace(row.UnitName))
            {
                throw new InvalidOperationException("父项单位名称不能为空。");
            }

            if (row.Children == null || row.Children.Count == 0)
            {
                throw new InvalidOperationException("物料清单无标准件子项，无法同步至 MES。");
            }

            string bomVersion = row.Number.Trim();
            return MapNonVirtualRequest(row, bomVersion, isUpdate: false);
        }

        /// <summary>虚拟件物料清单新增请求体映射。</summary>
        public static MesBomVirtualImportRequest MapCreateVirtual(MesBomDbRow row)
        {
            return MapVirtualRequest(row, isUpdate: false);
        }

        /// <summary>虚拟件物料清单更新请求体映射。</summary>
        public static MesBomVirtualImportRequest MapUpdateVirtual(MesBomDbRow row)
        {
            return MapVirtualRequest(row, isUpdate: true);
        }

        private static MesBomImportRequest MapNonVirtualRequest(MesBomDbRow row, string bomVersion, bool isUpdate)
        {
            var request = new MesBomImportRequest
            {
                MaterialCode = row.MaterialNumber.Trim(),
                Unit = row.UnitName.Trim(),
                Version = bomVersion,
                DefaultVersion = FixedDefaultVersion,
                ProductRate = FixedProductRate,
                ReportingMethods = FixedReportingMethods,
                Status = isUpdate ? UpdateStatus : CreateStatus,
                CustomFields = MapCustomFields(row),
                BomInputMaterials = MapInputMaterials(row.Children, isUpdate)
            };

            if (!string.IsNullOrWhiteSpace(row.ProcessRouteNumber))
            {
                request.ProcessRoute = row.ProcessRouteNumber.Trim();
            }

            return request;
        }

        private static MesBomVirtualImportRequest MapVirtualRequest(MesBomDbRow row, bool isUpdate)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            ValidateVirtualRow(row);

            string bomVersion = row.Number.Trim();
            return new MesBomVirtualImportRequest
            {
                MaterialCode = row.MaterialNumber.Trim(),
                Unit = row.UnitName.Trim(),
                Version = bomVersion,
                DefaultVersion = FixedDefaultVersion,
                Status = isUpdate ? UpdateStatus : CreateStatus,
                CustomFields = MapCustomFields(row),
                BomInputMaterials = MapVirtualInputMaterials(row.Children)
            };
        }

        private static void ValidateVirtualRow(MesBomDbRow row)
        {
            if (string.IsNullOrWhiteSpace(row.MaterialNumber))
            {
                throw new InvalidOperationException("物料编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("物料清单编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.UnitName))
            {
                throw new InvalidOperationException("父项单位名称不能为空。");
            }

            if (row.Children == null || row.Children.Count == 0)
            {
                throw new InvalidOperationException("物料清单无标准件子项，无法同步至 MES。");
            }
        }

        /// <summary>
        /// 非虚拟件物料清单更新：业务字段取自金蝶，MES 已有控件类字段从详情接口合并，避免传空覆盖。
        /// </summary>
        public static MesBomImportRequest MapUpdateNonVirtual(MesBomDbRow row, MesBomDetailSnapshot detail)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (detail == null)
            {
                throw new ArgumentNullException(nameof(detail));
            }

            if (string.IsNullOrWhiteSpace(row.MaterialNumber))
            {
                throw new InvalidOperationException("物料编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("物料清单编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.UnitName))
            {
                throw new InvalidOperationException("父项单位名称不能为空。");
            }

            if (row.Children == null || row.Children.Count == 0)
            {
                throw new InvalidOperationException("物料清单无标准件子项，无法同步至 MES。");
            }

            string bomVersion = row.Number.Trim();
            bool hasProcessRoute = !string.IsNullOrWhiteSpace(detail.ProcessRouteCode);
            MesBomImportRequest request = MapNonVirtualRequest(row, bomVersion, isUpdate: true);
            if (hasProcessRoute)
            {
                MergeDetailFields(request, detail);
            }
            else
            {
                ApplyNoProcessRouteUpdate(request);
            }

            return request;
        }

        /// <summary>
        /// 更新时查不到工艺路线：不传标黄字段 reportingMethods，状态传 0（不启用），
        /// 且不传工艺相关查询字段，缩减 JSON。
        /// </summary>
        private static void ApplyNoProcessRouteUpdate(MesBomImportRequest request)
        {
            request.Status = CreateStatus;
            request.ReportingMethods = null;
            request.ProcessRoute = null;
            request.WorkReportSopControlCode = null;

            if (request.BomInputMaterials == null)
            {
                return;
            }

            foreach (MesBomInputMaterialItem input in request.BomInputMaterials)
            {
                input.InputProcessNum = null;
                input.WeighingSchemeCode = null;

                if (input.BomInputMaterialLines == null)
                {
                    continue;
                }

                foreach (MesBomInputMaterialLineItem line in input.BomInputMaterialLines)
                {
                    line.InputProcessNum = null;
                    line.WeighingSchemeCode = null;

                    if (line.BomFeedingControls == null)
                    {
                        continue;
                    }

                    foreach (MesBomFeedingControlItem control in line.BomFeedingControls)
                    {
                        control.InputSopControlCode = null;
                    }
                }
            }
        }

        private static void MergeDetailFields(MesBomImportRequest request, MesBomDetailSnapshot detail)
        {
            if (!string.IsNullOrWhiteSpace(detail.ProcessRouteCode))
            {
                request.ProcessRoute = detail.ProcessRouteCode.Trim();
            }

            if (!string.IsNullOrWhiteSpace(detail.WorkReportSopControlCode))
            {
                request.WorkReportSopControlCode = detail.WorkReportSopControlCode.Trim();
            }

            if (request.BomInputMaterials == null || detail.InputMaterialsByMaterialCode == null)
            {
                return;
            }

            foreach (MesBomInputMaterialItem input in request.BomInputMaterials)
            {
                if (string.IsNullOrWhiteSpace(input.MaterialCode))
                {
                    continue;
                }

                if (!detail.InputMaterialsByMaterialCode.TryGetValue(
                        input.MaterialCode.Trim(),
                        out MesBomDetailInputMaterialSnapshot snapshot))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(snapshot.WeighingSchemeCode))
                {
                    input.WeighingSchemeCode = snapshot.WeighingSchemeCode.Trim();
                }

                if (input.BomInputMaterialLines == null)
                {
                    continue;
                }

                foreach (MesBomInputMaterialLineItem line in input.BomInputMaterialLines)
                {
                    if (!string.IsNullOrWhiteSpace(snapshot.WeighingSchemeCode))
                    {
                        line.WeighingSchemeCode = snapshot.WeighingSchemeCode.Trim();
                    }

                    if (line.BomFeedingControls == null || string.IsNullOrWhiteSpace(snapshot.InputSopControlCode))
                    {
                        continue;
                    }

                    foreach (MesBomFeedingControlItem control in line.BomFeedingControls)
                    {
                        control.InputSopControlCode = snapshot.InputSopControlCode.Trim();
                    }
                }
            }
        }

        private static IList<MesBomCustomFieldItem> MapCustomFields(MesBomDbRow row)
        {
            return new List<MesBomCustomFieldItem>
            {
                new MesBomCustomFieldItem
                {
                    FieldCode = MesBomCustomFieldCodes.CommerceBom,
                    FieldValue = MapCheckbox(row.IsDsscdd)
                },
                new MesBomCustomFieldItem
                {
                    FieldCode = MesBomCustomFieldCodes.CircularBom,
                    FieldValue = MapCheckbox(row.IsNspSfxh)
                }
            };
        }

        private static IList<MesBomInputMaterialItem> MapInputMaterials(
            IList<MesBomChildDbRow> children,
            bool isUpdate)
        {
            var items = new List<MesBomInputMaterialItem>();
            int materialIndex = 0;
            foreach (MesBomChildDbRow child in children)
            {
                if (string.IsNullOrWhiteSpace(child.MaterialNumber))
                {
                    throw new InvalidOperationException("子项物料编码不能为空。");
                }

                if (string.IsNullOrWhiteSpace(child.UnitName))
                {
                    throw new InvalidOperationException(
                        "子项物料单位名称不能为空，物料编码=" + child.MaterialNumber.Trim());
                }

                materialIndex++;

                int materialSeqValue = FormatInputMaterialSeqValue(materialIndex);
                string materialSeq = materialSeqValue.ToString(CultureInfo.InvariantCulture);
                string lineSeq = (InputMaterialLineSeqBase + materialSeqValue)
                    .ToString(CultureInfo.InvariantCulture);
                string materialCode = child.MaterialNumber.Trim();
                string numerator = FormatAmount(child.Numerator);
                string denominator = FormatAmount(child.Denominator);
                string lossRate = FormatAmount(child.ScrapRate);
                int pickMode = MapPickMode(child.IssueType);

                var inputItem = new MesBomInputMaterialItem
                {
                    Seq = materialSeq,
                    MaterialCode = materialCode,
                    Unit = child.UnitName.Trim(),
                    SpecificProcessInput = MapSpecificProcessInput(child.IssueType),
                    InputAmountNumerator = numerator,
                    InputAmountDenominator = denominator,
                    LossRate = lossRate,
                    PickMode = pickMode
                };

                // 不领料（pickMode=2）不传 bomInputMaterialLines；领料才组明细行。
                if (pickMode != PickModeNoIssue)
                {
                    inputItem.BomInputMaterialLines = new List<MesBomInputMaterialLineItem>
                    {
                        new MesBomInputMaterialLineItem
                        {
                            Seq = lineSeq,
                            MaterialCode = materialCode,
                            InputAmountNumerator = numerator,
                            BomFeedingControls = new List<MesBomFeedingControlItem>
                            {
                                new MesBomFeedingControlItem
                                {
                                    LineSeq = FixedFeedingControlLineSeq,
                                    InputAmountNumerator = numerator,
                                    InputBoundType = FixedInputBoundType,
                                    LowerLimit = FixedLowerLimit,
                                    UpperLimit = FixedUpperLimit
                                }
                            }
                        }
                    };
                }

                if (isUpdate)
                {
                    inputItem.InputProcessNum = FixedInputProcessNum;
                    if (inputItem.BomInputMaterialLines != null && inputItem.BomInputMaterialLines.Count > 0)
                    {
                        inputItem.BomInputMaterialLines[0].InputProcessNum = FixedInputProcessNum;
                    }
                }

                items.Add(inputItem);
            }

            return items;
        }

        private static string FormatInputMaterialSeq(int materialIndex)
        {
            return FormatInputMaterialSeqValue(materialIndex).ToString(CultureInfo.InvariantCulture);
        }

        private static int FormatInputMaterialSeqValue(int materialIndex)
        {
            return InputMaterialSeqStart + (materialIndex - 1) * InputMaterialSeqStep;
        }

        /// <summary>
        /// 领料方式：物料生产页签发料方式 FISSUETYPE=7（不发料）→ 2（不领料），其余 → 1（领料）。
        /// </summary>
        private static int MapPickMode(string issueType)
        {
            return IsNoIssueType(issueType) ? PickModeNoIssue : PickModeIssue;
        }

        /// <summary>
        /// 是否指定工序：发料方式为不发料（7）→ 0，其余 → 1。新建与修改均传。
        /// </summary>
        private static int MapSpecificProcessInput(string issueType)
        {
            return IsNoIssueType(issueType) ? SpecificProcessInputNo : SpecificProcessInputYes;
        }

        private static bool IsNoIssueType(string issueType)
        {
            return string.Equals(issueType?.Trim(), NoIssueType, StringComparison.OrdinalIgnoreCase);
        }

        private static IList<MesBomVirtualInputMaterialItem> MapVirtualInputMaterials(
            IList<MesBomChildDbRow> children)
        {
            var items = new List<MesBomVirtualInputMaterialItem>();
            int materialIndex = 0;
            foreach (MesBomChildDbRow child in children)
            {
                if (string.IsNullOrWhiteSpace(child.MaterialNumber))
                {
                    throw new InvalidOperationException("子项物料编码不能为空。");
                }

                if (string.IsNullOrWhiteSpace(child.UnitName))
                {
                    throw new InvalidOperationException(
                        "子项物料单位名称不能为空，物料编码=" + child.MaterialNumber.Trim());
                }

                materialIndex++;
                items.Add(new MesBomVirtualInputMaterialItem
                {
                    Seq = FormatInputMaterialSeq(materialIndex),
                    MaterialCode = child.MaterialNumber.Trim(),
                    Unit = child.UnitName.Trim(),
                    InputAmountNumerator = FormatAmount(child.Numerator),
                    InputAmountDenominator = FormatAmount(child.Denominator)
                });
            }

            return items;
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
