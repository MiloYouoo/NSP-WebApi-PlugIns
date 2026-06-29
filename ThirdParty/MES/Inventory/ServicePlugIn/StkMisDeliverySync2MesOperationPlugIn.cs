using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory.ServicePlugIn
{
    /// <summary>
    /// 其他出库单（STK_MisDelivery）：
    /// Save 同步批次；Submit / F_NSP_2Mes 按库存方向路由至 MES 入/出库单。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：其他出库单同步MES（Save批次 / Submit / F_NSP_2Mes）")]
    public class StkMisDeliverySync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_2Mes";
        private const string SubmitOperationKey = "Submit";
        private const string SaveOperationKey = "Save";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            PrepareInventoryFields(e);
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            string operation = FormOperation.Operation;
            bool isSave = string.Equals(operation, SaveOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isSubmit = string.Equals(operation, SubmitOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isSyncButton = string.Equals(operation, SyncOperationKey, StringComparison.OrdinalIgnoreCase);
            if (!isSave && !isSubmit && !isSyncButton)
            {
                return;
            }

            if (e.DataEntitys == null || e.DataEntitys.Length == 0)
            {
                return;
            }

            bool skipIfSynced = isSubmit || isSyncButton;
            foreach (DynamicObject entity in e.DataEntitys)
            {
                if (isSave)
                {
                    SyncBatch(entity);
                }
                else
                {
                    SyncInventoryOrder(entity, skipIfSynced);
                }
            }
        }

        internal static void PrepareInventoryFields(PreparePropertysEventArgs e)
        {
            e.FieldKeys.Add("Id");
            e.FieldKeys.Add("BillNo");
            e.FieldKeys.Add("StockDirect");
            e.FieldKeys.Add("Note");
            // 明细：实体标识 FEntity，属性 BillEntry
            e.FieldKeys.Add("BillEntry");
            e.FieldKeys.Add("BillEntry.Id");
            e.FieldKeys.Add("BillEntry.Seq");
            e.FieldKeys.Add("BillEntry.MaterialId");
            e.FieldKeys.Add("BillEntry.UnitId");
            e.FieldKeys.Add("BillEntry.RealQty");
            e.FieldKeys.Add("BillEntry.Qty");
            e.FieldKeys.Add("BillEntry.BaseQty");
            e.FieldKeys.Add("BillEntry.StockId");
            e.FieldKeys.Add("BillEntry.Lot");
            e.FieldKeys.Add("BillEntry.Lot_Text");
            e.FieldKeys.Add("BillEntry.ProduceDate");
            e.FieldKeys.Add("BillEntry.ExpiryDate");
            e.FieldKeys.Add("BillEntry.EntryNote");
        }

        private void SyncBatch(DynamicObject entity)
        {
            try
            {
                MesInventorySyncExecutor.SyncBatchNo(
                    this.Context,
                    this.BusinessInfo,
                    KingdeeInventoryDocType.OtherOutbound,
                    entity);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }

        private void SyncInventoryOrder(DynamicObject entity, bool skipIfSynced)
        {
            try
            {
                MesInventorySyncExecutor.SyncInventoryOrder(
                    this.Context,
                    this.BusinessInfo,
                    KingdeeInventoryDocType.OtherOutbound,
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
