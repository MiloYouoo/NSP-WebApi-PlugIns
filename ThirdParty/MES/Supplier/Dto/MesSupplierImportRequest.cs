using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Supplier.Dto
{
    /// <summary>MES 供应商导入请求体。</summary>
    internal sealed class MesSupplierImportRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }
    }
}
