using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialDisable.Dto
{
    /// <summary>MES 物料启用/禁用请求体。</summary>
    internal sealed class MesMaterialDisableRequest
    {
        [JsonProperty("codes")]
        public IList<string> Codes { get; set; }

        [JsonProperty("enableFlag")]
        public int EnableFlag { get; set; }
    }
}
