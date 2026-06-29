using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan
{
    /// <summary>MES 替代方案接口客户端。</summary>
    internal sealed class MesAlternativePlanClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesAlternativePlanImportRequest request)
        {
            string body = JsonConvert.SerializeObject(
                request,
                new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
            return _httpClient.PostWithAccessToken(
                MesAlternativePlanApiConfig.ImportUrl,
                body,
                "MES 替代方案同步失败",
                includePayloadInError: true);
        }
    }
}
