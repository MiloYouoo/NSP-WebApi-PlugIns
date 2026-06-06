using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Unit.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.Unit
{
    /// <summary>
    /// MES 计量单位接口客户端。
    /// </summary>
    internal sealed class MesUnitClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesUnitImportRequest unit)
        {
            string body = JsonConvert.SerializeObject(unit);
            return _httpClient.PostWithAccessToken(
                MesUnitApiConfig.ImportUrl,
                body,
                "MES 计量单位同步失败");
        }
    }
}
