using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Department.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.Department
{
    /// <summary>
    /// MES 部门接口客户端。
    /// </summary>
    internal sealed class MesDepartmentClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public void Create(MesDepartmentCreateRequest request)
        {
            string body = JsonConvert.SerializeObject(request);
            _httpClient.PostWithAccessToken(
                MesDepartmentApiConfig.CreateUrl,
                body,
                "MES 部门创建失败");
        }

        public void Update(MesDepartmentUpdateRequest request)
        {
            string body = JsonConvert.SerializeObject(request);
            _httpClient.PostWithAccessToken(
                MesDepartmentApiConfig.UpdateUrl,
                body,
                "MES 部门修改失败");
        }
    }
}
