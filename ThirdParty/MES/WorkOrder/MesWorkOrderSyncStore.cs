using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Department;
using NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto;
using System;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder
{
    /// <summary>计划订单库表读写。扩展表/子表字段单独查询，避免主表列不存在。</summary>
    internal static class MesWorkOrderSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string AuditedStatus = "C";

        public static MesWorkOrderDbRow Load(Context ctx, string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
            {
                throw new InvalidOperationException("计划订单内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT P.FID AS BillId, P.FBILLNO AS BillNo, " +
                "P.FFIRMSTARTDATE AS FirmStartDate, P.FFIRMFINISHDATE AS FirmFinishDate, " +
                "ISNULL(CONVERT(VARCHAR(20), P.FPRDDEPTID), '0') AS PrdDeptId, " +
                "ISNULL(D.FNUMBER, '') AS ProductionDepartmentCode, " +
                "ISNULL(CONVERT(VARCHAR(10), P.F_DSSCDD), '0') AS IsCommerceBom, " +
                "ISNULL(M.FNUMBER, '') AS MaterialCode, ISNULL(P.FFIRMQTY, 0) AS OrderQty, " +
                "P.FUNITID AS UnitId, ISNULL(B.FNUMBER, '') AS BomNumber " +
                "FROM {0} P " +
                "LEFT JOIN T_BD_DEPARTMENT D ON P.FPRDDEPTID = D.FDEPTID " +
                "LEFT JOIN T_BD_MATERIAL M ON P.FMATERIALID = M.FMATERIALID " +
                "LEFT JOIN T_ENG_BOM B ON P.FBOMID = B.FID " +
                "WHERE P.FID = {1}",
                MesWorkOrderFormConfig.HeadTable,
                billId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到计划订单数据，FID=" + billId);
            }

            DynamicObject row = rows[0];
            string unitId = ReadString(row, "UnitId");
            return new MesWorkOrderDbRow
            {
                BillId = ReadString(row, "BillId"),
                BillNo = ReadString(row, "BillNo"),
                Remark = LoadRemark(ctx, billId),
                FirmStartDate = ReadDateTime(row, "FirmStartDate"),
                FirmFinishDate = ReadDateTime(row, "FirmFinishDate"),
                PrdDeptId = ReadString(row, "PrdDeptId"),
                ProductionDepartmentCode = ReadString(row, "ProductionDepartmentCode"),
                IsCommerceBom = ReadString(row, "IsCommerceBom"),
                SaleOrderNo = LoadSaleOrderNo(ctx, billId),
                SaleOrderEntrySeq = LoadSaleOrderEntrySeq(ctx, billId),
                MaterialCode = ReadString(row, "MaterialCode"),
                OrderQty = ReadDecimal(row, "OrderQty"),
                UnitName = LoadUnitName(ctx, unitId, localeId),
                BomNumber = ReadString(row, "BomNumber")
            };
        }

        private static string LoadSaleOrderNo(Context ctx, string billId)
        {
            return QueryHeadExtString(ctx, billId, "FSALEORDERNO");
        }

        private static string LoadSaleOrderEntrySeq(Context ctx, string billId)
        {
            string seq = QueryHeadExtString(ctx, billId, "FSALEORDERENTRYSEQ");
            if (seq == "0")
            {
                return string.Empty;
            }

            return seq;
        }

        private static string LoadRemark(Context ctx, string billId)
        {
            string bomRemark = QueryOptionalString(
                ctx,
                string.Format(
                    "SELECT TOP 1 ISNULL(FDESCRIPTION, '') AS Result FROM {0} WHERE FID = {1} ORDER BY FENTRYID",
                    MesWorkOrderFormConfig.BomEntryTable,
                    billId));
            if (!string.IsNullOrWhiteSpace(bomRemark))
            {
                return bomRemark;
            }

            return string.Empty;
        }

        private static string QueryHeadExtString(Context ctx, string billId, string fieldName)
        {
            return QueryOptionalString(
                ctx,
                string.Format(
                    "SELECT ISNULL({0}, '') AS Result FROM {1} WHERE FID = {2}",
                    fieldName,
                    MesWorkOrderFormConfig.HeadExtTable,
                    billId));
        }

        private static string QueryOptionalString(Context ctx, string sql)
        {
            try
            {
                return QuerySingleResult(ctx, sql);
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 生产车间（PrdDeptId）对应部门 F_NSP_System = MES_ERP 时才同步计划订单至 MES。
        /// </summary>
        public static bool IsPrdDeptMesEnabled(Context ctx, string prdDeptId)
        {
            if (string.IsNullOrWhiteSpace(prdDeptId) || prdDeptId == "0")
            {
                return false;
            }

            return MesDepartmentSyncStore.IsMesErpDepartment(ctx, prdDeptId);
        }

        public static bool IsAudited(Context ctx, string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM {1} WHERE FID = {2}",
                DocumentStatusField,
                MesWorkOrderFormConfig.HeadTable,
                billId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM {1} WHERE FID = {2}",
                MesSyncedField,
                MesWorkOrderFormConfig.HeadTable,
                billId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["MesSynced"] ?? rows[0][MesSyncedField];
            if (val == null)
            {
                return false;
            }

            if (val is bool boolVal)
            {
                return boolVal;
            }

            string text = val.ToString();
            return text == "True" || text == "1" || text == "Y";
        }

        public static void MarkSynced(Context ctx, string billId)
        {
            string sql = string.Format(
                "UPDATE {0} SET {1} = '1' WHERE FID = {2}",
                MesWorkOrderFormConfig.HeadTable,
                MesSyncedField,
                billId);
            DBUtils.Execute(ctx, sql);
        }

        private static string LoadUnitName(Context ctx, string unitId, int localeId)
        {
            if (string.IsNullOrWhiteSpace(unitId))
            {
                return string.Empty;
            }

            string nameSql = string.Format(
                "SELECT FNAME AS Result FROM T_BD_UNIT_L WHERE FUNITID = {0} AND FLOCALEID = {1}",
                unitId,
                localeId);
            try
            {
                string name = QuerySingleResult(ctx, nameSql);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }
            }
            catch
            {
                // 多语言表不可用时回退单位编码
            }

            return LoadSingleString(ctx, "T_BD_UNIT", "FUNITID", unitId, "FNUMBER");
        }

        private static string LoadSingleString(
            Context ctx, string tableName, string keyField, string keyValue, string resultField)
        {
            if (string.IsNullOrWhiteSpace(keyValue))
            {
                return string.Empty;
            }

            string sql = string.Format(
                "SELECT {0} AS Result FROM {1} WHERE {2} = {3}",
                resultField, tableName, keyField, keyValue);
            return QuerySingleResult(ctx, sql);
        }

        private static string QuerySingleResult(Context ctx, string sql)
        {
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return string.Empty;
            }

            return ReadString(rows[0], "Result");
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }

        private static decimal ReadDecimal(DynamicObject row, string key)
        {
            object val = row[key];
            if (val == null)
            {
                return 0m;
            }

            if (val is decimal decVal)
            {
                return decVal;
            }

            decimal.TryParse(
                val.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result);
            return result;
        }

        private static DateTime ReadDateTime(DynamicObject row, string key)
        {
            object val = row[key];
            if (val == null)
            {
                return DateTime.MinValue;
            }

            if (val is DateTime dateVal)
            {
                return dateVal;
            }

            DateTime.TryParse(val.ToString(), out DateTime result);
            return result;
        }
    }
}
