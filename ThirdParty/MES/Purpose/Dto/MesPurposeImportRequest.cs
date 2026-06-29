using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Purpose.Dto
{
    /// <summary>MES 领料用途自定义对象请求体。</summary>
    internal sealed class MesPurposeImportRequest
    {
        [JsonProperty("fields")]
        public MesPurposeFields Fields { get; set; }

        [JsonProperty("objectCode")]
        public string ObjectCode { get; set; }

        [JsonProperty("sync")]
        public bool Sync { get; set; }
    }

    internal sealed class MesPurposeFields
    {
        [JsonProperty("main_field")]
        public string MainField { get; set; }

        [JsonProperty("purpose__c")]
        public string Purpose { get; set; }

        [JsonProperty("ableFlag__c")]
        public bool AbleFlag { get; set; }
    }
}
