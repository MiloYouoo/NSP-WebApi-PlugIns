using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto
{
    internal sealed class MesBatchNoBulkSaveRequest
    {
        [JsonProperty("list")]
        public IList<MesBatchNoItem> List { get; set; }
    }

    internal sealed class MesBatchNoItem
    {
        [JsonProperty("batchNo")]
        public string BatchNo { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }
    }
}
