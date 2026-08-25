using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirect.ServicePlugIn
{
    /// <summary>
    /// 直接调拨单（STK_TransferDirect）：
    /// Save 同步批次、Submit / F_NSP_2Mes 同步 MES 入库单；
    /// 均要求调出仓库为 ERP、调入仓库为 MES_ERP，否则静默跳过。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：直接调拨单同步MES（Save批次 / Submit / F_NSP_2Mes）")]
    public class StkTransferDirectSync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_2Mes";
        private const string SubmitOperationKey = "Submit";
        private const string SaveOperationKey = "Save";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            PrepareTransferFields(e);
        }

        internal static void PrepareTransferFields(PreparePropertysEventArgs e)
        {
            e.FieldKeys.Add("Id");
            e.FieldKeys.Add("BillNo");
            e.FieldKeys.Add("Note");
            PrepareEntryFields(e, MesTransferDirectFormConfig.EntryProperty);
            PrepareEntryFields(e, MesTransferDirectFormConfig.EntryEntityKey);
            PrepareEntryFields(e, MesTransferDirectFormConfig.AlternateEntryProperty);
        }

        private static void PrepareEntryFields(PreparePropertysEventArgs e, string entryProperty)
        {
            if (string.IsNullOrWhiteSpace(entryProperty))
            {
                return;
            }

            e.FieldKeys.Add(entryProperty);
            e.FieldKeys.Add(entryProperty + ".Id");
            e.FieldKeys.Add(entryProperty + ".Seq");
            e.FieldKeys.Add(entryProperty + ".MaterialId");
            e.FieldKeys.Add(entryProperty + ".UnitId");
            e.FieldKeys.Add(entryProperty + ".UnitId.Name");
            e.FieldKeys.Add(entryProperty + ".UnitId.Number");
            e.FieldKeys.Add(entryProperty + ".Qty");
            e.FieldKeys.Add(entryProperty + ".SrcStockId");
            e.FieldKeys.Add(entryProperty + ".DestStockId");
            e.FieldKeys.Add(entryProperty + ".Lot");
            e.FieldKeys.Add(entryProperty + ".DestLot");
            e.FieldKeys.Add(entryProperty + ".Lot_Text");
            e.FieldKeys.Add(entryProperty + ".ProduceDate");
            e.FieldKeys.Add(entryProperty + ".ExpiryDate");
            e.FieldKeys.Add(entryProperty + ".DestProduceDate");
            e.FieldKeys.Add(entryProperty + ".DestExpiryDate");
            e.FieldKeys.Add(entryProperty + ".EntryNote");
            e.FieldKeys.Add(entryProperty + ".DestStockStatusId");
            e.FieldKeys.Add(entryProperty + ".DestStockStatusId.Name");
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
                    SyncInboundOrder(entity, skipIfSynced);
                }
            }
        }

        private void SyncBatch(DynamicObject entity)
        {
            try
            {
                MesTransferDirectSyncExecutor.SyncBatchNo(
                    this.Context,
                    this.BusinessInfo,
                    entity);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }

        private void SyncInboundOrder(DynamicObject entity, bool skipIfSynced)
        {
            try
            {
                MesTransferDirectSyncExecutor.SyncInboundOrder(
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
