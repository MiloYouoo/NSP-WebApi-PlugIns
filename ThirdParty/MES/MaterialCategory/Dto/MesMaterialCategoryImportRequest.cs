using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory.Dto
{
    /// <summary>MES 物料分类导入请求体。</summary>
    internal sealed class MesMaterialCategoryImportRequest
    {
        [JsonProperty("categoryCode")]
        public string CategoryCode { get; set; }

        [JsonProperty("categoryName")]
        public string CategoryName { get; set; }

        [JsonProperty("secondCategoryCode")]
        public string SecondCategoryCode { get; set; }

        [JsonProperty("secondCategoryName")]
        public string SecondCategoryName { get; set; }

        [JsonProperty("thirdCategoryCode")]
        public string ThirdCategoryCode { get; set; }

        [JsonProperty("thirdCategoryName")]
        public string ThirdCategoryName { get; set; }
    }
}
