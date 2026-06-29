using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Department.Dto
{
    /// <summary>MES 部门创建请求体。</summary>
    internal sealed class MesDepartmentCreateRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("parentDeptCode")]
        public string ParentDeptCode { get; set; }
    }
}
