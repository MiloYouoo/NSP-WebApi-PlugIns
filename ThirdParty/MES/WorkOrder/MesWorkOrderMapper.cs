using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder
{
    internal static class MesWorkOrderMapper
    {
        private const int FixedWorkOrderType = 1;
        private const string FixedPriority = "1";
        private const int FixedStatus = 1;
        private const int FixedUseBomFlag = 1;
        private const string FixedLineSeq = "0";
        private const int FixedMainFlag = 1;
        private const string FixedYesFlag = "是";

        public static string GetBillId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FID", "BillId" };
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

        public static MesWorkOrderImportRequest Map(MesWorkOrderDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.BillNo))
            {
                throw new InvalidOperationException("计划订单编号不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.MaterialCode))
            {
                throw new InvalidOperationException("主物料编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.ProductionDepartmentCode))
            {
                throw new InvalidOperationException("生产车间部门编码不能为空。");
            }

            if (row.FirmStartDate == DateTime.MinValue)
            {
                throw new InvalidOperationException("确认采购/生产日期不能为空。");
            }

            if (row.FirmFinishDate == DateTime.MinValue)
            {
                throw new InvalidOperationException("确认到货/完工日期不能为空。");
            }

            if (IsSameDateTimeToSecond(row.FirmStartDate, row.FirmFinishDate))
            {
                throw new InvalidOperationException("确认到货/完工日期不能等于确认采购/生产日期。");
            }

            return new MesWorkOrderImportRequest
            {
                Code = row.BillNo.Trim(),
                WorkOrderType = FixedWorkOrderType,
                PlanFinishTime = ToUnixTimeMilliseconds(row.FirmFinishDate),
                PlanStartTime = ToUnixTimeMilliseconds(row.FirmStartDate),
                Priority = FixedPriority,
                ProductionDepartmentCode = row.ProductionDepartmentCode.Trim(),
                Remark = row.Remark?.Trim() ?? string.Empty,
                Status = FixedStatus,
                UseBomFlag = FixedUseBomFlag,
                CustomFields = MapCustomFields(row),
                OutputMaterialOpenCOs = MapOutputMaterials(row)
            };
        }

        private static IList<MesWorkOrderCustomFieldItem> MapCustomFields(MesWorkOrderDbRow row)
        {
            return new List<MesWorkOrderCustomFieldItem>
            {
                new MesWorkOrderCustomFieldItem
                {
                    FieldCode = MesWorkOrderCustomFieldCodes.CommerceBom,
                    FieldValue = MapCheckbox(row.IsCommerceBom)
                },
                new MesWorkOrderCustomFieldItem
                {
                    FieldCode = MesWorkOrderCustomFieldCodes.CircularBom,
                    FieldValue = false
                },
                new MesWorkOrderCustomFieldItem
                {
                    FieldCode = MesWorkOrderCustomFieldCodes.ReqDoc,
                    FieldValue = row.SaleOrderNo?.Trim() ?? string.Empty
                },
                new MesWorkOrderCustomFieldItem
                {
                    FieldCode = MesWorkOrderCustomFieldCodes.ReqLine,
                    FieldValue = row.SaleOrderEntrySeq?.Trim() ?? string.Empty
                }
            };
        }

        private static IList<MesWorkOrderOutputMaterialItem> MapOutputMaterials(MesWorkOrderDbRow row)
        {
            return new List<MesWorkOrderOutputMaterialItem>
            {
                new MesWorkOrderOutputMaterialItem
                {
                    LineSeq = FixedLineSeq,
                    MainFlag = FixedMainFlag,
                    MaterialCode = row.MaterialCode.Trim(),
                    PlannedAmount = FormatQty(row.OrderQty),
                    UnitName = row.UnitName?.Trim() ?? string.Empty,
                    Remark = string.Empty,
                    Version = row.BomNumber?.Trim() ?? string.Empty,
                    AutoWarehousingFlag = FixedYesFlag,
                    Warehousing = FixedYesFlag
                }
            };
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

        private static string FormatQty(decimal qty)
        {
            if (qty == decimal.Truncate(qty))
            {
                return ((long)qty).ToString(CultureInfo.InvariantCulture);
            }

            return qty.ToString("0.####", CultureInfo.InvariantCulture);
        }

        private static bool IsSameDateTimeToSecond(DateTime left, DateTime right)
        {
            DateTime leftSecond = new DateTime(
                left.Year, left.Month, left.Day, left.Hour, left.Minute, left.Second);
            DateTime rightSecond = new DateTime(
                right.Year, right.Month, right.Day, right.Hour, right.Minute, right.Second);
            return leftSecond == rightSecond;
        }

        private static long ToUnixTimeMilliseconds(DateTime dateTime)
        {
            DateTime utc = dateTime.Kind == DateTimeKind.Utc
                ? dateTime
                : dateTime.ToUniversalTime();
            return (long)(utc - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
        }
    }
}
