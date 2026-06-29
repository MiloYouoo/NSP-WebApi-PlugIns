using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.Dto;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan
{
    /// <summary>
    /// 物料清单子项替代方案同步 MES 的执行逻辑。
    /// 注意：替代方案不使用 F_NSP_MES 同步标识；该字段仅用于物料清单本体同步（F_NSP_2Mes）。
    /// </summary>
    internal static class MesAlternativePlanSyncExecutor
    {
        private static readonly MesAlternativePlanClient AlternativePlanClient = new MesAlternativePlanClient();

        public static void SyncFromBom(Context ctx, string bomId)
        {
            ValidateBomId(bomId);

            if (!MesAlternativePlanSyncStore.IsAllowedUseOrgBom(ctx, bomId))
            {
                return;
            }

            IList<MesBomSubstitutionLinkRow> links = MesAlternativePlanSyncStore.LoadBomSubstitutionLinks(ctx, bomId);
            if (links == null || links.Count == 0)
            {
                return;
            }

            foreach (MesBomSubstitutionLinkRow link in links)
            {
                MesAlternativePlanDbRow row = MesAlternativePlanSyncStore.LoadSubstitutionPlan(ctx, link);
                MesAlternativePlanImportRequest request = MesAlternativePlanMapper.Map(row);
                AlternativePlanClient.Import(request);
            }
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
