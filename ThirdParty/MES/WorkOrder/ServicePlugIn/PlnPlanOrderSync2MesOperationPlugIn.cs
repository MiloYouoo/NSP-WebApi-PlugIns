using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.ServicePlugIn
{
    /// <summary>
    /// 计划订单（PLN_PLANORDER）空操作 F_NSP_2Mes 及审核 Audit：将已审核计划订单同步至 MES 生产工单。
    /// 仅生产车间（PrdDeptId）对应部门 F_NSP_System = MES_ERP 时同步，否则静默跳过。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：计划订单同步MES生产工单（操作码 F_NSP_2Mes / Audit）")]
    public class PlnPlanOrderSync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_2Mes";
        private const string AuditOperationKey = "Audit";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            e.FieldKeys.Add("Id");
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            string operation = FormOperation.Operation;
            bool isSyncButton = string.Equals(operation, SyncOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isAudit = string.Equals(operation, AuditOperationKey, StringComparison.OrdinalIgnoreCase);
            if (!isSyncButton && !isAudit)
            {
                return;
            }

            if (e.DataEntitys == null || e.DataEntitys.Length == 0)
            {
                return;
            }

            bool skipIfSynced = isSyncButton;
            foreach (DynamicObject entity in e.DataEntitys)
            {
                SyncOnePlanOrder(entity, skipIfSynced);
            }
        }

        private void SyncOnePlanOrder(DynamicObject entity, bool skipIfSynced)
        {
            string billId = MesWorkOrderMapper.GetBillId(entity);
            if (string.IsNullOrWhiteSpace(billId) || !Regex.IsMatch(billId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取计划订单内码。");
            }

            try
            {
                MesWorkOrderSyncExecutor.SyncWorkOrder(
                    this.Context,
                    this.BusinessInfo,
                    entity,
                    skipIfSynced);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
