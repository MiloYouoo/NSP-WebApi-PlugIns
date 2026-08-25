using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialDisable.ServicePlugIn
{
    /// <summary>
    /// 物料（BD_MATERIAL）禁用 Forbid / 反禁用 Enable：同步 MES 物料启用状态。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：物料禁用/反禁用同步MES（操作码 Forbid / Enable）")]
    public class BdMaterialDisable2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string ForbidOperationKey = "Forbid";
        private const string EnableOperationKey = "Enable";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            e.FieldKeys.Add("Id");
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            string operation = FormOperation.Operation;
            bool isForbid = string.Equals(operation, ForbidOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isEnable = string.Equals(operation, EnableOperationKey, StringComparison.OrdinalIgnoreCase);
            if (!isForbid && !isEnable)
            {
                return;
            }

            if (e.DataEntitys == null || e.DataEntitys.Length == 0)
            {
                return;
            }

            foreach (DynamicObject entity in e.DataEntitys)
            {
                SyncOneMaterial(entity, isForbid);
            }
        }

        private void SyncOneMaterial(DynamicObject entity, bool isForbid)
        {
            string materialId = MesMaterialDisableSyncExecutor.GetMaterialId(entity);
            if (string.IsNullOrWhiteSpace(materialId) || !Regex.IsMatch(materialId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取物料内码。");
            }

            try
            {
                if (isForbid)
                {
                    MesMaterialDisableSyncExecutor.DisableMaterial(this.Context, materialId);
                }
                else
                {
                    MesMaterialDisableSyncExecutor.EnableMaterial(this.Context, materialId);
                }
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
