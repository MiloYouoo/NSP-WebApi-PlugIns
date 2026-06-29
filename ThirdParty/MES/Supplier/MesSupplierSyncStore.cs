using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Supplier.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Supplier
{
    /// <summary>
    /// 供应商库表读写。多语言在 _L 表，统一用 SQL 避免反复报错。
    /// </summary>
    internal static class MesSupplierSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string AuditedStatus = "C";

        public static MesSupplierDbRow LoadMesData(Context ctx, string supplierId)
        {
            if (string.IsNullOrWhiteSpace(supplierId))
            {
                throw new InvalidOperationException("供应商内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT S.FSUPPLIERID AS MesSupplierId, S.FNUMBER AS MesNumber, " +
                "ISNULL(L.FNAME, '') AS MesName, ISNULL(L.FDESCRIPTION, '') AS MesRemark " +
                "FROM T_BD_SUPPLIER S " +
                "LEFT JOIN T_BD_SUPPLIER_L L ON S.FSUPPLIERID = L.FSUPPLIERID AND L.FLOCALEID = {0} " +
                "WHERE S.FSUPPLIERID = {1}",
                localeId,
                supplierId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到供应商数据，FSUPPLIERID=" + supplierId);
            }

            DynamicObject row = rows[0];
            return new MesSupplierDbRow
            {
                SupplierId = ReadString(row, "MesSupplierId"),
                Number = ReadString(row, "MesNumber"),
                Name = ReadString(row, "MesName"),
                Description = ReadString(row, "MesRemark")
            };
        }

        public static bool IsAudited(Context ctx, string supplierId)
        {
            if (string.IsNullOrWhiteSpace(supplierId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_BD_SUPPLIER WHERE FSUPPLIERID = {1}",
                DocumentStatusField,
                supplierId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string supplierId)
        {
            if (string.IsNullOrWhiteSpace(supplierId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM T_BD_SUPPLIER WHERE FSUPPLIERID = {1}",
                MesSyncedField,
                supplierId);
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

        public static void MarkSynced(Context ctx, string supplierId)
        {
            string sql = string.Format(
                "UPDATE T_BD_SUPPLIER SET {0} = '1' WHERE FSUPPLIERID = {1}",
                MesSyncedField,
                supplierId);
            DBUtils.Execute(ctx, sql);
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }
    }
}
