using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.User.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.User
{
    /// <summary>
    /// 员工用户库表读写。主表 T_HR_EMPINFO，任岗明细 T_BD_STAFF（岗位信息单据体）。
    /// </summary>
    internal static class MesUserSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string ModifyDateField = "FMODIFYDATE";
        public const string AuditedStatus = "C";
        public const string StaffForbidStatusField = "FSTAFFFORBIDSTATUS";
        public const string StaffForbidStatusDisabled = "B";

        public static MesUserDbRow LoadMesData(Context ctx, string empId)
        {
            if (string.IsNullOrWhiteSpace(empId))
            {
                throw new InvalidOperationException("员工内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT E.FID AS MesEmpId, ISNULL(E.FSTAFFNUMBER, '') AS MesStaffNumber, " +
                "ISNULL(L.FNAME, '') AS MesName " +
                "FROM T_HR_EMPINFO E " +
                "LEFT JOIN T_HR_EMPINFO_L L ON E.FID = L.FID AND L.FLOCALEID = {0} " +
                "WHERE E.FID = {1}",
                localeId,
                empId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到员工数据，FID=" + empId);
            }

            DynamicObject row = rows[0];
            return new MesUserDbRow
            {
                EmpId = ReadString(row, "MesEmpId"),
                StaffNumber = ReadString(row, "MesStaffNumber"),
                Name = ReadString(row, "MesName"),
                DepartmentCodes = LoadDepartmentCodes(ctx, empId)
            };
        }

        /// <summary>
        /// 从员工任岗单据体读取所属部门编码，排除 FStaffForbidStatus = B 的禁用行。
        /// </summary>
        public static IList<string> LoadDepartmentCodes(Context ctx, string empId)
        {
            string sql = string.Format(
                "SELECT DISTINCT ISNULL(D.FNUMBER, '') AS MesDeptNumber " +
                "FROM T_BD_STAFF S " +
                "LEFT JOIN T_BD_DEPARTMENT D ON S.FDEPTID = D.FDEPTID " +
                "WHERE S.FEMPINFOID = {0} " +
                "AND ISNULL(S.{1}, 'A') <> '{2}' " +
                "AND ISNULL(D.FNUMBER, '') <> ''",
                empId,
                StaffForbidStatusField,
                StaffForbidStatusDisabled);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            var result = new List<string>();
            if (rows == null || rows.Count == 0)
            {
                return result;
            }

            foreach (DynamicObject row in rows)
            {
                string deptNumber = ReadString(row, "MesDeptNumber");
                if (!string.IsNullOrWhiteSpace(deptNumber))
                {
                    result.Add(deptNumber);
                }
            }

            return result;
        }

        public static bool IsAudited(Context ctx, string empId)
        {
            if (string.IsNullOrWhiteSpace(empId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_HR_EMPINFO WHERE FID = {1}",
                DocumentStatusField,
                empId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>查询今日有修改且已审核的员工内码。</summary>
        public static IList<string> ListTodayModifiedAuditedEmpIds(Context ctx)
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            string sql = string.Format(
                "SELECT FID AS MesEmpId FROM T_HR_EMPINFO " +
                "WHERE {0} = '{1}' " +
                "AND CONVERT(VARCHAR(10), {2}, 120) = '{3}'",
                DocumentStatusField,
                AuditedStatus,
                ModifyDateField,
                today);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            var result = new List<string>();
            if (rows == null || rows.Count == 0)
            {
                return result;
            }

            foreach (DynamicObject row in rows)
            {
                string empId = ReadString(row, "MesEmpId");
                if (!string.IsNullOrWhiteSpace(empId))
                {
                    result.Add(empId);
                }
            }

            return result;
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }
    }
}
