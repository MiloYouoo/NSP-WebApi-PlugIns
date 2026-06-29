using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.Dto
{
    internal sealed class MesAlternativePlanAlternativeMaterialItem
    {
        [JsonProperty("alternativeMaterialCode")]
        public string AlternativeMaterialCode { get; set; }

        [JsonProperty("alternativePlanCode")]
        public string AlternativePlanCode { get; set; }

        [JsonProperty("amountDenominator")]
        public string AmountDenominator { get; set; }

        [JsonProperty("amountNumerator")]
        public string AmountNumerator { get; set; }

        [JsonProperty("priority")]
        public string Priority { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("useUpperLimitRatio")]
        public string UseUpperLimitRatio { get; set; }
    }
}
