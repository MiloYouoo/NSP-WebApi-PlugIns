using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Unit.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Unit
{
    /// <summary>
    /// 计量单位同步 MES 的共用执行逻辑（按钮操作与执行计划共用）。
    /// </summary>
    internal static class MesUnitSyncExecutor
    {
        private static readonly MesUnitClient UnitClient = new MesUnitClient();

        public static void SyncUnit(Context ctx, string unitId, bool skipIfSynced)
        {
            ValidateUnitId(unitId);

            if (skipIfSynced && MesUnitSyncStore.IsSynced(ctx, unitId))
            {
                return;
            }

            if (!MesUnitSyncStore.IsAudited(ctx, unitId))
            {
                throw new InvalidOperationException("计量单位未审核，FUNITID=" + unitId);
            }

            MesUnitDbRow row = MesUnitSyncStore.LoadMesData(ctx, unitId);
            MesUnitImportRequest request = MesUnitMapper.Map(row);
            UnitClient.Import(request);
            MesUnitSyncStore.MarkSynced(ctx, unitId);
        }

        private static void ValidateUnitId(string unitId)
        {
            if (string.IsNullOrWhiteSpace(unitId) || !Regex.IsMatch(unitId, @"^\d+$"))
            {
                throw new InvalidOperationException("计量单位内码无效：" + unitId);
            }
        }
    }
}
