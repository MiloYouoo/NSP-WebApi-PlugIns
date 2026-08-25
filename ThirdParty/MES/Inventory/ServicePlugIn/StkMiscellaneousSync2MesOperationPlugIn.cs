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
    /// 其他入库单（STK_MISCELLANEOUS）：
    /// 明细实体标识 FEntity，属性 STK_MISCELLANEOUSENTRY。
    /// 仓库管理系统非 MES_ERP 时批次与单据均静默跳过。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：其他入库单同步MES（Save批次 / Submit / F_NSP_2Mes）")]
    public class StkMiscellaneousSync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_2Mes";
        private const string SubmitOperationKey = "Submit";
        private const string SaveOperationKey = "Save";
        private const string EntryProperty = MesInventoryFormConfig.OtherInboundEntryProperty;

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            PrepareInboundFields(e);
        }

        internal static void PrepareInboundFields(PreparePropertysEventArgs e)
        {
            e.FieldKeys.Add("Id");
            e.FieldKeys.Add("BillNo");
            e.FieldKeys.Add("StockDirect");
            e.FieldKeys.Add("Note");
            e.FieldKeys.Add("StockId");
            e.FieldKeys.Add(EntryProperty);
            e.FieldKeys.Add(EntryProperty + ".Id");
            e.FieldKeys.Add(EntryProperty + ".Seq");
            e.FieldKeys.Add(EntryProperty + ".MaterialId");
            e.FieldKeys.Add(EntryProperty + ".UnitId");
            e.FieldKeys.Add(EntryProperty + ".UnitId.Name");
            e.FieldKeys.Add(EntryProperty + ".UnitId.Number");
            e.FieldKeys.Add(EntryProperty + ".RealQty");
            e.FieldKeys.Add(EntryProperty + ".Qty");
            e.FieldKeys.Add(EntryProperty + ".BaseQty");
            e.FieldKeys.Add(EntryProperty + ".StockId");
            e.FieldKeys.Add(EntryProperty + ".Lot");
            e.FieldKeys.Add(EntryProperty + ".Lot_Text");
            e.FieldKeys.Add(EntryProperty + ".ProduceDate");
            e.FieldKeys.Add(EntryProperty + ".ExpiryDate");
            e.FieldKeys.Add(EntryProperty + ".EntryNote");
            e.FieldKeys.Add(EntryProperty + ".StockStatusId");
            e.FieldKeys.Add(EntryProperty + ".StockStatusId.Name");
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

        private void SyncBatch(DynamicObject entity)
        {
            try
            {
                MesInventorySyncExecutor.SyncBatchNo(
                    this.Context,
                    this.BusinessInfo,
                    KingdeeInventoryDocType.OtherInbound,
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
                    KingdeeInventoryDocType.OtherInbound,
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
