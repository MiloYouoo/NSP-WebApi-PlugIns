using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.Dto
{
    internal sealed class MesAlternativePlanOriginalMaterialItem
    {
        [JsonProperty("alternativePlanCode")]
        public string AlternativePlanCode { get; set; }

        [JsonProperty("amountDenominator")]
        public string AmountDenominator { get; set; }

        [JsonProperty("amountNumerator")]
        public string AmountNumerator { get; set; }

        [JsonProperty("originalAlternativeMaterialCode")]
        public string OriginalAlternativeMaterialCode { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }
    }
}
