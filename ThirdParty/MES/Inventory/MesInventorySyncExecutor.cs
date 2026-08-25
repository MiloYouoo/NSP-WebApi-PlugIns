using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory
{
    internal static class MesInventorySyncExecutor
    {
        private static readonly MesInventoryClient InventoryClient = new MesInventoryClient();

        public static void SyncInventoryOrder(
            Context ctx,
            BusinessInfo businessInfo,
            KingdeeInventoryDocType docType,
            DynamicObject billEntity,
            bool skipIfSynced)
        {
            string billId = MesInventoryMapper.GetBillId(billEntity);
            ValidateBillId(billId);

            if (skipIfSynced && MesInventorySyncStore.IsSynced(ctx, docType, billId))
            {
                return;
            }

            MesInventoryDbRow row = MesInventoryBillLoader.LoadForSync(ctx, businessInfo, docType, billEntity);
            if (!MesWarehouseManagementSystemChecker.ShouldSyncInventoryByWarehouseCode(ctx, row.WarehouseCode))
            {
                return;
            }

            MesInventoryEventType eventType = MesInventoryDirectionResolver.Resolve(docType, row.StockDirect);

            if (eventType == MesInventoryEventType.Outbound)
            {
                MesOutboundOrderImportRequest request = MesInventoryMapper.MapOutbound(row, docType, eventType);
                InventoryClient.ImportOutbound(request);
            }
            else
            {
                MesInboundOrderImportRequest request = MesInventoryMapper.MapInbound(row, docType, eventType);
                InventoryClient.ImportInbound(request);
            }

            MesInventorySyncStore.MarkSynced(ctx, docType, billId);
        }

        public static void SyncBatchNo(
            Context ctx,
            BusinessInfo businessInfo,
            KingdeeInventoryDocType docType,
            DynamicObject billEntity)
        {
            // 与单据同步同一门槛：仓库管理系统非 MES_ERP 时不推批次。
            MesInventoryDbRow gateRow = MesInventoryBillLoader.LoadForSync(ctx, businessInfo, docType, billEntity);
            if (!MesWarehouseManagementSystemChecker.ShouldSyncInventoryByWarehouseCode(ctx, gateRow.WarehouseCode))
            {
                return;
            }

            DynamicObject fullBill = MesInventoryBillLoader.LoadBillEntity(ctx, businessInfo, docType, billEntity);
            IList<MesInventoryBatchDbRow> batchRows = MesInventoryEntityReader.ReadBatchRows(fullBill, docType);
            if (batchRows == null || batchRows.Count == 0)
            {
                string billId = MesInventoryMapper.GetBillId(billEntity);
                if (!string.IsNullOrWhiteSpace(billId) && Regex.IsMatch(billId, @"^\d+$"))
                {
                    batchRows = MesInventorySyncStore.LoadBatchRows(ctx, docType, billId);
                }
            }

            MesBatchNoBulkSaveRequest request = MesInventoryMapper.MapBatchNoRequest(batchRows);
            if (request.List == null || request.List.Count == 0)
            {
                return;
            }

            InventoryClient.BulkSaveBatchNo(request);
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
