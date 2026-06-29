using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.ServicePlugIn
{
    /// <summary>
    /// 物料清单（ENG_BOM）空操作 F_NSP_3Mes：将选中物料清单子项关联的替代方案同步至 MES。
    /// 仅使用组织编码 100 的物料清单会同步；子项未维护替代方案（T_ENG_BOMCHILD_A.FSUBSTITUTIONID）时跳过，不报错。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：物料清单替代方案同步MES（操作码 F_NSP_3Mes）")]
    public class EngBomAlternativePlanSync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_3Mes";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            e.FieldKeys.Add("Id");
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            if (!string.Equals(FormOperation.Operation, SyncOperationKey, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (e.DataEntitys == null || e.DataEntitys.Length == 0)
            {
                return;
            }

            foreach (DynamicObject entity in e.DataEntitys)
            {
                SyncOneBom(entity);
            }
        }

        private void SyncOneBom(DynamicObject entity)
        {
            string bomId = MesAlternativePlanMapper.GetBomId(entity);
            if (string.IsNullOrWhiteSpace(bomId) || !Regex.IsMatch(bomId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取物料清单内码。");
            }

            try
            {
                MesAlternativePlanSyncExecutor.SyncFromBom(this.Context, bomId);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
