using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Supplier.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Supplier
{
    /// <summary>
    /// 供应商同步 MES 的共用执行逻辑（按钮操作与审核操作共用）。
    /// </summary>
    internal static class MesSupplierSyncExecutor
    {
        private static readonly MesSupplierClient SupplierClient = new MesSupplierClient();

        public static void SyncSupplier(Context ctx, string supplierId, bool skipIfSynced)
        {
            ValidateSupplierId(supplierId);

            if (skipIfSynced && MesSupplierSyncStore.IsSynced(ctx, supplierId))
            {
                return;
            }

            if (!MesSupplierSyncStore.IsAudited(ctx, supplierId))
            {
                throw new InvalidOperationException("供应商未审核，FSUPPLIERID=" + supplierId);
            }

            MesSupplierDbRow row = MesSupplierSyncStore.LoadMesData(ctx, supplierId);
            MesSupplierImportRequest request = MesSupplierMapper.Map(row);
            SupplierClient.Import(request);
            MesSupplierSyncStore.MarkSynced(ctx, supplierId);
        }

        private static void ValidateSupplierId(string supplierId)
        {
            if (string.IsNullOrWhiteSpace(supplierId) || !Regex.IsMatch(supplierId, @"^\d+$"))
            {
                throw new InvalidOperationException("供应商内码无效：" + supplierId);
            }
        }
    }
}
