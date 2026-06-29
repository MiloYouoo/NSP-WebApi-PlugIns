using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder
{
    /// <summary>1. 优先读实体；2. BusinessDataServiceHelper 加载完整单据；3. SQL 兜底。</summary>
    internal static class MesWorkOrderBillLoader
    {
        public static MesWorkOrderDbRow LoadForSync(
            Context ctx,
            BusinessInfo businessInfo,
            DynamicObject billEntity)
        {
            if (TryReadFromEntity(billEntity, out MesWorkOrderDbRow rowFromEntity))
            {
                return rowFromEntity;
            }

            string billId = MesWorkOrderMapper.GetBillId(billEntity);
            if (string.IsNullOrWhiteSpace(billId))
            {
                throw new InvalidOperationException("无法获取计划订单内码。");
            }

            if (TryLoadByBusinessInfo(ctx, businessInfo, billId, out MesWorkOrderDbRow rowFromBill))
            {
                return rowFromBill;
            }

            return MesWorkOrderSyncStore.Load(ctx, billId);
        }

        private static bool TryLoadByBusinessInfo(
            Context ctx,
            BusinessInfo businessInfo,
            string billId,
            out MesWorkOrderDbRow row)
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

                if (bills == null || bills.Length == 0 || bills[0] == null)
                {
                    return false;
                }

                row = MesWorkOrderEntityReader.ReadPlanOrderRow(bills[0]);
                return !string.IsNullOrWhiteSpace(row.BillNo);
            }
            catch
            {
                return false;
            }
        }

        private static bool TryReadFromEntity(DynamicObject billEntity, out MesWorkOrderDbRow row)
        {
            row = null;
            if (billEntity == null)
            {
                return false;
            }

            try
            {
                row = MesWorkOrderEntityReader.ReadPlanOrderRow(billEntity);
                return !string.IsNullOrWhiteSpace(row.BillNo) &&
                       !string.IsNullOrWhiteSpace(row.MaterialCode);
            }
            catch
            {
                return false;
            }
        }
    }
}
