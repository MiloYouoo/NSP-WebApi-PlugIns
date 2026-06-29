using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.User.Dto
{
    /// <summary>MES 用户导入请求体。</summary>
    internal sealed class MesUserImportRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("departmentList")]
        public string DepartmentList { get; set; }

        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("roleList")]
        public string RoleList { get; set; }

        [JsonProperty("superiorCode")]
        public string SuperiorCode { get; set; }

        [JsonProperty("terminal")]
        public string Terminal { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }
    }
}
