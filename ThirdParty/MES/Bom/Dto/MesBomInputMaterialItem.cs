using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomInputMaterialItem
    {
        [JsonProperty("seq")]
        public string Seq { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("inputAmountNumerator")]
        public string InputAmountNumerator { get; set; }

        [JsonProperty("inputAmountDenominator")]
        public string InputAmountDenominator { get; set; }

        [JsonProperty("lossRate")]
        public string LossRate { get; set; }
    }
}
