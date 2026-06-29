using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirect.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirect
{
    /// <summary>
    /// 1. 优先读明细实体；2. 列表页用 BusinessDataServiceHelper；3. 最后 SQL 兜底。
    /// </summary>
    internal static class MesTransferDirectBillLoader
    {
        public static MesTransferDirectDbRow LoadForSync(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity)
        {
            if (TryReadFromEntity(billEntity, out MesTransferDirectDbRow rowFromEntity))
            {
                EnrichEntryDatesFromDb(ctx, rowFromEntity);
                return rowFromEntity;
            }

            string billId = MesTransferDirectMapper.GetBillId(billEntity);
            if (string.IsNullOrWhiteSpace(billId))
            {
                throw new InvalidOperationException("无法获取单据内码。");
            }

            if (TryLoadByBusinessInfo(ctx, businessInfo, billId, out MesTransferDirectDbRow rowFromBill))
            {
                EnrichEntryDatesFromDb(ctx, rowFromBill);
                return rowFromBill;
            }

            return MesTransferDirectSyncStore.Load(ctx, billId);
        }

        private static void EnrichEntryDatesFromDb(Context ctx, MesTransferDirectDbRow row)
        {
            if (row?.Entries == null || row.Entries.Count == 0)
            {
                return;
            }

            string billId = row.BillId;
            if (string.IsNullOrWhiteSpace(billId))
            {
                billId = MesTransferDirectSyncStore.ResolveBillIdByBillNo(ctx, row.BillNo);
            }

            if (string.IsNullOrWhiteSpace(billId))
            {
                return;
            }

            row.BillId = billId;
            MesTransferDirectSyncStore.EnrichEntryDatesFromDb(ctx, billId, row.Entries);
        }

        public static DynamicObject LoadBillEntity(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity)
        {
            if (HasEntryCollection(billEntity))
            {
                return billEntity;
            }

            string billId = MesTransferDirectMapper.GetBillId(billEntity);
            if (string.IsNullOrWhiteSpace(billId) || businessInfo == null)
            {
                return billEntity;
            }

            try
            {
                DynamicObject[] bills = BusinessDataServiceHelper.Load(
                    ctx,
                    new object[] { billId },
                    businessInfo.GetDynamicObjectType());

                if (bills != null && bills.Length > 0 && bills[0] != null && HasEntryCollection(bills[0]))
                {
                    return bills[0];
                }
            }
            catch
            {
                // 加载失败时回退原实体，由 SQL 兜底
            }

            return billEntity;
        }

        private static bool TryLoadByBusinessInfo(
            Context ctx,
            BusinessInfo businessInfo,
            string billId,
            out MesTransferDirectDbRow row)
        {
            row = null;
            if (businessInfo == null)
            {
                return false;
            }

            try
            {
                DynamicObject[] bills = BusinessDataServiceHelper.Load(
                    ctx,
                    new object[] { billId },
                    businessInfo.GetDynamicObjectType());

                if (bills == null || bills.Length == 0 || bills[0] == null || !HasEntryCollection(bills[0]))
                {
                    return false;
                }

                row = MesTransferDirectEntityReader.ReadTransferRow(bills[0]);
                return row?.Entries != null && row.Entries.Count > 0 && HasCompleteEntryData(row);
            }
            catch
            {
                return false;
            }
        }

        private static bool TryReadFromEntity(DynamicObject billEntity, out MesTransferDirectDbRow row)
        {
            row = null;
            if (!HasEntryCollection(billEntity))
            {
                return false;
            }

            try
            {
                row = MesTransferDirectEntityReader.ReadTransferRow(billEntity);
                return row?.Entries != null && row.Entries.Count > 0 && HasCompleteEntryData(row);
            }
            catch
            {
                return false;
            }
        }

        private static bool HasCompleteEntryData(MesTransferDirectDbRow row)
        {
            if (row?.Entries == null || row.Entries.Count == 0)
            {
                return false;
            }

            foreach (MesTransferDirectEntryDbRow entry in row.Entries)
            {
                if (entry.Qty != 0m)
                {
                    return true;
                }

                if (!string.IsNullOrWhiteSpace(entry.UnitName))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasEntryCollection(DynamicObject billEntity)
        {
            if (billEntity == null)
            {
                return false;
            }

            try
            {
                string[] entryProperties =
                {
                    MesTransferDirectFormConfig.EntryProperty,
                    MesTransferDirectFormConfig.AlternateEntryProperty,
                    MesTransferDirectFormConfig.EntryEntityKey
                };

                foreach (string entryProperty in entryProperties)
                {
                    var entries = billEntity[entryProperty] as DynamicObjectCollection;
                    if (entries != null && entries.Count > 0)
                    {
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
