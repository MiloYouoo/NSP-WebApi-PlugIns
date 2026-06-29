using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Customer.Dto
{
    /// <summary>MES 客户导入请求体。</summary>
    internal sealed class MesCustomerImportRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ownerCode")]
        public string OwnerCode { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }
    }
}
