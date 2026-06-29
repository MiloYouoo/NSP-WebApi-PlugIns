using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Purpose.ServicePlugIn
{
    /// <summary>
    /// 领料用途（标识 k33d9d41b1d094ff79b652727fa93cde1，表 QDQP_t_Cust100005）
    /// 空操作 F_NSP_2Mes 及审核 Audit：将已审核领料用途同步至 MES。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：领料用途同步MES（操作码 F_NSP_2Mes / Audit）")]
    public class Cust100005Sync2MesOperationPlugIn : AbstractOperationServicePlugIn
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
                SyncOnePurpose(entity, skipIfSynced);
            }
        }

        private void SyncOnePurpose(DynamicObject entity, bool skipIfSynced)
        {
            string purposeId = MesPurposeMapper.GetPurposeId(entity);
            if (string.IsNullOrWhiteSpace(purposeId) || !Regex.IsMatch(purposeId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取领料用途内码。");
            }

            try
            {
                MesPurposeSyncExecutor.SyncPurpose(this.Context, purposeId, skipIfSynced);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
