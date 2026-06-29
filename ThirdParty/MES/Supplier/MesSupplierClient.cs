using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Supplier.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.Supplier
{
    /// <summary>
    /// MES 供应商接口客户端。
    /// </summary>
    internal sealed class MesSupplierClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesSupplierImportRequest supplier)
        {
            string body = JsonConvert.SerializeObject(supplier);
            return _httpClient.PostWithAccessToken(
                MesSupplierApiConfig.ImportUrl,
                body,
                "MES 供应商同步失败");
        }
    }
}
