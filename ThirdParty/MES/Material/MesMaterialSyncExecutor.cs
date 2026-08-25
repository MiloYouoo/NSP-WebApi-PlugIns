using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Material.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material
{
    /// <summary>
    /// 物料同步 MES 的共用执行逻辑（按钮操作与审核操作共用）。
    /// </summary>
    internal static class MesMaterialSyncExecutor
    {
        private static readonly MesMaterialClient MaterialClient = new MesMaterialClient();

        public static void SyncMaterial(Context ctx, string materialId, bool skipIfSynced)
        {
            ValidateMaterialId(materialId);

            // 仅同步集团组织（使用组织编码 100），分配到其他组织的副本静默跳过，避免重复推送。
            if (!MesMaterialSyncStore.IsAllowedUseOrgMaterial(ctx, materialId))
            {
                return;
            }

            // 未勾选「是否需要同步MES」则跳过。
            if (!MesMaterialSyncStore.IsNeedSyncToMes(ctx, materialId))
            {
                return;
            }

            if (skipIfSynced && MesMaterialSyncStore.IsSynced(ctx, materialId))
            {
                return;
            }

            if (!MesMaterialSyncStore.IsAudited(ctx, materialId))
            {
                throw new InvalidOperationException("物料未审核，FMATERIALID=" + materialId);
            }

            MesMaterialDbRow row = MesMaterialSyncStore.LoadMesData(ctx, materialId);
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

        private static void ValidateMaterialId(string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId) || !Regex.IsMatch(materialId, @"^\d+$"))
            {
                throw new InvalidOperationException("物料内码无效：" + materialId);
            }
        }
    }
}
