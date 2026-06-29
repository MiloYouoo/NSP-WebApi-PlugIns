using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory
{
    /// <summary>
    /// 1. 优先读明细实体；2. 列表页用 BusinessDataServiceHelper；3. 最后 SQL 兜底。
    /// </summary>
    internal static class MesInventoryBillLoader
    {
        public static MesInventoryDbRow LoadForSync(
            Context ctx,
            BusinessInfo businessInfo,
            KingdeeInventoryDocType docType,
            DynamicObject billEntity)
        {
            if (TryReadFromEntity(billEntity, docType, out MesInventoryDbRow rowFromEntity))
            {
                return rowFromEntity;
            }

            string billId = MesInventoryMapper.GetBillId(billEntity);
            if (string.IsNullOrWhiteSpace(billId))
            {
                throw new InvalidOperationException("无法获取单据内码。");
            }

            if (TryLoadByBusinessInfo(ctx, businessInfo, docType, billId, out MesInventoryDbRow rowFromBill))
            {
                return rowFromBill;
            }

            return MesInventorySyncStore.Load(ctx, docType, billId);
        }

        public static DynamicObject LoadBillEntity(
            Context ctx,
            BusinessInfo businessInfo,
            KingdeeInventoryDocType docType,
            DynamicObject billEntity)
        {
            if (HasEntryCollection(billEntity, docType))
            {
                return billEntity;
            }

            string billId = MesInventoryMapper.GetBillId(billEntity);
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

                if (bills != null && bills.Length > 0 && bills[0] != null && HasEntryCollection(bills[0], docType))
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
            KingdeeInventoryDocType docType,
            string billId,
            out MesInventoryDbRow row)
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

                if (bills == null || bills.Length == 0 || bills[0] == null || !HasEntryCollection(bills[0], docType))
                {
                    return false;
                }

                row = MesInventoryEntityReader.ReadInventoryRow(bills[0], docType);
                return row?.Entries != null && row.Entries.Count > 0 && HasCompleteEntryData(row);
            }
            catch
            {
                return false;
            }
        }

        private static bool TryReadFromEntity(
            DynamicObject billEntity,
            KingdeeInventoryDocType docType,
            out MesInventoryDbRow row)
        {
            row = null;
            if (!HasEntryCollection(billEntity, docType))
            {
                return false;
            }

            try
            {
                row = MesInventoryEntityReader.ReadInventoryRow(billEntity, docType);
                return row?.Entries != null && row.Entries.Count > 0 && HasCompleteEntryData(row);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 列表页按钮触发时明细实体可能未加载数量/单位，需回退 BusinessDataServiceHelper 或 SQL。
        /// </summary>
        private static bool HasCompleteEntryData(MesInventoryDbRow row)
        {
            if (row?.Entries == null || row.Entries.Count == 0)
            {
                return false;
            }

            foreach (MesInventoryEntryDbRow entry in row.Entries)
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

        private static bool HasEntryCollection(DynamicObject billEntity, KingdeeInventoryDocType docType)
        {
            if (billEntity == null)
            {
                return false;
            }

            try
            {
                string entryProperty = MesInventoryFormConfig.GetEntryProperty(docType);
                var entries = billEntity[entryProperty] as DynamicObjectCollection;
                return entries != null && entries.Count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
