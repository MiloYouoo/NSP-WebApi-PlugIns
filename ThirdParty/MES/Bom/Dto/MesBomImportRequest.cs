using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    /// <summary>MES 物料清单导入请求体（v2）。</summary>
    internal sealed class MesBomImportRequest
    {
        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("productRate")]
        public string ProductRate { get; set; }

        [JsonProperty("customFields")]
        public IList<MesBomCustomFieldItem> CustomFields { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("bomInputMaterials")]
        public IList<MesBomInputMaterialItem> BomInputMaterials { get; set; }
    }
}
