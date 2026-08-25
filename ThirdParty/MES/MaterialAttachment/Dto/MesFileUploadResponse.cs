using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment.Dto
{
    internal sealed class MesFileUploadResponse
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public MesFileUploadData Data { get; set; }
    }

    internal sealed class MesFileUploadData
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("filename")]
        public string Filename { get; set; }

        [JsonProperty("extension")]
        public string Extension { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }
    }
}
