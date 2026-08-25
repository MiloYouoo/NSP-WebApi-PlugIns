using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomDetailRequest
    {
        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }
    }
}
