using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.ServicePlugIn
{
    /// <summary>
    /// 物料清单（ENG_BOM）空操作 F_NSP_2Mes 及审核 Audit：将已审核物料清单同步至 MES。
    /// 仅使用组织编码 100（集团）的物料清单会同步；分配到其他组织的副本静默跳过。
    /// 子项为树形单据体 FTreeEntity（TreeEntity），数据表 T_ENG_BOMCHILD。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：物料清单同步MES（操作码 F_NSP_2Mes / Audit）")]
    public class EngBomSync2MesOperationPlugIn : AbstractOperationServicePlugIn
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
                SyncOneBom(entity, isSyncButton);
            }
        }

        private void SyncOneBom(DynamicObject entity, bool isSyncButton)
        {
            string bomId = MesBomMapper.GetBomId(entity);
            if (string.IsNullOrWhiteSpace(bomId) || !Regex.IsMatch(bomId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取物料清单内码。");
            }

            try
            {
                MesBomSyncExecutor.SyncBom(this.Context, bomId, isSyncButton);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
