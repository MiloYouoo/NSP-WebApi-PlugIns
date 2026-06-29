using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Purpose.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.Purpose
{
    /// <summary>MES 领料用途自定义对象接口客户端。</summary>
    internal sealed class MesPurposeClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public void Create(MesPurposeImportRequest request)
        {
            string body = JsonConvert.SerializeObject(request);
            _httpClient.PostWithAccessToken(
                MesPurposeApiConfig.CreateUrl,
                body,
                "MES 领料用途同步失败");
        }
    }
}
