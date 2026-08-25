using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Material;
using NSP.Robin.WebApi.ThirdParty.MES.Material.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialPoCategory.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialPoCategory
{
    /// <summary>
    /// 对照表审核/按钮：按物料编码找 100 组织物料，仅同步 MES 物料导入接口（不同步附件）。
    /// </summary>
    internal static class MesMaterialPoCategorySyncExecutor
    {
        private static readonly MesMaterialClient MaterialClient = new MesMaterialClient();

        public static void SyncByMappingId(Context ctx, string mappingId, bool skipIfSynced)
        {
            ValidateId(mappingId, "对照表内码无效");

            if (!MesMaterialPoCategorySyncStore.IsAudited(ctx, mappingId))
            {
                throw new InvalidOperationException("对照表未审核，FID=" + mappingId);
            }

            MesMaterialPoCategoryDbRow mapping = MesMaterialPoCategorySyncStore.LoadMapping(ctx, mappingId);
            if (string.IsNullOrWhiteSpace(mapping.MaterialNumber))
            {
                throw new InvalidOperationException(
                    "对照表未关联有效物料，FID=" + mappingId + "，F_WLBM=" + mapping.MaterialId);
            }

            string org100MaterialId = MesMaterialPoCategorySyncStore.FindOrg100MaterialIdByNumber(
                ctx,
                mapping.MaterialNumber);
            if (string.IsNullOrWhiteSpace(org100MaterialId))
            {
                throw new InvalidOperationException(
                    "未找到使用组织 100 下的物料，物料编码=" + mapping.MaterialNumber);
            }

            SyncOrg100Material(ctx, org100MaterialId, mapping.MaterialCategoryBatchCode, skipIfSynced);
        }

        private static void SyncOrg100Material(
            Context ctx,
            string materialId,
            string materialCategoryBatchCode,
            bool skipIfSynced)
        {
            if (skipIfSynced && MesMaterialSyncStore.IsSynced(ctx, materialId))
            {
                return;
            }

            if (!MesMaterialSyncStore.IsAudited(ctx, materialId))
            {
                throw new InvalidOperationException("组织 100 物料未审核，FMATERIALID=" + materialId);
            }

            MesMaterialDbRow row = MesMaterialSyncStore.LoadMesData(ctx, materialId);
            // 以本次对照表的批次编码为准写入 WLPCBM__c。
            row.IsInMaterialCategoryBatchMapping = true;
            row.MaterialCategoryBatchCode = materialCategoryBatchCode?.Trim() ?? string.Empty;

            if (MesMaterialMapper.IsVirtualMaterial(row.ErpClsId))
            {
                MesMaterialVirtualImportRequest virtualRequest = MesMaterialMapper.MapVirtual(row);
                MaterialClient.ImportVirtual(virtualRequest);
            }
            else
            {
                MesMaterialImportRequest request = MesMaterialMapper.Map(row);
                MaterialClient.Import(request);
            }

            MesMaterialSyncStore.MarkSynced(ctx, materialId);
        }

        public static string GetMappingId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FID", "MappingId" };
            foreach (string key in keys)
            {
                try
                {
                    object val = entity[key];
                    if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                    {
                        return val.ToString().Trim();
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static void ValidateId(string id, string messagePrefix)
        {
            if (string.IsNullOrWhiteSpace(id) || !Regex.IsMatch(id, @"^\d+$"))
            {
                throw new InvalidOperationException(messagePrefix + "：" + id);
            }
        }
    }
}
