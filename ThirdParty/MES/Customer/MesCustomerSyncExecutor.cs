using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Customer.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Customer
{
    /// <summary>
    /// 客户同步 MES 的共用执行逻辑（按钮操作与审核操作共用）。
    /// </summary>
    internal static class MesCustomerSyncExecutor
    {
        private static readonly MesCustomerClient CustomerClient = new MesCustomerClient();

        public static void SyncCustomer(Context ctx, string customerId, bool skipIfSynced)
        {
            ValidateCustomerId(customerId);

            if (skipIfSynced && MesCustomerSyncStore.IsSynced(ctx, customerId))
            {
                return;
            }

            if (!MesCustomerSyncStore.IsAudited(ctx, customerId))
            {
                throw new InvalidOperationException("客户未审核，FCUSTID=" + customerId);
            }

            MesCustomerDbRow row = MesCustomerSyncStore.LoadMesData(ctx, customerId);
            MesCustomerImportRequest request = MesCustomerMapper.Map(row);
            CustomerClient.Import(request);
            MesCustomerSyncStore.MarkSynced(ctx, customerId);
        }

        private static void ValidateCustomerId(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId) || !Regex.IsMatch(customerId, @"^\d+$"))
            {
                throw new InvalidOperationException("客户内码无效：" + customerId);
            }
        }
    }
}
