using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomInputMaterialItem
    {
        [JsonProperty("seq")]
        public string Seq { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("specificProcessInput", NullValueHandling = NullValueHandling.Ignore)]
        public int? SpecificProcessInput { get; set; }

        [JsonProperty("inputProcessNum", NullValueHandling = NullValueHandling.Ignore)]
        public string InputProcessNum { get; set; }

        [JsonProperty("inputAmountNumerator")]
        public string InputAmountNumerator { get; set; }

        [JsonProperty("inputAmountDenominator")]
        public string InputAmountDenominator { get; set; }

        [JsonProperty("lossRate")]
        public string LossRate { get; set; }

        /// <summary>领料方式：1=领料，2=不领料。</summary>
        [JsonProperty("pickMode")]
        public int PickMode { get; set; }

        [JsonProperty("weighingSchemeCode", NullValueHandling = NullValueHandling.Ignore)]
        public string WeighingSchemeCode { get; set; }

        [JsonProperty("bomInputMaterialLines", NullValueHandling = NullValueHandling.Ignore)]
        public IList<MesBomInputMaterialLineItem> BomInputMaterialLines { get; set; }
    }
}
