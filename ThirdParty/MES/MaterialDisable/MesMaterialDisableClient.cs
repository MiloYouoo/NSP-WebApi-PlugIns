using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialDisable.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialDisable
{
    /// <summary>MES 物料启用/禁用接口客户端。</summary>
    internal sealed class MesMaterialDisableClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse UpdateEnableFlag(MesMaterialDisableRequest request, string failurePrefix)
        {
            string body = JsonConvert.SerializeObject(request);
            return _httpClient.PostWithAccessToken(
                MesMaterialDisableApiConfig.UpdateEnableFlagUrl,
                body,
                failurePrefix);
        }
    }
}
