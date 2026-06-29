using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Customer.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Customer
{
    /// <summary>
    /// 客户库表读写。多语言在 _L 表，统一用 SQL 避免反复报错。
    /// </summary>
    internal static class MesCustomerSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string AuditedStatus = "C";

        public static MesCustomerDbRow LoadMesData(Context ctx, string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
            {
                throw new InvalidOperationException("客户内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT C.FCUSTID AS MesCustomerId, C.FNUMBER AS MesNumber, " +
                "ISNULL(L.FNAME, '') AS MesName, ISNULL(L.FDESCRIPTION, '') AS MesRemark " +
                "FROM T_BD_CUSTOMER C " +
                "LEFT JOIN T_BD_CUSTOMER_L L ON C.FCUSTID = L.FCUSTID AND L.FLOCALEID = {0} " +
                "WHERE C.FCUSTID = {1}",
                localeId,
                customerId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到客户数据，FCUSTID=" + customerId);
            }

            DynamicObject row = rows[0];
            return new MesCustomerDbRow
            {
                CustomerId = ReadString(row, "MesCustomerId"),
                Number = ReadString(row, "MesNumber"),
                Name = ReadString(row, "MesName"),
                Description = ReadString(row, "MesRemark")
            };
        }

        public static bool IsAudited(Context ctx, string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_BD_CUSTOMER WHERE FCUSTID = {1}",
                DocumentStatusField,
                customerId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM T_BD_CUSTOMER WHERE FCUSTID = {1}",
                MesSyncedField,
                customerId);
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

        public static void MarkSynced(Context ctx, string customerId)
        {
            string sql = string.Format(
                "UPDATE T_BD_CUSTOMER SET {0} = '1' WHERE FCUSTID = {1}",
                MesSyncedField,
                customerId);
            DBUtils.Execute(ctx, sql);
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }
    }
}
