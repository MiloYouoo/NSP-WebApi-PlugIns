using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory
{
    /// <summary>MES 物料分类接口客户端。</summary>
    internal sealed class MesMaterialCategoryClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesMaterialCategoryImportRequest category)
        {
            string body = JsonConvert.SerializeObject(category);
            return _httpClient.PostWithAccessToken(
                MesMaterialCategoryApiConfig.ImportUrl,
                body,
                "MES 物料分类同步失败");
        }
    }
}
