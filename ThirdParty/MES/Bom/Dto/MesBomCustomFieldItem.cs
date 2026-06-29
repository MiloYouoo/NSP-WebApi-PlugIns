using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomCustomFieldItem
    {
        [JsonProperty("fieldCode")]
        public string FieldCode { get; set; }

        [JsonProperty("fieldValue")]
        public bool FieldValue { get; set; }
    }
}
