using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material.ServicePlugIn
{
    /// <summary>
    /// 物料（BD_MATERIAL）空操作 F_NSP_2Mes 及审核 Audit：将已审核物料同步至 MES。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：物料同步MES（操作码 F_NSP_2Mes / Audit）")]
    public class BdMaterialSync2MesOperationPlugIn : AbstractOperationServicePlugIn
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
                SyncOneMaterial(entity, skipIfSynced);
            }
        }

        private void SyncOneMaterial(DynamicObject entity, bool skipIfSynced)
        {
            string materialId = MesMaterialMapper.GetMaterialId(entity);
            if (string.IsNullOrWhiteSpace(materialId) || !Regex.IsMatch(materialId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取物料内码。");
            }

            try
            {
                MesMaterialSyncExecutor.SyncMaterial(this.Context, materialId, skipIfSynced);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
