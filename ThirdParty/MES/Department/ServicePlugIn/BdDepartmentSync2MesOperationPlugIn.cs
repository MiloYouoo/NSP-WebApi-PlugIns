using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Department.ServicePlugIn
{
    /// <summary>
    /// 部门（BD_Department）空操作 F_NSP_2Mes 及审核 Audit：将已审核部门同步至 MES。
    /// 未同步时走创建接口；已同步（F_NSP_MES 已勾选）时手动同步与审核均走修改接口。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：部门同步MES（操作码 F_NSP_2Mes / Audit）")]
    public class BdDepartmentSync2MesOperationPlugIn : AbstractOperationServicePlugIn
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

            foreach (DynamicObject entity in e.DataEntitys)
            {
                SyncOneDepartment(entity);
            }
        }

        private void SyncOneDepartment(DynamicObject entity)
        {
            string deptId = MesDepartmentMapper.GetDeptId(entity);
            if (string.IsNullOrWhiteSpace(deptId) || !Regex.IsMatch(deptId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取部门内码。");
            }

            try
            {
                MesDepartmentSyncExecutor.SyncDepartment(this.Context, deptId);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
