using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Customer.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.Customer
{
    /// <summary>
    /// MES 客户接口客户端。
    /// </summary>
    internal sealed class MesCustomerClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesCustomerImportRequest customer)
        {
            string body = JsonConvert.SerializeObject(customer);
            return _httpClient.PostWithAccessToken(
                MesCustomerApiConfig.ImportUrl,
                body,
                "MES 客户同步失败",
                includePayloadInError: true);
        }
    }
}
