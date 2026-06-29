using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Purpose.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Purpose
{
    /// <summary>
    /// 领料用途同步 MES 的共用执行逻辑（按钮操作与审核操作共用）。
    /// </summary>
    internal static class MesPurposeSyncExecutor
    {
        private static readonly MesPurposeClient PurposeClient = new MesPurposeClient();

        public static void SyncPurpose(Context ctx, string purposeId, bool skipIfSynced)
        {
            ValidatePurposeId(purposeId);

            if (skipIfSynced && MesPurposeSyncStore.IsSynced(ctx, purposeId))
            {
                return;
            }

            if (!MesPurposeSyncStore.IsAudited(ctx, purposeId))
            {
                throw new InvalidOperationException("领料用途未审核，FID=" + purposeId);
            }

            MesPurposeDbRow row = MesPurposeSyncStore.LoadMesData(ctx, purposeId);
            MesPurposeImportRequest request = MesPurposeMapper.Map(row);
            PurposeClient.Create(request);
            MesPurposeSyncStore.MarkSynced(ctx, purposeId);
        }

        private static void ValidatePurposeId(string purposeId)
        {
            if (string.IsNullOrWhiteSpace(purposeId) || !Regex.IsMatch(purposeId, @"^\d+$"))
            {
                throw new InvalidOperationException("领料用途内码无效：" + purposeId);
            }
        }
    }
}
