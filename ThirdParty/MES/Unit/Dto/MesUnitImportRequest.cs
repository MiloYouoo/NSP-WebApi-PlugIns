using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Unit.Dto
{
    /// <summary>MES 计量单位导入请求体。</summary>
    internal sealed class MesUnitImportRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("enablePrecision")]
        public string EnablePrecision { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("precisionFigure")]
        public string PrecisionFigure { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("roundingRole")]
        public string RoundingRole { get; set; }
    }
}
