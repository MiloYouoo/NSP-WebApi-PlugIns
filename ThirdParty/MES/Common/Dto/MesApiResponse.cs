using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Common.Dto
{
    internal sealed class MesApiResponse
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
