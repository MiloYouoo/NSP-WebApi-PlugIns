using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirect;
using System;
using System.ComponentModel;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.ServicePlugIn
{
    /// <summary>
    /// 直接调拨单（STK_TransferDirect）审核 / F_NSP_3MES：
    /// 调出仓管理系统为 MES_ERP、调入仓为 WDT 时调用 MES 入库执行接口；
    /// 否则静默跳过。写在事务外，结果回写 F_NSP_MesReturn。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：直接调拨单审核执行MES入库（Audit / F_NSP_3MES）")]
    public class StkTransferDirectInboundExecute2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_3MES";
        private const string AuditOperationKey = "Audit";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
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
            e.FieldKeys.Add(entryProperty + ".UnitId.Number");
            e.FieldKeys.Add(entryProperty + "." + MesTransferDirectInboundExecuteApiConfig.VarianceQtyField);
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
            e.FieldKeys.Add(entryProperty + "." + MesTransferDirectInboundExecuteApiConfig.ShortageField);
            e.FieldKeys.Add(entryProperty + "." + MesTransferDirectInboundExecuteApiConfig.MesReturnField);
        }

        public override void AfterExecuteOperationTransaction(AfterExecuteOperationTransaction e)
        {
            base.AfterExecuteOperationTransaction(e);

            string operation = FormOperation.Operation;
            bool isAudit = string.Equals(operation, AuditOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isSyncButton = string.Equals(operation, SyncOperationKey, StringComparison.OrdinalIgnoreCase);
            if (!isAudit && !isSyncButton)
            {
                return;
            }

            if (e.DataEntitys == null || e.DataEntitys.Length == 0)
            {
                return;
            }

            foreach (DynamicObject entity in e.DataEntitys)
            {
                MesTransferDirectInboundExecuteExecutor.SyncInboundExecute(
                    this.Context,
                    this.BusinessInfo,
                    entity);
            }
        }
    }
}
