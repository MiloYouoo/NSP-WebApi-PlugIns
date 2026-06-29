using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Supplier.ServicePlugIn
{
    /// <summary>
    /// 供应商（BD_Supplier）空操作 F_NSP_2Mes 及审核 Audit：将已审核供应商同步至 MES。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：供应商同步MES（操作码 F_NSP_2Mes / Audit）")]
    public class BdSupplierSync2MesOperationPlugIn : AbstractOperationServicePlugIn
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
                SyncOneSupplier(entity, skipIfSynced);
            }
        }

        private void SyncOneSupplier(DynamicObject entity, bool skipIfSynced)
        {
            string supplierId = MesSupplierMapper.GetSupplierId(entity);
            if (string.IsNullOrWhiteSpace(supplierId) || !Regex.IsMatch(supplierId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取供应商内码。");
            }

            try
            {
                MesSupplierSyncExecutor.SyncSupplier(this.Context, supplierId, skipIfSynced);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
