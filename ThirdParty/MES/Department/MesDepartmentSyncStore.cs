using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Department.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Department
{
    /// <summary>
    /// 部门库表读写。多语言在 _L 表，统一用 SQL 避免反复报错。
    /// </summary>
    internal static class MesDepartmentSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string AuditedStatus = "C";

        public static MesDepartmentDbRow LoadMesData(Context ctx, string deptId)
        {
            if (string.IsNullOrWhiteSpace(deptId))
            {
                throw new InvalidOperationException("部门内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT D.FDEPTID AS MesDeptId, D.FNUMBER AS MesNumber, " +
                "ISNULL(L.FNAME, '') AS MesName, ISNULL(L.FDESCRIPTION, '') AS MesDesc, " +
                "ISNULL(CONVERT(VARCHAR(20), D.FPARENTID), '0') AS MesParentId, " +
                "ISNULL(P.FNUMBER, '') AS MesParentNumber " +
                "FROM T_BD_DEPARTMENT D " +
                "LEFT JOIN T_BD_DEPARTMENT_L L ON D.FDEPTID = L.FDEPTID AND L.FLOCALEID = {0} " +
                "LEFT JOIN T_BD_DEPARTMENT P ON D.FPARENTID = P.FDEPTID AND D.FPARENTID > 0 " +
                "WHERE D.FDEPTID = {1}",
                localeId,
                deptId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到部门数据，FDEPTID=" + deptId);
            }

            DynamicObject row = rows[0];
            return new MesDepartmentDbRow
            {
                DeptId = ReadString(row, "MesDeptId"),
                Number = ReadString(row, "MesNumber"),
                Name = ReadString(row, "MesName"),
                Description = ReadString(row, "MesDesc"),
                ParentId = ReadString(row, "MesParentId"),
                ParentNumber = ReadString(row, "MesParentNumber")
            };
        }

        public static bool IsAudited(Context ctx, string deptId)
        {
            if (string.IsNullOrWhiteSpace(deptId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_BD_DEPARTMENT WHERE FDEPTID = {1}",
                DocumentStatusField,
                deptId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string deptId)
        {
            if (string.IsNullOrWhiteSpace(deptId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM T_BD_DEPARTMENT WHERE FDEPTID = {1}",
                MesSyncedField,
                deptId);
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

        public static void MarkSynced(Context ctx, string deptId)
        {
            string sql = string.Format(
                "UPDATE T_BD_DEPARTMENT SET {0} = '1' WHERE FDEPTID = {1}",
                MesSyncedField,
                deptId);
            DBUtils.Execute(ctx, sql);
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }
    }
}
