using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder
{
    /// <summary>
    /// 计划订单同步 MES 生产工单的共用执行逻辑（按钮操作与审核操作共用）。
    /// 生产车间（PrdDeptId）对应部门 F_NSP_System 非 MES_ERP 时静默跳过，不标记计划订单已同步。
    /// </summary>
    internal static class MesWorkOrderSyncExecutor
    {
        private static readonly MesWorkOrderClient WorkOrderClient = new MesWorkOrderClient();

        public static void SyncWorkOrder(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity,
            bool skipIfSynced)
        {
            string billId = MesWorkOrderMapper.GetBillId(billEntity);
            ValidateBillId(billId);

            if (skipIfSynced && MesWorkOrderSyncStore.IsSynced(ctx, billId))
            {
                return;
            }

            if (!MesWorkOrderSyncStore.IsAudited(ctx, billId))
            {
                throw new InvalidOperationException("计划订单未审核，FID=" + billId);
            }

            MesWorkOrderDbRow row = MesWorkOrderBillLoader.LoadForSync(ctx, businessInfo, billEntity);
            if (!MesWorkOrderSyncStore.IsPrdDeptMesEnabled(ctx, row.PrdDeptId))
            {
                return;
            }

            MesWorkOrderImportRequest request = MesWorkOrderMapper.Map(row);
            WorkOrderClient.Import(request);
            MesWorkOrderSyncStore.MarkSynced(ctx, billId);
        }

        private static void ValidateBillId(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId) || !Regex.IsMatch(billId, @"^\d+$"))
            {
                throw new InvalidOperationException("计划订单内码无效：" + billId);
            }
        }
    }
}
