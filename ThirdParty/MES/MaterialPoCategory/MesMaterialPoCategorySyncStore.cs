using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Material;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialPoCategory.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialPoCategory
{
    /// <summary>物料产品类别批次编码对照表库表读写。</summary>
    internal static class MesMaterialPoCategorySyncStore
    {
        public const string TableName = "NSP_LWCPPLPCDZB";
        public const string MaterialField = "F_WLBM";
        public const string BatchCodeField = "F_WLLBPCBM";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string AuditedStatus = "C";

        public static MesMaterialPoCategoryDbRow LoadMapping(Context ctx, string mappingId)
        {
            if (string.IsNullOrWhiteSpace(mappingId))
            {
                throw new InvalidOperationException("对照表内码为空。");
            }

            string sql = string.Format(
                "SELECT B.FID AS MappingId, " +
                "ISNULL(CONVERT(VARCHAR(50), B.{0}), '') AS MaterialId, " +
                "ISNULL(B.{1}, '') AS MaterialCategoryBatchCode, " +
                "ISNULL(NULLIF(M.FNUMBER, ''), ISNULL(B.FNUMBER, '')) AS MaterialNumber " +
                "FROM {2} B " +
                "LEFT JOIN T_BD_MATERIAL M ON B.{0} = M.FMATERIALID " +
                "WHERE B.FID = {3}",
                MaterialField,
                BatchCodeField,
                TableName,
                mappingId.Trim());

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到对照表数据，FID=" + mappingId);
            }

            DynamicObject row = rows[0];
            return new MesMaterialPoCategoryDbRow
            {
                MappingId = ReadString(row, "MappingId"),
                MaterialId = ReadString(row, "MaterialId"),
                MaterialNumber = ReadString(row, "MaterialNumber"),
                MaterialCategoryBatchCode = ReadString(row, "MaterialCategoryBatchCode")
            };
        }

        public static bool IsAudited(Context ctx, string mappingId)
        {
            if (string.IsNullOrWhiteSpace(mappingId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM {1} WHERE FID = {2}",
                DocumentStatusField,
                TableName,
                mappingId.Trim());
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 按物料编码定位使用组织编码 100 下的物料内码。
        /// 对照表可能在任意组织录入，同步一律取 100 组织物料。
        /// </summary>
        public static string FindOrg100MaterialIdByNumber(Context ctx, string materialNumber)
        {
            if (string.IsNullOrWhiteSpace(materialNumber))
            {
                return string.Empty;
            }

            string safeNumber = materialNumber.Trim().Replace("'", "''");
            string sql = string.Format(
                "SELECT TOP 1 M.FMATERIALID AS MaterialId " +
                "FROM T_BD_MATERIAL M " +
                "INNER JOIN T_ORG_ORGANIZATIONS O ON M.FUSEORGID = O.FORGID " +
                "WHERE M.FNUMBER = N'{0}' AND O.FNUMBER = N'{1}'",
                safeNumber,
                MesMaterialSyncStore.AllowedUseOrgNumber);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return string.Empty;
            }

            return ReadString(rows[0], "MaterialId");
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString()?.Trim() ?? string.Empty;
        }
    }
}
