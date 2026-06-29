using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan
{
    /// <summary>
    /// 替代方案与物料清单关联数据读取。
    /// T_ENG_BOM → T_ENG_BOMCHILD → T_ENG_BOMCHILD_A(FSUBSTITUTIONID) → T_ENG_SUBSTITUTE；
    /// 主物料筛选 T_ENG_SUBSTITUTEMAINITEMS；替代物料 T_ENG_SUBSTITUTESUBITEMS。
    /// 每次同步固定 1 主（BOM 子项物料）+ N 替。
    /// </summary>
    internal static class MesAlternativePlanSyncStore
    {
        private const int DefaultLocaleId = 2052;

        /// <summary>仅同步该使用组织编码下的物料清单，避免分配至其他组织后重复推送 MES。</summary>
        public const string AllowedUseOrgNumber = "100";

        public static bool IsAllowedUseOrgBom(Context ctx, string bomId)
        {
            if (string.IsNullOrWhiteSpace(bomId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT COUNT(1) AS MatchCount " +
                "FROM T_ENG_BOM B " +
                "INNER JOIN T_ORG_ORGANIZATIONS O ON B.FUSEORGID = O.FORGID " +
                "WHERE B.FID = {0} AND O.FNUMBER = N'{1}'",
                bomId,
                AllowedUseOrgNumber);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["MatchCount"];
            if (val == null)
            {
                return false;
            }

            if (val is int intVal)
            {
                return intVal > 0;
            }

            if (val is long longVal)
            {
                return longVal > 0;
            }

            return int.TryParse(val.ToString(), out int count) && count > 0;
        }

        public static IList<MesBomSubstitutionLinkRow> LoadBomSubstitutionLinks(Context ctx, string bomId)
        {
            if (string.IsNullOrWhiteSpace(bomId))
            {
                throw new InvalidOperationException("物料清单内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT ISNULL(B.FNUMBER, '') AS BomNumber, " +
                "ISNULL(CONVERT(VARCHAR(20), C.FSEQ), '') AS ChildSeq, " +
                "ISNULL(CONVERT(VARCHAR(20), CA.FSUBSTITUTIONID), '0') AS SubstitutionId, " +
                "ISNULL(S.FNUMBER, '') AS SubstitutionNumber, " +
                "ISNULL(M.FNUMBER, '') AS ChildMaterialNumber, " +
                "ISNULL(UL.FNAME, ISNULL(U.FNUMBER, '')) AS ChildUnitName " +
                "FROM T_ENG_BOM B " +
                "INNER JOIN T_ENG_BOMCHILD C ON B.FID = C.FID " +
                "INNER JOIN T_ENG_BOMCHILD_A CA ON C.FENTRYID = CA.FENTRYID " +
                "INNER JOIN T_ENG_SUBSTITUTE S ON CA.FSUBSTITUTIONID = S.FID " +
                "INNER JOIN T_ENG_SUBSTITUTEMAINITEMS MI ON S.FID = MI.FID AND MI.FMATERIALID = C.FMATERIALID " +
                "LEFT JOIN T_BD_MATERIAL M ON C.FMATERIALID = M.FMATERIALID " +
                "LEFT JOIN T_BD_UNIT U ON C.FUNITID = U.FUNITID " +
                "LEFT JOIN T_BD_UNIT_L UL ON C.FUNITID = UL.FUNITID AND UL.FLOCALEID = {1} " +
                "WHERE B.FID = {0} " +
                "AND ISNULL(CA.FSUBSTITUTIONID, 0) > 0 " +
                "ORDER BY C.FSEQ",
                bomId,
                localeId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return new List<MesBomSubstitutionLinkRow>();
            }

            var links = new List<MesBomSubstitutionLinkRow>();
            foreach (DynamicObject row in rows)
            {
                string substitutionId = ReadString(row, "SubstitutionId");
                if (string.IsNullOrWhiteSpace(substitutionId) || substitutionId == "0")
                {
                    continue;
                }

                links.Add(new MesBomSubstitutionLinkRow
                {
                    BomNumber = ReadString(row, "BomNumber"),
                    ChildSeq = ReadString(row, "ChildSeq"),
                    SubstitutionId = substitutionId,
                    SubstitutionNumber = ReadString(row, "SubstitutionNumber"),
                    ChildMaterialNumber = ReadString(row, "ChildMaterialNumber"),
                    ChildUnitName = ReadString(row, "ChildUnitName")
                });
            }

            return links;
        }

        public static MesAlternativePlanDbRow LoadSubstitutionPlan(
            Context ctx,
            MesBomSubstitutionLinkRow link)
        {
            if (link == null)
            {
                throw new ArgumentNullException(nameof(link));
            }

            if (string.IsNullOrWhiteSpace(link.SubstitutionId))
            {
                throw new InvalidOperationException("替代方案内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string headerSql = string.Format(
                "SELECT ISNULL(S.FNUMBER, '') AS PlanNumber, " +
                "CASE ISNULL(S.FREPLACEPOLICY, 0) " +
                "WHEN 1 THEN N'混用替代' " +
                "WHEN 2 THEN N'整批替代' " +
                "WHEN 3 THEN N'手工替代' " +
                "WHEN 4 THEN N'整批+混用替代' " +
                "ELSE ISNULL(CONVERT(VARCHAR(20), S.FREPLACEPOLICY), '') END AS ReplacePolicy " +
                "FROM T_ENG_SUBSTITUTE S " +
                "WHERE S.FID = {0}",
                link.SubstitutionId);

            DynamicObjectCollection headerRows = DBUtils.ExecuteDynamicObject(ctx, headerSql);
            if (headerRows == null || headerRows.Count == 0)
            {
                throw new InvalidOperationException("未找到替代方案，内码=" + link.SubstitutionId);
            }

            DynamicObject headerRow = headerRows[0];
            string bomVersion = link.BomNumber?.Trim() ?? string.Empty;
            string childSeq = link.ChildSeq?.Trim() ?? string.Empty;
            string planName = ReadString(headerRow, "PlanNumber");
            if (string.IsNullOrWhiteSpace(planName))
            {
                planName = link.SubstitutionNumber?.Trim() ?? string.Empty;
            }

            return new MesAlternativePlanDbRow
            {
                Code = MesAlternativePlanMapper.BuildPlanCode(bomVersion, childSeq),
                Name = planName,
                BomMaterialCode = MesAlternativePlanMapper.ExtractBomMaterialCode(bomVersion),
                BomVersion = bomVersion,
                SubstitutionStrategy = ReadString(headerRow, "ReplacePolicy"),
                MainItem = new MesAlternativePlanMainItemDbRow
                {
                    MaterialNumber = link.ChildMaterialNumber?.Trim() ?? string.Empty,
                    UnitName = link.ChildUnitName?.Trim() ?? string.Empty
                },
                SubItems = LoadSubItems(ctx, link.SubstitutionId, localeId)
            };
        }

        private static IList<MesAlternativePlanSubItemDbRow> LoadSubItems(
            Context ctx,
            string substitutionId,
            int localeId)
        {
            string sql = string.Format(
                "SELECT ISNULL(M.FNUMBER, '') AS MaterialNumber, " +
                "ISNULL(CONVERT(VARCHAR(20), SI.FPRIORITY), '1') AS Priority, " +
                "ISNULL(UL.FNAME, ISNULL(U.FNUMBER, '')) AS UnitName " +
                "FROM T_ENG_SUBSTITUTESUBITEMS SI " +
                "LEFT JOIN T_BD_MATERIAL M ON SI.FMATERIALID = M.FMATERIALID " +
                "LEFT JOIN T_BD_UNIT U ON SI.FUNITID = U.FUNITID " +
                "LEFT JOIN T_BD_UNIT_L UL ON SI.FUNITID = UL.FUNITID AND UL.FLOCALEID = {1} " +
                "WHERE SI.FID = {0} " +
                "ORDER BY SI.FSEQ",
                substitutionId,
                localeId);

            return LoadSubItemRows(ctx, sql);
        }

        private static IList<MesAlternativePlanSubItemDbRow> LoadSubItemRows(Context ctx, string sql)
        {
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return new List<MesAlternativePlanSubItemDbRow>();
            }

            var items = new List<MesAlternativePlanSubItemDbRow>();
            foreach (DynamicObject row in rows)
            {
                items.Add(new MesAlternativePlanSubItemDbRow
                {
                    MaterialNumber = ReadString(row, "MaterialNumber"),
                    Priority = ReadString(row, "Priority"),
                    UnitName = ReadString(row, "UnitName")
                });
            }

            return items;
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }
    }
}
