using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.OutStockApply.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply
{
    internal static class MesOutStockApplySyncExecutor
    {
        private static readonly MesOutStockApplyClient ApplyClient = new MesOutStockApplyClient();

        public static void SyncOutboundOrder(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity,
            bool skipIfSynced)
        {
            string billId = MesOutStockApplyMapper.GetBillId(billEntity);
            ValidateBillId(billId);

            if (skipIfSynced && MesOutStockApplySyncStore.IsSynced(ctx, billId))
            {
                return;
            }

            MesOutStockApplyDbRow row = MesOutStockApplyBillLoader.LoadForSync(ctx, businessInfo, billEntity);
            if (!MesWarehouseManagementSystemChecker.ShouldSyncInventoryByWarehouseCode(ctx, row.WarehouseCode))
            {
                return;
            }

            MesOutboundOrderImportRequest request = MesOutStockApplyMapper.MapOutbound(row);
            ApplyClient.ImportOutbound(request);
            MesOutStockApplySyncStore.MarkSynced(ctx, billId);
        }

        public static void SyncBatchNo(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity)
        {
            // 与单据同步同一门槛：仓库管理系统非 MES_ERP 时不推批次。
            MesOutStockApplyDbRow gateRow = MesOutStockApplyBillLoader.LoadForSync(ctx, businessInfo, billEntity);
            if (!MesWarehouseManagementSystemChecker.ShouldSyncInventoryByWarehouseCode(ctx, gateRow.WarehouseCode))
            {
                return;
            }

            DynamicObject fullBill = MesOutStockApplyBillLoader.LoadBillEntity(ctx, businessInfo, billEntity);
            IList<MesInventoryBatchDbRow> batchRows = MesOutStockApplyEntityReader.ReadBatchRows(fullBill);
            if (batchRows == null || batchRows.Count == 0)
            {
                string billId = MesOutStockApplyMapper.GetBillId(billEntity);
                if (!string.IsNullOrWhiteSpace(billId) && Regex.IsMatch(billId, @"^\d+$"))
                {
                    batchRows = MesOutStockApplySyncStore.LoadBatchRows(ctx, billId);
                }
            }

            MesBatchNoBulkSaveRequest request = MesOutStockApplyMapper.MapBatchNoRequest(batchRows);
            if (request.List == null || request.List.Count == 0)
            {
                return;
            }

            ApplyClient.BulkSaveBatchNo(request);
        }

        private static void ValidateBillId(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId) || !Regex.IsMatch(billId, @"^\d+$"))
            {
                throw new InvalidOperationException("单据内码无效：" + billId);
            }
        }
    }
}
