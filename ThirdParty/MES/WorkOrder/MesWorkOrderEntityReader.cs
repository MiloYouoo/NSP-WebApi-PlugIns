using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder
{
    /// <summary>从计划订单实体读取 MES 同步所需数据。</summary>
    internal static class MesWorkOrderEntityReader
    {
        private static readonly string[] BomCollectionKeys =
        {
            "PlanBomEntity",
            "FPlanBomEntity",
            "PlanBOM",
            "PlanBom",
            "TB_PROPLANBOM"
        };

        public static MesWorkOrderDbRow ReadPlanOrderRow(DynamicObject billEntity)
        {
            if (billEntity == null)
            {
                throw new InvalidOperationException("计划订单实体为空。");
            }

            string billId = MesWorkOrderMapper.GetBillId(billEntity);
            string billNo = ReadString(billEntity, "BillNo", "FBillNo");
            string remark = ReadRemark(billEntity);
            DateTime firmStartDate = ReadDateTime(billEntity, "FirmStartDate", "FFirmStartDate");
            DateTime firmFinishDate = ReadDateTime(billEntity, "FirmFinishDate", "FFirmFinishDate");
            string prdDeptId = ReadBaseId(billEntity, "PrdDeptId", "FPrdDeptId", "FPRDDEPTID");
            string productionDepartmentCode = ReadBaseNumber(
                billEntity, "PrdDeptId", "FPrdDeptId", "FPRDDEPTID");
            string isCommerceBom = ReadCheckbox(billEntity, "F_DSSCDD", "F_DSSCDD");
            string saleOrderNo = ReadString(billEntity, "SaleOrderNo", "FSaleOrderNo");
            string saleOrderEntrySeq = ReadSeq(billEntity, "SaleOrderEntrySeq", "FSaleOrderEntrySeq");
            string materialCode = ReadBaseNumber(billEntity, "MaterialId", "FMaterialId", "MaterialID");
            decimal orderQty = ReadDecimal(billEntity, "FirmQty", "FFirmQty", "FFIRMQTY", "OrderQty", "FOrderQty");
            string unitName = ReadUnitName(billEntity);
            string bomNumber = ReadBaseNumber(billEntity, "BomId", "FBomId", "BomID");

            if (string.IsNullOrWhiteSpace(billNo))
            {
                throw new InvalidOperationException("计划订单编号为空，无法同步。");
            }

            return new MesWorkOrderDbRow
            {
                BillId = billId,
                BillNo = billNo,
                Remark = remark,
                FirmStartDate = firmStartDate,
                FirmFinishDate = firmFinishDate,
                PrdDeptId = prdDeptId,
                ProductionDepartmentCode = productionDepartmentCode,
                IsCommerceBom = isCommerceBom,
                SaleOrderNo = saleOrderNo,
                SaleOrderEntrySeq = saleOrderEntrySeq,
                MaterialCode = materialCode,
                OrderQty = orderQty,
                UnitName = unitName,
                BomNumber = bomNumber
            };
        }

        private static string ReadRemark(DynamicObject billEntity)
        {
            string headerRemark = ReadString(
                billEntity, "Description", "FDescription", "Remark", "FRemark", "Note", "FNote");
            if (!string.IsNullOrWhiteSpace(headerRemark))
            {
                return headerRemark;
            }

            DynamicObjectCollection bomEntries = GetBomCollection(billEntity);
            if (bomEntries == null || bomEntries.Count == 0)
            {
                return string.Empty;
            }

            return ReadString(
                bomEntries[0],
                "DescriptionChild",
                "FDescriptionChild",
                "Description",
                "FDescription",
                "Remark",
                "FRemark");
        }

        private static DynamicObjectCollection GetBomCollection(DynamicObject billEntity)
        {
            foreach (string key in BomCollectionKeys)
            {
                try
                {
                    var collection = billEntity[key] as DynamicObjectCollection;
                    if (collection != null && collection.Count > 0)
                    {
                        return collection;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return null;
        }

        private static string ReadUnitName(DynamicObject row)
        {
            string[] keys = { "UnitId", "FUnitId", "UnitID", "FUnitID" };
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val is DynamicObject unit)
                    {
                        string name = ReadString(unit, "Name", "FName");
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            return name;
                        }

                        string number = ReadString(unit, "Number", "FNumber");
                        if (!string.IsNullOrWhiteSpace(number))
                        {
                            return number;
                        }
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static string ReadSeq(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val == null)
                    {
                        continue;
                    }

                    string text = val.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(text) && text != "0")
                    {
                        return text;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static string ReadCheckbox(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val == null)
                    {
                        continue;
                    }

                    if (val is bool boolVal)
                    {
                        return boolVal ? "1" : "0";
                    }

                    string text = val.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        return text;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return "0";
        }

        private static string ReadBaseId(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val == null)
                    {
                        continue;
                    }

                    if (val is DynamicObject dyn)
                    {
                        object id = dyn["Id"] ?? dyn["id"] ?? dyn["FDEPTID"];
                        if (id != null && !string.IsNullOrWhiteSpace(id.ToString()))
                        {
                            return id.ToString();
                        }
                    }

                    string text = val.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(text) && text != "0")
                    {
                        return text;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static string ReadBaseNumber(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    string number = ReadNumberFromValue(val);
                    if (!string.IsNullOrWhiteSpace(number))
                    {
                        return number;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static string ReadString(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                    {
                        return val.ToString().Trim();
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static decimal ReadDecimal(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val == null)
                    {
                        continue;
                    }

                    if (val is decimal decVal)
                    {
                        return decVal;
                    }

                    if (decimal.TryParse(
                        val.ToString(),
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out decimal result))
                    {
                        return result;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return 0m;
        }

        private static DateTime ReadDateTime(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val == null)
                    {
                        continue;
                    }

                    if (val is DateTime dateVal)
                    {
                        return dateVal;
                    }

                    if (DateTime.TryParse(val.ToString(), out DateTime result))
                    {
                        return result;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return DateTime.MinValue;
        }

        private static string ReadNumberFromValue(object val)
        {
            if (val == null)
            {
                return string.Empty;
            }

            if (val is DynamicObject dyn)
            {
                object number = dyn["Number"] ?? dyn["FNumber"];
                return number?.ToString() ?? string.Empty;
            }

            if (val is string text && !string.IsNullOrWhiteSpace(text))
            {
                return text;
            }

            return string.Empty;
        }
    }
}
