using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material.ServicePlugIn
{
    /// <summary>
    /// 物料（BD_MATERIAL）空操作 F_NSP_2Mes 及审核 Audit：将已审核物料同步至 MES。
    /// 仅使用组织编码 100（集团）的物料会同步；分配到其他组织的副本静默跳过。
    /// 流程与第一版 FileId 附件方案一致：物料导入后立即同步附件（同在 EndOperationTransaction）。
    /// 未勾选「是否需要同步MES」（F_NSP_iSMES）时跳过物料与附件同步。
    /// 按钮：物料已同步则跳过主数据导入，但附件仍会执行（便于批量补图）。
    /// 审核：始终导入物料，再同步附件。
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

            foreach (DynamicObject entity in e.DataEntitys)
            {
                SyncOneMaterial(entity, isSyncButton);
            }
        }

        private void SyncOneMaterial(DynamicObject entity, bool isSyncButton)
        {
            string materialId = MesMaterialMapper.GetMaterialId(entity);
            if (string.IsNullOrWhiteSpace(materialId) || !Regex.IsMatch(materialId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取物料内码。");
            }

            try
            {
                // 未勾选「是否需要同步MES」则整单跳过（审核/按钮均生效）。
                if (!MesMaterialSyncStore.IsNeedSyncToMes(this.Context, materialId))
                {
                    return;
                }

                // 1）物料主数据：按钮遇到已同步可跳过；审核始终导入。
                MesMaterialSyncExecutor.SyncMaterial(this.Context, materialId, skipIfSynced: isSyncButton);

                // 2）附件：审核、按钮都执行。
                //    即使上面因「已同步」跳过了物料导入，这里仍会补传/更新图片。
                MesMaterialAttachmentSyncExecutor.SyncMaterialAttachment(this.Context, materialId);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
