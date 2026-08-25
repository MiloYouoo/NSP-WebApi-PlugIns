using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute
{
    internal static class MesTransferDirectInboundExecuteExecutor
    {
        private static readonly MesTransferDirectInboundExecuteClient Client =
            new MesTransferDirectInboundExecuteClient();

        public static void SyncInboundExecute(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity)
        {
            string billId = MesTransferDirectInboundExecuteMapper.GetBillId(billEntity);
            if (string.IsNullOrWhiteSpace(billId) || !Regex.IsMatch(billId, @"^\d+$"))
            {
                return;
            }

            MesTransferDirectInboundExecuteDbRow row;
            try
            {
                row = LoadForSync(ctx, businessInfo, billEntity);
            }
            catch
            {
                return;
            }

            if (row == null)
            {
                return;
            }

            if (!ShouldSync(ctx, row.SrcWarehouseCode, row.DestWarehouseCode))
            {
                return;
            }

            if (row.Entries == null || row.Entries.Count == 0)
            {
                return;
            }

            foreach (MesTransferDirectInboundExecuteEntryDbRow entry in row.Entries)
            {
                if (!ShouldExecuteEntry(entry))
                {
                    continue;
                }

                try
                {
                    MesTransferDirectInboundExecuteRequest request =
                        MesTransferDirectInboundExecuteMapper.Map(row, entry);
                    MesTransferDirectInboundExecuteCallResult result = Client.ExecuteInbound(request);
                    SaveReturn(ctx, billId, entry.EntryId, result.Success, result.Message);
                }
                catch (Exception ex)
                {
                    SaveReturn(ctx, billId, entry.EntryId, false, ex.Message);
                }
            }
        }

        /// <summary>
        /// 执行计划：仅重发明细 F_NSP_MesReturn 为失败的行；空值历史数据不处理。
        /// </summary>
        public static void RetryFailedEntries(Context ctx)
        {
            IList<MesTransferDirectInboundExecuteFailedEntryKey> failedKeys =
                MesTransferDirectInboundExecuteStore.ListFailedEntryKeys(ctx);
            if (failedKeys == null || failedKeys.Count == 0)
            {
                return;
            }

            var billCache = new Dictionary<string, MesTransferDirectInboundExecuteDbRow>(StringComparer.Ordinal);
            foreach (MesTransferDirectInboundExecuteFailedEntryKey failedKey in failedKeys)
            {
                if (failedKey == null ||
                    string.IsNullOrWhiteSpace(failedKey.BillId) ||
                    string.IsNullOrWhiteSpace(failedKey.EntryId))
                {
                    continue;
                }

                MesTransferDirectInboundExecuteDbRow row;
                if (!billCache.TryGetValue(failedKey.BillId, out row))
                {
                    try
                    {
                        row = MesTransferDirectInboundExecuteStore.Load(ctx, failedKey.BillId);
                    }
                    catch
                    {
                        row = null;
                    }

                    billCache[failedKey.BillId] = row;
                }

                if (row == null || !ShouldSync(ctx, row.SrcWarehouseCode, row.DestWarehouseCode))
                {
                    continue;
                }

                MesTransferDirectInboundExecuteEntryDbRow entry = FindEntry(row, failedKey.EntryId);
                if (entry == null || !ShouldExecuteEntry(entry))
                {
                    continue;
                }

                try
                {
                    MesTransferDirectInboundExecuteRequest request =
                        MesTransferDirectInboundExecuteMapper.Map(row, entry);
                    MesTransferDirectInboundExecuteCallResult result = Client.ExecuteInbound(request);
                    SaveReturn(ctx, failedKey.BillId, entry.EntryId, result.Success, result.Message);
                }
                catch (Exception ex)
                {
                    SaveReturn(ctx, failedKey.BillId, entry.EntryId, false, ex.Message);
                }
            }
        }

        private static MesTransferDirectInboundExecuteEntryDbRow FindEntry(
            MesTransferDirectInboundExecuteDbRow row,
            string entryId)
        {
            if (row?.Entries == null || string.IsNullOrWhiteSpace(entryId))
            {
                return null;
            }

            foreach (MesTransferDirectInboundExecuteEntryDbRow entry in row.Entries)
            {
                if (entry != null &&
                    string.Equals(entry.EntryId, entryId, StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }

            return null;
        }

        private static bool ShouldExecuteEntry(MesTransferDirectInboundExecuteEntryDbRow entry)
        {
            return entry != null && entry.Qty > 0m;
        }

        private static MesTransferDirectInboundExecuteDbRow LoadForSync(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity)
        {
            if (MesTransferDirectInboundExecuteEntityReader.TryRead(
                billEntity,
                out MesTransferDirectInboundExecuteDbRow rowFromEntity))
            {
                return rowFromEntity;
            }

            string billId = MesTransferDirectInboundExecuteMapper.GetBillId(billEntity);
            if (businessInfo != null && !string.IsNullOrWhiteSpace(billId))
            {
                try
                {
                    DynamicObject[] bills = BusinessDataServiceHelper.Load(
                        ctx,
                        new object[] { billId },
                        businessInfo.GetDynamicObjectType());
                    if (bills != null &&
                        bills.Length > 0 &&
                        MesTransferDirectInboundExecuteEntityReader.TryRead(
                            bills[0],
                            out MesTransferDirectInboundExecuteDbRow rowFromBill))
                    {
                        return rowFromBill;
                    }
                }
                catch
                {
                    // 加载失败时走 SQL 兜底
                }
            }

            return MesTransferDirectInboundExecuteStore.Load(ctx, billId);
        }

        private static bool ShouldSync(Context ctx, string srcWarehouseCode, string destWarehouseCode)
        {
            if (string.IsNullOrWhiteSpace(srcWarehouseCode) || string.IsNullOrWhiteSpace(destWarehouseCode))
            {
                return false;
            }

            string srcSystem = MesWarehouseSyncStore.GetManagementSystemByCode(ctx, srcWarehouseCode.Trim());
            string destSystem = MesWarehouseSyncStore.GetManagementSystemByCode(ctx, destWarehouseCode.Trim());
            return string.Equals(
                       srcSystem,
                       MesTransferDirectInboundExecuteApiConfig.ManagementSystemMesErp,
                       StringComparison.OrdinalIgnoreCase)
                   && string.Equals(
                       destSystem,
                       MesTransferDirectInboundExecuteApiConfig.ManagementSystemWdt,
                       StringComparison.OrdinalIgnoreCase);
        }

        private static void SaveReturn(
            Context ctx,
            string billId,
            string entryId,
            bool success,
            string mesMessage)
        {
            string text = MesTransferDirectInboundExecuteMapper.BuildMesReturnText(
                success,
                mesMessage,
                DateTime.Now);
            MesTransferDirectInboundExecuteStore.SaveMesReturn(ctx, billId, entryId, text);
        }
    }
}
