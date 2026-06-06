using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Unit.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Unit
{
    /// <summary>
    /// 计量单位库表读写。UNIT 实体属性名与表单不一致，多语言在 _L 表，统一用 SQL 避免反复报错。
    /// </summary>
    internal static class MesUnitSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string ModifyDateField = "FMODIFYDATE";
        public const string AuditedStatus = "C";

        public static MesUnitDbRow LoadMesData(Context ctx, string unitId)
        {
            if (string.IsNullOrWhiteSpace(unitId))
            {
                throw new InvalidOperationException("计量单位内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            // 别名勿用 Precision/Description 等保留字，否则金蝶 SQL 解析报 parse error
            string sql = string.Format(
                "SELECT U.FUNITID AS MesUnitId, U.FNUMBER AS MesNumber, " +
                "ISNULL(L.FNAME, '') AS MesName, ISNULL(L.FDESCRIPTION, '') AS MesRemark, " +
                "ISNULL(U.FPRECISION, 0) AS MesPrecisionVal, " +
                "ISNULL(CONVERT(VARCHAR(20), U.FROUNDTYPE), '1') AS MesRoundType " +
                "FROM T_BD_UNIT U " +
                "LEFT JOIN T_BD_UNIT_L L ON U.FUNITID = L.FUNITID AND L.FLOCALEID = {0} " +
                "WHERE U.FUNITID = {1}",
                localeId,
                unitId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到计量单位数据，FUNITID=" + unitId);
            }

            DynamicObject row = rows[0];
            return new MesUnitDbRow
            {
                UnitId = ReadString(row, "MesUnitId"),
                Number = ReadString(row, "MesNumber"),
                Name = ReadString(row, "MesName"),
                Description = ReadString(row, "MesRemark"),
                Precision = ReadInt(row, "MesPrecisionVal"),
                RoundType = ReadString(row, "MesRoundType")
            };
        }

        public static bool IsAudited(Context ctx, string unitId)
        {
            if (string.IsNullOrWhiteSpace(unitId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_BD_UNIT WHERE FUNITID = {1}",
                DocumentStatusField,
                unitId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string unitId)
        {
            if (string.IsNullOrWhiteSpace(unitId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM T_BD_UNIT WHERE FUNITID = {1}",
                MesSyncedField,
                unitId);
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

        public static void MarkSynced(Context ctx, string unitId)
        {
            string sql = string.Format(
                "UPDATE T_BD_UNIT SET {0} = '1' WHERE FUNITID = {1}",
                MesSyncedField,
                unitId);
            DBUtils.Execute(ctx, sql);
        }

        /// <summary>查询今日有修改且已审核的计量单位内码。</summary>
        public static IList<string> ListTodayModifiedAuditedUnitIds(Context ctx)
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            string sql = string.Format(
                "SELECT FUNITID AS MesUnitId FROM T_BD_UNIT " +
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
                string unitId = ReadString(row, "MesUnitId");
                if (!string.IsNullOrWhiteSpace(unitId))
                {
                    result.Add(unitId);
                }
            }

            return result;
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }

        private static int ReadInt(DynamicObject row, string key)
        {
            object val = row[key];
            if (val == null)
            {
                return 0;
            }

            int.TryParse(val.ToString(), out int result);
            return result;
        }
    }
}
