using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using NSP.Robin.WebApi.ThirdParty.MES.OutStockApply.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply
{
    /// <summary>
    /// 1. 优先读明细实体；2. 列表页用 BusinessDataServiceHelper；3. 最后 SQL 兜底。
    /// </summary>
    internal static class MesOutStockApplyBillLoader
    {
        public static MesOutStockApplyDbRow LoadForSync(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity)
        {
            if (TryReadFromEntity(billEntity, out MesOutStockApplyDbRow rowFromEntity))
            {
                return rowFromEntity;
            }

            string billId = MesOutStockApplyMapper.GetBillId(billEntity);
            if (string.IsNullOrWhiteSpace(billId))
            {
                throw new InvalidOperationException("无法获取单据内码。");
            }

            if (TryLoadByBusinessInfo(ctx, businessInfo, billId, out MesOutStockApplyDbRow rowFromBill))
            {
                return rowFromBill;
            }

            return MesOutStockApplySyncStore.Load(ctx, billId);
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

            string billId = MesOutStockApplyMapper.GetBillId(billEntity);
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
            out MesOutStockApplyDbRow row)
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

                row = MesOutStockApplyEntityReader.ReadApplyRow(bills[0]);
                return row?.Entries != null && row.Entries.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool TryReadFromEntity(DynamicObject billEntity, out MesOutStockApplyDbRow row)
        {
            row = null;
            if (!HasEntryCollection(billEntity))
            {
                return false;
            }

            try
            {
                row = MesOutStockApplyEntityReader.ReadApplyRow(billEntity);
                return row?.Entries != null && row.Entries.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool HasEntryCollection(DynamicObject billEntity)
        {
            if (billEntity == null)
            {
                return false;
            }

            try
            {
                string entryProperty = MesOutStockApplyFormConfig.EntryProperty;
                var entries = billEntity[entryProperty] as DynamicObjectCollection;
                if (entries != null && entries.Count > 0)
                {
                    return true;
                }

                entries = billEntity[MesOutStockApplyFormConfig.EntryEntityKey] as DynamicObjectCollection;
                return entries != null && entries.Count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
