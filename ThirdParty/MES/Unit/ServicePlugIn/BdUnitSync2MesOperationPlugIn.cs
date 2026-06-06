using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Unit.ServicePlugIn
{
    /// <summary>
    /// 计量单位（BD_UNIT）空操作 F_NSP_2Mes：将已审核单位同步至 MES。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：计量单位同步MES（操作码 F_NSP_2Mes）")]
    public class BdUnitSync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_2Mes";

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
                SyncOneUnit(entity);
            }
        }

        private void SyncOneUnit(DynamicObject entity)
        {
            string unitId = MesUnitMapper.GetUnitId(entity);
            if (string.IsNullOrWhiteSpace(unitId) || !Regex.IsMatch(unitId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取计量单位内码。");
            }

            try
            {
                MesUnitSyncExecutor.SyncUnit(this.Context, unitId, skipIfSynced: true);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
