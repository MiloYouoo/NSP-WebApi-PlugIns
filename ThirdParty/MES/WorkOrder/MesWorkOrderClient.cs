using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder
{
    /// <summary>MES 生产工单接口客户端。</summary>
    internal sealed class MesWorkOrderClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesWorkOrderImportRequest workOrder)
        {
            string body = JsonConvert.SerializeObject(
                workOrder,
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return _httpClient.PostWithAccessToken(
                MesWorkOrderApiConfig.ImportUrl,
                body,
                "MES 生产工单同步失败",
                includePayloadInError: true);
        }
    }
}
