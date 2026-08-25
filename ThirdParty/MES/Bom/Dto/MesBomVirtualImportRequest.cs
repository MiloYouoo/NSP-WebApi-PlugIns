using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    /// <summary>MES 虚拟件物料清单导入请求体（新增与更新共用）。</summary>
    internal sealed class MesBomVirtualImportRequest
    {
        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("defaultVersion")]
        public int DefaultVersion { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("customFields")]
        public IList<MesBomCustomFieldItem> CustomFields { get; set; }

        [JsonProperty("bomInputMaterials")]
        public IList<MesBomVirtualInputMaterialItem> BomInputMaterials { get; set; }
    }
}
