using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto;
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

        public static void SyncBom(Context ctx, string bomId, bool skipIfSynced)
        {
            ValidateBomId(bomId);

            if (skipIfSynced && MesBomSyncStore.IsSynced(ctx, bomId))
            {
                return;
            }

            if (!MesBomSyncStore.IsAudited(ctx, bomId))
            {
                throw new InvalidOperationException("物料清单未审核，FID=" + bomId);
            }

            MesBomDbRow row = MesBomSyncStore.LoadMesData(ctx, bomId);
            MesBomImportRequest request = MesBomMapper.Map(row);
            BomClient.Import(request);
            MesBomSyncStore.MarkSynced(ctx, bomId);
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
