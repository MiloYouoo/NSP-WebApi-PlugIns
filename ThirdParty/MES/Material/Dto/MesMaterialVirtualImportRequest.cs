using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material.Dto
{
    /// <summary>MES 虚拟件物料导入请求体（精简字段）。</summary>
    internal sealed class MesMaterialVirtualImportRequest
    {
        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("materialName")]
        public string MaterialName { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("specification")]
        public string Specification { get; set; }

        [JsonProperty("unitName")]
        public string UnitName { get; set; }

        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }

        [JsonProperty("bizType")]
        public string BizType { get; set; }

        [JsonProperty("customFields")]
        public IList<MesMaterialCustomFieldItem> CustomFields { get; set; }

        [JsonProperty("enableFlag")]
        public string EnableFlag { get; set; }

        [JsonProperty("materialCategory")]
        public string MaterialCategory { get; set; }

        [JsonProperty("materialCategoryCode")]
        public string MaterialCategoryCode { get; set; }
    }
}
