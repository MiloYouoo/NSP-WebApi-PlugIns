using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;

namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply.ServicePlugIn
{
    /// <summary>
    /// 出库申请单（STK_OutStockApply）：
    /// Save 同步批次；Audit / F_NSP_2Mes 同步至 MES 出库单（无库存方向，固定出库）。
    /// 仓库管理系统非 MES_ERP 时批次与单据均静默跳过。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：出库申请单同步MES（Save批次 / Audit / F_NSP_2Mes）")]
    public class StkOutStockApplySync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_2Mes";
        private const string AuditOperationKey = "Audit";
        private const string SaveOperationKey = "Save";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            PrepareApplyFields(e);
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            string operation = FormOperation.Operation;
            bool isSave = string.Equals(operation, SaveOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isSyncButton = string.Equals(operation, SyncOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isAudit = string.Equals(operation, AuditOperationKey, StringComparison.OrdinalIgnoreCase);
            if (!isSave && !isSyncButton && !isAudit)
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
                if (isSave)
                {
                    SyncBatch(entity);
                }
                else
                {
                    SyncOutboundOrder(entity, skipIfSynced);
                }
            }
        }

        internal static void PrepareApplyFields(PreparePropertysEventArgs e)
        {
            e.FieldKeys.Add("Id");
            e.FieldKeys.Add("BillNo");
            e.FieldKeys.Add("Note");
            // 明细：实体标识 FEntity，属性 BillEntry
            e.FieldKeys.Add("BillEntry");
            e.FieldKeys.Add("BillEntry.Id");
            e.FieldKeys.Add("BillEntry.Seq");
            e.FieldKeys.Add("BillEntry.MaterialId");
            e.FieldKeys.Add("BillEntry.UnitId");
            e.FieldKeys.Add("BillEntry.Qty");
            e.FieldKeys.Add("BillEntry.StockId");
            e.FieldKeys.Add("BillEntry.Lot");
            e.FieldKeys.Add("BillEntry.Lot_Text");
            e.FieldKeys.Add("BillEntry.ProduceDate");
            e.FieldKeys.Add("BillEntry.ExpiryDate");
            e.FieldKeys.Add("BillEntry.EntryNote");
            e.FieldKeys.Add("BillEntry.StockStatusId");
            e.FieldKeys.Add("BillEntry.StockStatusId.Name");
        }

        private void SyncBatch(DynamicObject entity)
        {
            try
            {
                MesOutStockApplySyncExecutor.SyncBatchNo(
                    this.Context,
                    this.BusinessInfo,
                    entity);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }

        private void SyncOutboundOrder(DynamicObject entity, bool skipIfSynced)
        {
            try
            {
                MesOutStockApplySyncExecutor.SyncOutboundOrder(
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
