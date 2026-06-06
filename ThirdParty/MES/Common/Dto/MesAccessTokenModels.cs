using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Common.Dto
{
    internal sealed class MesAccessTokenRequest
    {
        [JsonProperty("appKey")]
        public string AppKey { get; set; }

        [JsonProperty("appSecret")]
        public string AppSecret { get; set; }
    }

    internal sealed class MesAccessTokenResponse
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public MesAccessTokenData Data { get; set; }
    }

    internal sealed class MesAccessTokenData
    {
        [JsonProperty("appAccessToken")]
        public string AppAccessToken { get; set; }

        [JsonProperty("expire")]
        public long Expire { get; set; }
    }
}
