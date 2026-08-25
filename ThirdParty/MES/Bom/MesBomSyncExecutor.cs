using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Material;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom
{
    /// <summary>
    /// 物料清单同步 MES 的共用执行逻辑（按钮操作与审核操作共用）。
    /// </summary>
    internal static class MesBomSyncExecutor
    {
        private static readonly MesBomClient BomClient = new MesBomClient();

        /// <param name="isSyncButton">true=手动同步按钮（新增，已同步则跳过）；false=审核（已同步则更新，未同步则新增）。</param>
        public static void SyncBom(Context ctx, string bomId, bool isSyncButton)
        {
            ValidateBomId(bomId);

            // 仅同步集团组织（使用组织编码 100），分配到其他组织的副本静默跳过，避免重复推送。
            if (!MesBomSyncStore.IsAllowedUseOrgBom(ctx, bomId))
            {
                return;
            }

            if (!MesBomSyncStore.IsAudited(ctx, bomId))
            {
                throw new InvalidOperationException("物料清单未审核，FID=" + bomId);
            }

            bool isSynced = MesBomSyncStore.IsSynced(ctx, bomId);
            if (isSyncButton)
            {
                if (isSynced)
                {
                    return;
                }

                CreateBom(ctx, bomId);
                MesBomSyncStore.MarkSynced(ctx, bomId);
                return;
            }

            if (isSynced)
            {
                UpdateBom(ctx, bomId);
                return;
            }

            CreateBom(ctx, bomId);
            MesBomSyncStore.MarkSynced(ctx, bomId);
        }

        private static void CreateBom(Context ctx, string bomId)
        {
            MesBomDbRow row = MesBomSyncStore.LoadMesData(ctx, bomId);
            if (MesMaterialMapper.IsVirtualMaterial(row.ErpClsId))
            {
                BomClient.ImportVirtual(MesBomMapper.MapCreateVirtual(row));
                return;
            }

            BomClient.Import(MesBomMapper.MapCreateNonVirtual(row));
        }

        private static void UpdateBom(Context ctx, string bomId)
        {
            MesBomDbRow row = MesBomSyncStore.LoadMesData(ctx, bomId);
            if (MesMaterialMapper.IsVirtualMaterial(row.ErpClsId))
            {
                BomClient.ImportVirtual(MesBomMapper.MapUpdateVirtual(row));
                return;
            }

            MesBomDetailSnapshot detail = BomClient.QueryDetail(
                row.MaterialNumber.Trim(),
                row.Number.Trim());
            BomClient.Import(MesBomMapper.MapUpdateNonVirtual(row, detail));
        }

        private static void ValidateBomId(string bomId)
        {
            if (string.IsNullOrWhiteSpace(bomId) || !Regex.IsMatch(bomId, @"^\d+$"))
            {
                throw new InvalidOperationException("物料清单内码无效：" + bomId);
            }
        }
    }
}
