using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Project.Dto
{
    /// <summary>MES 研发项目自定义对象请求体。</summary>
    internal sealed class MesProjectImportRequest
    {
        [JsonProperty("fields")]
        public MesProjectFields Fields { get; set; }

        [JsonProperty("objectCode")]
        public string ObjectCode { get; set; }

        [JsonProperty("sync")]
        public bool Sync { get; set; }
    }

    internal sealed class MesProjectFields
    {
        [JsonProperty("main_field")]
        public string MainField { get; set; }

        [JsonProperty("item__c")]
        public string Item { get; set; }

        [JsonProperty("ableFlag__c")]
        public bool AbleFlag { get; set; }
    }
}
