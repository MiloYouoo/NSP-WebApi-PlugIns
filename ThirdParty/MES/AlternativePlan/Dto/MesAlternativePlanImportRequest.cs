using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.Dto
{
    /// <summary>MES 替代方案导入请求体（v2）。</summary>
    internal sealed class MesAlternativePlanImportRequest
    {
        [JsonProperty("alternativeMaterials")]
        public IList<MesAlternativePlanAlternativeMaterialItem> AlternativeMaterials { get; set; }

        [JsonProperty("bomMaterialCode")]
        public string BomMaterialCode { get; set; }

        [JsonProperty("bomVersion")]
        public string BomVersion { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("originalAlternativeMaterials")]
        public IList<MesAlternativePlanOriginalMaterialItem> OriginalAlternativeMaterials { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("specificBom")]
        public int SpecificBom { get; set; }

        [JsonProperty("substitutionStrategy")]
        public string SubstitutionStrategy { get; set; }
    }
}
