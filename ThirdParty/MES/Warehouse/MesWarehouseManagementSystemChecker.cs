using Kingdee.BOS;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse
{
    /// <summary>
    /// 按金蝶仓库基础资料「管理系统」判断是否应同步 MES 库存单据。
    /// </summary>
    internal static class MesWarehouseManagementSystemChecker
    {
        /// <summary>
        /// 仓库管理系统为 MES_ERP 时才同步 MES；否则静默跳过。
        /// </summary>
        public static bool ShouldSyncInventoryByWarehouseCode(Context ctx, string warehouseCode)
        {
            if (string.IsNullOrWhiteSpace(warehouseCode))
            {
                return false;
            }

            return MesWarehouseSyncStore.IsMesErpWarehouseByCode(ctx, warehouseCode.Trim());
        }

        /// <summary>
        /// 直接调拨单：调出仓库为 ERP、调入仓库为 MES_ERP 时才同步 MES 入库单；否则静默跳过。
        /// </summary>
        public static bool ShouldSyncTransferDirect(Context ctx, string srcWarehouseCode, string destWarehouseCode)
        {
            if (string.IsNullOrWhiteSpace(srcWarehouseCode) || string.IsNullOrWhiteSpace(destWarehouseCode))
            {
                return false;
            }

            return MesWarehouseSyncStore.IsErpWarehouseByCode(ctx, srcWarehouseCode.Trim())
                && MesWarehouseSyncStore.IsMesErpWarehouseByCode(ctx, destWarehouseCode.Trim());
        }
    }
}
