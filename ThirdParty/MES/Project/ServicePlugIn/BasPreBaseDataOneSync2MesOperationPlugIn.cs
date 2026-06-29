using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Project.ServicePlugIn
{
    /// <summary>
    /// 研发项目（BAS_PreBaseDataOne）空操作 F_NSP_2Mes 及审核 Audit：将已审核研发项目同步至 MES。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：研发项目同步MES（操作码 F_NSP_2Mes / Audit）")]
    public class BasPreBaseDataOneSync2MesOperationPlugIn : AbstractOperationServicePlugIn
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
                SyncOneProject(entity, skipIfSynced);
            }
        }

        private void SyncOneProject(DynamicObject entity, bool skipIfSynced)
        {
            string projectId = MesProjectMapper.GetProjectId(entity);
            if (string.IsNullOrWhiteSpace(projectId) || !Regex.IsMatch(projectId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取研发项目内码。");
            }

            try
            {
                MesProjectSyncExecutor.SyncProject(this.Context, projectId, skipIfSynced);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
