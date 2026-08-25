using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialPoCategory.ServicePlugIn
{
    /// <summary>
    /// 物料产品类别批次编码对照表（标识 kacf3862148ba402fa6b2cd6531977cd1，表 NSP_LWCPPLPCDZB）
    /// 空操作 F_NSP_2Mes 及审核 Audit：按 F_WLBM 物料编码定位组织 100 物料，同步 MES 物料导入接口；
    /// customFields.WLPCBM__c 取对照表 F_WLLBPCBM。不同步附件接口。
    /// 按钮：组织 100 物料已同步（F_NSP_MES）时跳过；审核始终导入。
    /// 不判断物料「是否需要同步MES」。对照表录入组织不参与判断，一律以 100 组织物料为准。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：物料产品类别批次编码对照表同步MES物料（操作码 F_NSP_2Mes / Audit）")]
    public class MaterialPoCategorySync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_2Mes";
        private const string AuditOperationKey = "Audit";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            e.FieldKeys.Add("Id");
            e.FieldKeys.Add("F_WLBM");
            e.FieldKeys.Add("F_WLLBPCBM");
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
                SyncOneMapping(entity, skipIfSynced);
            }
        }

        private void SyncOneMapping(DynamicObject entity, bool skipIfSynced)
        {
            string mappingId = MesMaterialPoCategorySyncExecutor.GetMappingId(entity);
            if (string.IsNullOrWhiteSpace(mappingId) || !Regex.IsMatch(mappingId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取对照表内码。");
            }

            try
            {
                MesMaterialPoCategorySyncExecutor.SyncByMappingId(this.Context, mappingId, skipIfSynced);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
