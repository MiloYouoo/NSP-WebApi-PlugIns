using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Material.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material
{
    /// <summary>
    /// 物料库表读写。主表与各子单据体（库存/生产/计划）统一用 SQL 读取，避免实体属性名不一致。
    /// </summary>
    internal static class MesMaterialSyncStore
    {
        private const int DefaultLocaleId = 2052;

        /// <summary>仅同步该使用组织编码下的物料，避免分配至其他组织后重复推送 MES。</summary>
        public const string AllowedUseOrgNumber = "100";

        public const string MesSyncedField = "F_NSP_MES";
        /// <summary>是否需要同步MES（勾选才同步）。</summary>
        public const string NeedSyncToMesField = "F_NSP_iSMES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string AuditedStatus = "C";

        public static bool IsAllowedUseOrgMaterial(Context ctx, string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT COUNT(1) AS MatchCount " +
                "FROM T_BD_MATERIAL M " +
                "INNER JOIN T_ORG_ORGANIZATIONS O ON M.FUSEORGID = O.FORGID " +
                "WHERE M.FMATERIALID = {0} AND O.FNUMBER = N'{1}'",
                materialId,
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

        public static MesMaterialDbRow LoadMesData(Context ctx, string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                throw new InvalidOperationException("物料内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT M.FMATERIALID AS MesMaterialId, M.FNUMBER AS MesNumber, " +
                "ISNULL(ML.FNAME, '') AS MesName, ISNULL(ML.FSPECIFICATION, '') AS MesSpecification, " +
                "ISNULL(ML.FDESCRIPTION, '') AS MesDescription, " +
                "ISNULL(MG.FNUMBER, '') AS MesCategoryNumber, " +
                "ISNULL(MGL.FNAME, '') AS MesCategoryName, " +
                "ISNULL(BU.FNUMBER, '') AS MesBaseUnitNumber, " +
                "ISNULL(BUL.FNAME, '') AS MesBaseUnitName, " +
                "ISNULL(CONVERT(VARCHAR(20), MB.FERPCLSID), '') AS MesErpClsId, " +
                "ISNULL(SU.FNUMBER, '') AS MesStoreUnitNumber, " +
                "ISNULL(SUL.FNAME, '') AS MesStoreUnitName, " +
                "ISNULL(CONVERT(VARCHAR(10), MS.FISBATCHMANAGE), '0') AS MesIsBatchManage, " +
                "ISNULL(CONVERT(VARCHAR(30), MS.FEXPPERIOD), '') AS MesExpPeriod, " +
                "ISNULL(CONVERT(VARCHAR(10), MS.FEXPUNIT), '') AS MesExpUnit, " +
                "ISNULL(SK.FNUMBER, '') AS MesDefaultStockNumber, " +
                "ISNULL(PU.FNUMBER, '') AS MesProduceUnitNumber, " +
                "ISNULL(PUL.FNAME, '') AS MesProduceUnitName, " +
                "ISNULL(MP.FINCREASEQTY, 0) AS MesMinPackQty, " +
                "ISNULL(CONVERT(VARCHAR(50), M.F_nsp_Consignor), '') AS MesConsignorType, " +
                "ISNULL(CUST.FNUMBER, '') AS MesCustomerNumber, " +
                "ISNULL(SUPP.FNUMBER, '') AS MesSupplierNumber " +
                "FROM T_BD_MATERIAL M " +
                "LEFT JOIN T_BD_MATERIAL_L ML ON M.FMATERIALID = ML.FMATERIALID AND ML.FLOCALEID = {0} " +
                "LEFT JOIN T_BD_MATERIALGROUP MG ON M.FMATERIALGROUP = MG.FID " +
                "LEFT JOIN T_BD_MATERIALGROUP_L MGL ON MG.FID = MGL.FID AND MGL.FLOCALEID = {0} " +
                "LEFT JOIN T_BD_MATERIALBASE MB ON M.FMATERIALID = MB.FMATERIALID " +
                "LEFT JOIN T_BD_UNIT BU ON MB.FBASEUNITID = BU.FUNITID " +
                "LEFT JOIN T_BD_UNIT_L BUL ON BU.FUNITID = BUL.FUNITID AND BUL.FLOCALEID = {0} " +
                "LEFT JOIN T_BD_MATERIALSTOCK MS ON M.FMATERIALID = MS.FMATERIALID " +
                "LEFT JOIN T_BD_UNIT SU ON MS.FSTOREUNITID = SU.FUNITID " +
                "LEFT JOIN T_BD_UNIT_L SUL ON SU.FUNITID = SUL.FUNITID AND SUL.FLOCALEID = {0} " +
                "LEFT JOIN T_BD_STOCK SK ON MS.FSTOCKID = SK.FSTOCKID " +
                "LEFT JOIN T_BD_MATERIALPRODUCE MPR ON M.FMATERIALID = MPR.FMATERIALID " +
                "LEFT JOIN T_BD_UNIT PU ON MPR.FPRODUCEUNITID = PU.FUNITID " +
                "LEFT JOIN T_BD_UNIT_L PUL ON PU.FUNITID = PUL.FUNITID AND PUL.FLOCALEID = {0} " +
                "LEFT JOIN T_BD_MATERIALPLAN MP ON M.FMATERIALID = MP.FMATERIALID " +
                "LEFT JOIN T_BD_CUSTOMER CUST ON M.F_Nsp_Customer = CUST.FCUSTID " +
                "LEFT JOIN T_BD_SUPPLIER SUPP ON M.F_Nsp_Supplier = SUPP.FSUPPLIERID " +
                "WHERE M.FMATERIALID = {1}",
                localeId,
                materialId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到物料数据，FMATERIALID=" + materialId);
            }

            DynamicObject row = rows[0];
            string materialNumber = ReadString(row, "MesNumber");
            string attachmentLink = LoadAttachmentLink(ctx, materialId, materialNumber);
            LoadMaterialCategoryBatchInfo(
                ctx,
                materialNumber,
                materialId,
                out bool isInMaterialCategoryBatchMapping,
                out string materialCategoryBatchCode);
            return new MesMaterialDbRow
            {
                MaterialId = ReadString(row, "MesMaterialId"),
                Number = materialNumber,
                Name = ReadString(row, "MesName"),
                Specification = ReadString(row, "MesSpecification"),
                Description = ReadString(row, "MesDescription"),
                CategoryNumber = ReadString(row, "MesCategoryNumber"),
                CategoryName = ReadString(row, "MesCategoryName"),
                BaseUnitNumber = ReadString(row, "MesBaseUnitNumber"),
                BaseUnitName = ReadString(row, "MesBaseUnitName"),
                ErpClsId = ReadString(row, "MesErpClsId"),
                StoreUnitNumber = ReadString(row, "MesStoreUnitNumber"),
                StoreUnitName = ReadString(row, "MesStoreUnitName"),
                IsBatchManage = ReadString(row, "MesIsBatchManage"),
                ExpPeriod = ReadString(row, "MesExpPeriod"),
                ExpUnit = ReadString(row, "MesExpUnit"),
                DefaultStockNumber = ReadString(row, "MesDefaultStockNumber"),
                ProduceUnitNumber = ReadString(row, "MesProduceUnitNumber"),
                ProduceUnitName = ReadString(row, "MesProduceUnitName"),
                MinPackQty = ReadDecimal(row, "MesMinPackQty"),
                ConsignorType = ReadString(row, "MesConsignorType"),
                CustomerNumber = ReadString(row, "MesCustomerNumber"),
                SupplierNumber = ReadString(row, "MesSupplierNumber"),
                IsInMaterialCategoryBatchMapping = isInMaterialCategoryBatchMapping,
                MaterialCategoryBatchCode = materialCategoryBatchCode,
                AttachmentLink = attachmentLink
            };
        }

        /// <summary>
        /// 优先取物料「图片」页签（FIMAGEFILESERVER），找不到再取附件面板（T_BAS_Attachment）。
        /// </summary>
        private static string LoadAttachmentLink(Context ctx, string materialId, string materialNumber)
        {
            string relativePath = LoadImageRelativePath(ctx, materialId);
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                relativePath = LoadAttachmentRelativePath(ctx, materialNumber);
            }

            return BuildAttachmentLink(ctx, relativePath);
        }

        private static string LoadImageRelativePath(Context ctx, string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                return string.Empty;
            }

            string sql = string.Format(
                "SELECT TOP 1 ISNULL(b.FRELATIVEPATH, '') AS AttachmentRelativePath " +
                "FROM T_BD_MATERIAL M " +
                "LEFT JOIN T_BAS_FileServerFileInfo b " +
                "ON CONVERT(VARCHAR(50), M.FIMAGEFILESERVER) = CONVERT(VARCHAR(50), b.FFILEID) " +
                "WHERE M.FMATERIALID = {0} " +
                "AND ISNULL(b.FRELATIVEPATH, '') <> ''",
                materialId.Trim());

            return QueryRelativePath(ctx, sql);
        }

        private static string LoadAttachmentRelativePath(Context ctx, string materialNumber)
        {
            if (string.IsNullOrWhiteSpace(materialNumber))
            {
                return string.Empty;
            }

            string safeNumber = materialNumber.Trim().Replace("'", "''");
            string sql = string.Format(
                "SELECT TOP 1 ISNULL(b.FRELATIVEPATH, '') AS AttachmentRelativePath " +
                "FROM T_BAS_Attachment a " +
                "LEFT JOIN T_BAS_FileServerFileInfo b ON a.FFILEID = b.FFILEID " +
                "WHERE a.FBILLNO = N'{0}' AND a.FBILLTYPE = 'BD_MATERIAL' " +
                "AND ISNULL(b.FRELATIVEPATH, '') <> ''",
                safeNumber);

            return QueryRelativePath(ctx, sql);
        }

        private static string QueryRelativePath(Context ctx, string sql)
        {
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return string.Empty;
            }

            return ReadString(rows[0], "AttachmentRelativePath");
        }

        private static string BuildAttachmentLink(Context ctx, string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return string.Empty;
            }

            string path = relativePath.Trim();
            if (!path.StartsWith("/", StringComparison.Ordinal))
            {
                path = "/" + path;
            }

            string baseUrl = ResolveFileServerBaseUrl(ctx);
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return string.Empty;
            }

            return baseUrl.TrimEnd('/') + path;
        }

        private static string ResolveFileServerBaseUrl(Context ctx)
        {
            string configUrl = MesApiConfig.FileServerBaseUrl?.Trim();
            if (!string.IsNullOrWhiteSpace(configUrl))
            {
                return configUrl.TrimEnd('/');
            }

            string shareDataUrl = TryGetShareDataModelWJUrl();
            if (!string.IsNullOrWhiteSpace(shareDataUrl))
            {
                return shareDataUrl.Trim().TrimEnd('/');
            }

            string kingdeeUrl = TryGetFileServerUrlFromContext(ctx);
            if (!string.IsNullOrWhiteSpace(kingdeeUrl))
            {
                return kingdeeUrl.TrimEnd('/');
            }

            return TryGetFileServerBaseUrlFromDatabase(ctx);
        }

        private static string TryGetFileServerUrlFromContext(Context ctx)
        {
            if (ctx == null)
            {
                return string.Empty;
            }

            try
            {
                string url = BusinessDataServiceHelper.GetFileServerUrl(ctx);
                return string.IsNullOrWhiteSpace(url) ? string.Empty : url.Trim();
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string TryGetFileServerBaseUrlFromDatabase(Context ctx)
        {
            if (ctx == null)
            {
                return string.Empty;
            }

            try
            {
                string sql =
                    "/*dialect*/ SELECT TOP 1 ISNULL(CONVERT(VARCHAR(500), FFILESERVERURL), '') AS BaseUrl " +
                    "FROM T_BAS_FILESERVER";
                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                if (rows == null || rows.Count == 0)
                {
                    return string.Empty;
                }

                string url = ReadString(rows[0], "BaseUrl");
                return string.IsNullOrWhiteSpace(url) ? string.Empty : url.Trim();
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string TryGetShareDataModelWJUrl()
        {
            TryLoadSiblingAssemblies();
            try
            {
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type shareType = assembly.GetType("ShareDataModel", false);
                    if (shareType == null)
                    {
                        try
                        {
                            shareType = assembly.GetTypes().FirstOrDefault(t => t.Name == "ShareDataModel");
                        }
                        catch (ReflectionTypeLoadException)
                        {
                            continue;
                        }
                    }

                    if (shareType == null)
                    {
                        continue;
                    }

                    object instance = Activator.CreateInstance(shareType);
                    PropertyInfo property = shareType.GetProperty("WJUrl");
                    string url = property?.GetValue(instance)?.ToString();
                    if (!string.IsNullOrWhiteSpace(url))
                    {
                        return url.Trim();
                    }
                }
            }
            catch
            {
                // 与工艺路线插件一致优先读 ShareDataModel，失败时走 MesApiConfig 兜底
            }

            return string.Empty;
        }

        private static void TryLoadSiblingAssemblies()
        {
            try
            {
                string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
                {
                    return;
                }

                foreach (string dllPath in Directory.GetFiles(dir, "*.dll"))
                {
                    try
                    {
                        Assembly.LoadFrom(dllPath);
                    }
                    catch
                    {
                        // 忽略无法加载的程序集
                    }
                }
            }
            catch
            {
                // 忽略
            }
        }

        /// <summary>
        /// 物料产品类别批次编码对照表 NSP_LWCPPLPCDZB，按物料取最新一条 F_WLLBPCBM。
        /// </summary>
        private static void LoadMaterialCategoryBatchInfo(
            Context ctx,
            string materialNumber,
            string materialId,
            out bool isInMappingTable,
            out string materialCategoryBatchCode)
        {
            isInMappingTable = false;
            materialCategoryBatchCode = string.Empty;
            QueryMaterialCategoryBatchInfo(ctx, materialNumber, materialId, out isInMappingTable, out materialCategoryBatchCode);
        }

        private static void QueryMaterialCategoryBatchInfo(
            Context ctx,
            string materialNumber,
            string materialId,
            out bool isInMappingTable,
            out string materialCategoryBatchCode)
        {
            isInMappingTable = false;
            materialCategoryBatchCode = string.Empty;
            var conditions = new List<string>();
            if (!string.IsNullOrWhiteSpace(materialId) &&
                long.TryParse(materialId.Trim(), out _))
            {
                conditions.Add("B.F_WLBM = " + materialId.Trim());
            }

            if (!string.IsNullOrWhiteSpace(materialNumber))
            {
                string safeNumber = materialNumber.Trim().Replace("'", "''");
                conditions.Add(
                    "B.F_WLBM IN (SELECT M.FMATERIALID FROM T_BD_MATERIAL M WHERE M.FNUMBER = N'" +
                    safeNumber + "')");
            }

            if (conditions.Count == 0)
            {
                return;
            }

            string sql = string.Format(
                "SELECT TOP 1 ISNULL(B.F_WLLBPCBM, '') AS MaterialCategoryBatchCode " +
                "FROM NSP_LWCPPLPCDZB B " +
                "WHERE {0} " +
                "ORDER BY B.FCREATEDATE DESC",
                string.Join(" OR ", conditions));
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return;
            }

            isInMappingTable = true;
            materialCategoryBatchCode = ReadString(rows[0], "MaterialCategoryBatchCode");
        }

        public static bool IsAudited(Context ctx, string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_BD_MATERIAL WHERE FMATERIALID = {1}",
                DocumentStatusField,
                materialId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string materialId)
        {
            return IsCheckboxTrue(ctx, materialId, MesSyncedField, "MesSynced");
        }

        /// <summary>是否勾选「是否需要同步MES」（F_NSP_iSMES）。未勾选则不同步。</summary>
        public static bool IsNeedSyncToMes(Context ctx, string materialId)
        {
            return IsCheckboxTrue(ctx, materialId, NeedSyncToMesField, "NeedSyncToMes");
        }

        private static bool IsCheckboxTrue(
            Context ctx,
            string materialId,
            string fieldName,
            string aliasName)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS {1} FROM T_BD_MATERIAL WHERE FMATERIALID = {2}",
                fieldName,
                aliasName,
                materialId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0][aliasName] ?? rows[0][fieldName];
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

        public static void MarkSynced(Context ctx, string materialId)
        {
            string sql = string.Format(
                "UPDATE T_BD_MATERIAL SET {0} = '1' WHERE FMATERIALID = {1}",
                MesSyncedField,
                materialId);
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
