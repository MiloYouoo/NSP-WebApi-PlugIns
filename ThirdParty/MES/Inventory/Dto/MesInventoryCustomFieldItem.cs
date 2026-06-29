using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto
{
    internal sealed class MesInventoryCustomFieldItem
    {
        [JsonProperty("fieldCode")]
        public string FieldCode { get; set; }

        [JsonProperty("fieldValue")]
        public string FieldValue { get; set; }

        [JsonProperty("importFlag", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ImportFlag { get; set; }
    }
}
