using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Project.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.Project
{
    /// <summary>MES 研发项目自定义对象接口客户端。</summary>
    internal sealed class MesProjectClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public void Create(MesProjectImportRequest request)
        {
            string body = JsonConvert.SerializeObject(request);
            _httpClient.PostWithAccessToken(
                MesProjectApiConfig.CreateUrl,
                body,
                "MES 研发项目同步失败");
        }
    }
}
