using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom
{
    /// <summary>
    /// 物料清单库表读写。主表与子项明细统一用 SQL 读取，避免实体属性名不一致。
    /// </summary>
    internal static class MesBomSyncStore
    {
        /// <summary>子项类型 FMATERIALTYPE：标准件（枚举 MFG_BOMCHILDITEMTYPE = 1）。</summary>
        private const string StandardMaterialType = "1";
        private const int DefaultLocaleId = 2052;

        /// <summary>仅同步该使用组织编码下的物料清单，避免分配至其他组织后重复推送 MES。</summary>
        public const string AllowedUseOrgNumber = "100";

        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string AuditedStatus = "C";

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

        public static MesBomDbRow LoadMesData(Context ctx, string bomId)
        {
            if (string.IsNullOrWhiteSpace(bomId))
            {
                throw new InvalidOperationException("物料清单内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string headerSql = string.Format(
                "SELECT B.FID AS BomId, B.FNUMBER AS BomNumber, " +
                "ISNULL(M.FNUMBER, '') AS MaterialNumber, " +
                "ISNULL(UL.FNAME, '') AS UnitName, " +
                "ISNULL(CONVERT(VARCHAR(20), MB.FERPCLSID), '') AS ErpClsId, " +
                "ISNULL(CONVERT(VARCHAR(10), B.F_DSSCDD), '0') AS IsDsscdd, " +
                "ISNULL(CONVERT(VARCHAR(10), B.F_NSP_SFXH), '0') AS IsNspSfxh " +
                "FROM T_ENG_BOM B " +
                "LEFT JOIN T_BD_MATERIAL M ON B.FMATERIALID = M.FMATERIALID " +
                "LEFT JOIN T_BD_MATERIALBASE MB ON B.FMATERIALID = MB.FMATERIALID " +
                "LEFT JOIN T_BD_UNIT U ON MB.FBASEUNITID = U.FUNITID " +
                "LEFT JOIN T_BD_UNIT_L UL ON U.FUNITID = UL.FUNITID AND UL.FLOCALEID = {1} " +
                "WHERE B.FID = {0}",
                bomId,
                localeId);

            DynamicObjectCollection headerRows = DBUtils.ExecuteDynamicObject(ctx, headerSql);
            if (headerRows == null || headerRows.Count == 0)
            {
                throw new InvalidOperationException("未找到物料清单数据，FID=" + bomId);
            }

            DynamicObject headerRow = headerRows[0];
            return new MesBomDbRow
            {
                BomId = ReadString(headerRow, "BomId"),
                Number = ReadString(headerRow, "BomNumber"),
                MaterialNumber = ReadString(headerRow, "MaterialNumber"),
                UnitName = ReadString(headerRow, "UnitName"),
                ErpClsId = ReadString(headerRow, "ErpClsId"),
                ProcessRouteNumber = string.Empty,
                IsDsscdd = ReadString(headerRow, "IsDsscdd"),
                IsNspSfxh = ReadString(headerRow, "IsNspSfxh"),
                Children = LoadChildren(ctx, bomId, localeId)
            };
        }

        /// <summary>
        /// 读取 BOM 子项明细。实体标识 FTreeEntity（属性 TreeEntity），物理表 T_ENG_BOMCHILD。
        /// 仅同步子项类型 FMATERIALTYPE 为标准件（1）的行；返还件、替代件等不同步至 MES。
        /// </summary>
        private static IList<MesBomChildDbRow> LoadChildren(Context ctx, string bomId, int localeId)
        {
            string childSql = string.Format(
                "SELECT ISNULL(CONVERT(VARCHAR(20), C.FSEQ), '') AS Seq, " +
                "ISNULL(M.FNUMBER, '') AS MaterialNumber, " +
                "ISNULL(CUL.FNAME, '') AS UnitName, " +
                "ISNULL(C.FNUMERATOR, 0) AS Numerator, " +
                "ISNULL(C.FDENOMINATOR, 0) AS Denominator, " +
                "ISNULL(C.FSCRAPRATE, 0) AS ScrapRate, " +
                "ISNULL(CONVERT(VARCHAR(10), MPR.FISSUETYPE), '') AS IssueType " +
                "FROM T_ENG_BOMCHILD C " +
                "LEFT JOIN T_BD_MATERIAL M ON C.FMATERIALID = M.FMATERIALID " +
                "LEFT JOIN T_BD_MATERIALBASE CMB ON C.FMATERIALID = CMB.FMATERIALID " +
                "LEFT JOIN T_BD_MATERIALPRODUCE MPR ON C.FMATERIALID = MPR.FMATERIALID " +
                "LEFT JOIN T_BD_UNIT CU ON CMB.FBASEUNITID = CU.FUNITID " +
                "LEFT JOIN T_BD_UNIT_L CUL ON CU.FUNITID = CUL.FUNITID AND CUL.FLOCALEID = {1} " +
                "WHERE C.FID = {0} " +
                "AND C.FMATERIALID > 0 " +
                "AND ISNULL(CONVERT(VARCHAR(10), C.FMATERIALTYPE), '{2}') = '{2}' " +
                "ORDER BY C.FSEQ",
                bomId,
                localeId,
                StandardMaterialType);

            DynamicObjectCollection childRows = DBUtils.ExecuteDynamicObject(ctx, childSql);
            if (childRows == null || childRows.Count == 0)
            {
                return new List<MesBomChildDbRow>();
            }

            var children = new List<MesBomChildDbRow>();
            foreach (DynamicObject row in childRows)
            {
                children.Add(new MesBomChildDbRow
                {
                    Seq = ReadString(row, "Seq"),
                    MaterialNumber = ReadString(row, "MaterialNumber"),
                    UnitName = ReadString(row, "UnitName"),
                    Numerator = ReadDecimal(row, "Numerator"),
                    Denominator = ReadDecimal(row, "Denominator"),
                    ScrapRate = ReadDecimal(row, "ScrapRate"),
                    IssueType = ReadString(row, "IssueType")
                });
            }

            return children;
        }

        public static bool IsAudited(Context ctx, string bomId)
        {
            if (string.IsNullOrWhiteSpace(bomId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_ENG_BOM WHERE FID = {1}",
                DocumentStatusField,
                bomId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string bomId)
        {
            if (string.IsNullOrWhiteSpace(bomId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM T_ENG_BOM WHERE FID = {1}",
                MesSyncedField,
                bomId);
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

        public static void MarkSynced(Context ctx, string bomId)
        {
            string sql = string.Format(
                "UPDATE T_ENG_BOM SET {0} = '1' WHERE FID = {1}",
                MesSyncedField,
                bomId);
            DBUtils.Execute(ctx, sql);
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
                val.ToString(),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal result);
            return result;
        }
    }
}
