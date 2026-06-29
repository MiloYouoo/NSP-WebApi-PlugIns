using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.User.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.User
{
    /// <summary>MES 用户接口客户端。</summary>
    internal sealed class MesUserClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesUserImportRequest user)
        {
            string body = JsonConvert.SerializeObject(user);
            return _httpClient.PostWithAccessToken(
                MesUserApiConfig.ImportUrl,
                body,
                "MES 用户同步失败");
        }
    }
}
