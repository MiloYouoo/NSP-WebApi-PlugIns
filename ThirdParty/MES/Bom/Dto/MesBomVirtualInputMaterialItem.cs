using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomVirtualInputMaterialItem
    {
        [JsonProperty("seq")]
        public string Seq { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("inputAmountNumerator")]
        public string InputAmountNumerator { get; set; }

        [JsonProperty("inputAmountDenominator")]
        public string InputAmountDenominator { get; set; }
    }
}
