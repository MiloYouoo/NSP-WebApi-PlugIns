using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomInputMaterialLineItem
    {
        [JsonProperty("seq")]
        public string Seq { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("inputAmountNumerator")]
        public string InputAmountNumerator { get; set; }

        [JsonProperty("inputProcessNum", NullValueHandling = NullValueHandling.Ignore)]
        public string InputProcessNum { get; set; }

        [JsonProperty("weighingSchemeCode", NullValueHandling = NullValueHandling.Ignore)]
        public string WeighingSchemeCode { get; set; }

        [JsonProperty("bomFeedingControls")]
        public IList<MesBomFeedingControlItem> BomFeedingControls { get; set; }
    }
}
