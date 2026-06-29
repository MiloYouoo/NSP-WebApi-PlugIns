using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material.Dto
{
    internal sealed class MesMaterialCustomFieldItem
    {
        [JsonProperty("fieldCode")]
        public string FieldCode { get; set; }

        [JsonProperty("fieldValue")]
        public string FieldValue { get; set; }
    }
}
