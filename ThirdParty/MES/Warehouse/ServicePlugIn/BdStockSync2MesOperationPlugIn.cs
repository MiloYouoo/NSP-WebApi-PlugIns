using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse.ServicePlugIn
{
    /// <summary>
    /// 仓库（BD_STOCK）空操作 F_NSP_2Mes 及审核 Audit：将已审核仓库同步至 MES。
    /// 仅普通仓库、车间仓库同步；其他仓库属性跳过且不勾选 F_NSP_MES。
    /// 已同步（F_NSP_MES 已勾选）时手动同步与审核均走修改接口。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：仓库同步MES（操作码 F_NSP_2Mes / Audit）")]
    public class BdStockSync2MesOperationPlugIn : AbstractOperationServicePlugIn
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
                SyncOneStock(entity);
            }
        }

        private void SyncOneStock(DynamicObject entity)
        {
            string stockId = MesWarehouseMapper.GetStockId(entity);
            if (string.IsNullOrWhiteSpace(stockId) || !Regex.IsMatch(stockId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取仓库内码。");
            }

            try
            {
                MesWarehouseSyncExecutor.SyncWarehouse(this.Context, stockId);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
