using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Project.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Project
{
    /// <summary>
    /// 研发项目（T_BAS_PREBDONE）库表读写。多语言在 _L 表，统一用 SQL 避免反复报错。
    /// </summary>
    internal static class MesProjectSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string ForbidStatusField = "FFORBIDSTATUS";
        public const string AuditedStatus = "C";

        public static MesProjectDbRow LoadMesData(Context ctx, string projectId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                throw new InvalidOperationException("研发项目内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT P.FID AS MesProjectId, P.FNUMBER AS MesNumber, " +
                "ISNULL(L.FNAME, '') AS MesName, " +
                "ISNULL(CONVERT(VARCHAR(10), P.{2}), 'A') AS MesForbidStatus " +
                "FROM T_BAS_PREBDONE P " +
                "LEFT JOIN T_BAS_PREBDONE_L L ON P.FID = L.FID AND L.FLOCALEID = {0} " +
                "WHERE P.FID = {1}",
                localeId,
                projectId,
                ForbidStatusField);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到研发项目数据，FID=" + projectId);
            }

            DynamicObject row = rows[0];
            return new MesProjectDbRow
            {
                ProjectId = ReadString(row, "MesProjectId"),
                Number = ReadString(row, "MesNumber"),
                Name = ReadString(row, "MesName"),
                ForbidStatus = ReadString(row, "MesForbidStatus")
            };
        }

        public static bool IsAudited(Context ctx, string projectId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_BAS_PREBDONE WHERE FID = {1}",
                DocumentStatusField,
                projectId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string projectId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM T_BAS_PREBDONE WHERE FID = {1}",
                MesSyncedField,
                projectId);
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

        public static void MarkSynced(Context ctx, string projectId)
        {
            string sql = string.Format(
                "UPDATE T_BAS_PREBDONE SET {0} = '1' WHERE FID = {1}",
                MesSyncedField,
                projectId);
            DBUtils.Execute(ctx, sql);
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }
    }
}
