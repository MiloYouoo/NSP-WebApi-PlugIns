using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Department.Dto
{
    /// <summary>MES 部门修改请求体。</summary>
    internal sealed class MesDepartmentUpdateRequest
    {
        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("newDepartmentCode")]
        public string NewDepartmentCode { get; set; }

        [JsonProperty("oldDepartmentCode")]
        public string OldDepartmentCode { get; set; }

        [JsonProperty("ownerCode")]
        public string OwnerCode { get; set; }

        [JsonProperty("parentDeptCode")]
        public string ParentDeptCode { get; set; }
    }
}
