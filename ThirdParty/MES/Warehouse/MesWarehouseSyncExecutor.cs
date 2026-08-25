using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse
{
    internal enum MesWarehouseSyncOutcome
    {
        Synced,
        SkippedUnsupportedType
    }

    /// <summary>
    /// 仓库同步 MES 的共用执行逻辑（按钮操作与审核操作共用）。
    /// </summary>
    internal static class MesWarehouseSyncExecutor
    {
        private static readonly MesWarehouseClient WarehouseClient = new MesWarehouseClient();

        /// <summary>
        /// 同步仓库至 MES。非普通/车间仓库静默跳过，不勾选 F_NSP_MES。
        /// 已勾选 F_NSP_MES 时走修改接口；手动同步与审核行为一致。
        /// </summary>
        public static MesWarehouseSyncOutcome SyncWarehouse(Context ctx, string stockId)
        {
            ValidateStockId(stockId);

            if (!MesWarehouseSyncStore.IsAudited(ctx, stockId))
            {
                throw new InvalidOperationException("仓库未审核，FSTOCKID=" + stockId);
            }

            MesWarehouseDbRow row = MesWarehouseSyncStore.LoadMesData(ctx, stockId);
            if (!MesWarehouseMapper.TryMap(row, out MesWarehouseImportRequest warehouseRequest,
                    out MesWarehouseAttrFields attrFields))
            {
                return MesWarehouseSyncOutcome.SkippedUnsupportedType;
            }

            bool isUpdate = MesWarehouseSyncStore.IsSynced(ctx, stockId);
            if (isUpdate)
            {
                MesWarehouseUpdateRequest updateRequest = MesWarehouseMapper.MapUpdate(row);
                WarehouseClient.Update(updateRequest, attrFields);
            }
            else
            {
                WarehouseClient.Create(warehouseRequest, attrFields);
            }

            MesWarehouseSyncStore.MarkSynced(ctx, stockId);
            return MesWarehouseSyncOutcome.Synced;
        }

        private static void ValidateStockId(string stockId)
        {
            if (string.IsNullOrWhiteSpace(stockId) || !Regex.IsMatch(stockId, @"^\d+$"))
            {
                throw new InvalidOperationException("仓库内码无效：" + stockId);
            }
        }
    }
}
