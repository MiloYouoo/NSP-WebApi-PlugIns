using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    /// <summary>MES 物料清单导入请求体（v2，非虚拟件新增）。</summary>
    internal sealed class MesBomImportRequest
    {
        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("defaultVersion")]
        public int DefaultVersion { get; set; }

        [JsonProperty("processRoute", NullValueHandling = NullValueHandling.Ignore)]
        public string ProcessRoute { get; set; }

        [JsonProperty("productRate")]
        public string ProductRate { get; set; }

        [JsonProperty("workReportSopControlCode", NullValueHandling = NullValueHandling.Ignore)]
        public string WorkReportSopControlCode { get; set; }

        [JsonProperty("reportingMethods", NullValueHandling = NullValueHandling.Ignore)]
        public IList<int> ReportingMethods { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("customFields")]
        public IList<MesBomCustomFieldItem> CustomFields { get; set; }

        [JsonProperty("bomInputMaterials")]
        public IList<MesBomInputMaterialItem> BomInputMaterials { get; set; }
    }
}
