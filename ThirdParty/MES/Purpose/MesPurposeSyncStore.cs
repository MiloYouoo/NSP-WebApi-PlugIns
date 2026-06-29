using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Purpose.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Purpose
{
    /// <summary>
    /// 领料用途（QDQP_t_Cust100005）库表读写。多语言在 _L 表，统一用 SQL 避免反复报错。
    /// </summary>
    internal static class MesPurposeSyncStore
    {
        private const string MainTable = "QDQP_t_Cust100005";
        private const string LangTable = "QDQP_t_Cust100005_L";
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string ForbidStatusField = "FFORBIDSTATUS";
        public const string AuditedStatus = "C";

        public static MesPurposeDbRow LoadMesData(Context ctx, string purposeId)
        {
            if (string.IsNullOrWhiteSpace(purposeId))
            {
                throw new InvalidOperationException("领料用途内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT P.FID AS MesPurposeId, P.FNUMBER AS MesNumber, " +
                "ISNULL(L.FNAME, '') AS MesName, " +
                "ISNULL(CONVERT(VARCHAR(10), P.{2}), 'A') AS MesForbidStatus " +
                "FROM {3} P " +
                "LEFT JOIN {4} L ON P.FID = L.FID AND L.FLOCALEID = {0} " +
                "WHERE P.FID = {1}",
                localeId,
                purposeId,
                ForbidStatusField,
                MainTable,
                LangTable);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到领料用途数据，FID=" + purposeId);
            }

            DynamicObject row = rows[0];
            return new MesPurposeDbRow
            {
                PurposeId = ReadString(row, "MesPurposeId"),
                Number = ReadString(row, "MesNumber"),
                Name = ReadString(row, "MesName"),
                ForbidStatus = ReadString(row, "MesForbidStatus")
            };
        }

        public static bool IsAudited(Context ctx, string purposeId)
        {
            if (string.IsNullOrWhiteSpace(purposeId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM {1} WHERE FID = {2}",
                DocumentStatusField,
                MainTable,
                purposeId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string purposeId)
        {
            if (string.IsNullOrWhiteSpace(purposeId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM {1} WHERE FID = {2}",
                MesSyncedField,
                MainTable,
                purposeId);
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

        public static void MarkSynced(Context ctx, string purposeId)
        {
            string sql = string.Format(
                "UPDATE {0} SET {1} = '1' WHERE FID = {2}",
                MainTable,
                MesSyncedField,
                purposeId);
            DBUtils.Execute(ctx, sql);
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }
    }
}
