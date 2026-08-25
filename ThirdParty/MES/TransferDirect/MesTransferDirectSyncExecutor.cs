using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirect.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirect
{
    internal static class MesTransferDirectSyncExecutor
    {
        private static readonly MesInventoryClient InventoryClient = new MesInventoryClient();

        public static void SyncInboundOrder(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity,
            bool skipIfSynced)
        {
            string billId = MesTransferDirectMapper.GetBillId(billEntity);
            ValidateBillId(billId);

            if (skipIfSynced && MesTransferDirectSyncStore.IsSynced(ctx, billId))
            {
                return;
            }

            MesTransferDirectDbRow row = MesTransferDirectBillLoader.LoadForSync(ctx, businessInfo, billEntity);
            if (!MesWarehouseManagementSystemChecker.ShouldSyncTransferDirect(
                ctx,
                row.SrcWarehouseCode,
                row.DestWarehouseCode))
            {
                return;
            }

            MesInboundOrderImportRequest request = MesTransferDirectMapper.MapInbound(row);
            MesTransferDirectMapper.ValidateInboundRequestDates(request);
            InventoryClient.ImportInbound(request);
            MesTransferDirectSyncStore.MarkSynced(ctx, billId);
        }

        public static void SyncBatchNo(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity)
        {
            // 与单据同步同一门槛：调出仓 ERP + 调入仓 MES_ERP，否则不推批次。
            MesTransferDirectDbRow gateRow = MesTransferDirectBillLoader.LoadForSync(ctx, businessInfo, billEntity);
            if (!MesWarehouseManagementSystemChecker.ShouldSyncTransferDirect(
                ctx,
                gateRow.SrcWarehouseCode,
                gateRow.DestWarehouseCode))
            {
                return;
            }

            DynamicObject fullBill = MesTransferDirectBillLoader.LoadBillEntity(ctx, businessInfo, billEntity);
            IList<MesInventoryBatchDbRow> batchRows = MesTransferDirectEntityReader.ReadBatchRows(fullBill);
            if (batchRows == null || batchRows.Count == 0)
            {
                string billId = MesTransferDirectMapper.GetBillId(billEntity);
                if (!string.IsNullOrWhiteSpace(billId) && Regex.IsMatch(billId, @"^\d+$"))
                {
                    batchRows = MesTransferDirectSyncStore.LoadBatchRows(ctx, billId);
                }
            }

            MesBatchNoBulkSaveRequest request = MesTransferDirectMapper.MapBatchNoRequest(batchRows);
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
