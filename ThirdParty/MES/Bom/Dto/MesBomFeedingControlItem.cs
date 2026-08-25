using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomFeedingControlItem
    {
        [JsonProperty("lineSeq")]
        public string LineSeq { get; set; }

        [JsonProperty("inputAmountNumerator")]
        public string InputAmountNumerator { get; set; }

        [JsonProperty("inputBoundType")]
        public string InputBoundType { get; set; }

        [JsonProperty("inputSopControlCode", NullValueHandling = NullValueHandling.Ignore)]
        public string InputSopControlCode { get; set; }

        [JsonProperty("lowerLimit")]
        public string LowerLimit { get; set; }

        [JsonProperty("upperLimit")]
        public string UpperLimit { get; set; }
    }
}
