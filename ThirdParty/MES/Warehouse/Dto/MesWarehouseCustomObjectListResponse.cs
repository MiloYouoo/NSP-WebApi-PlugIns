using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto
{
    internal sealed class MesWarehouseCustomObjectListResponse
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("data")]
        public MesWarehouseCustomObjectListData Data { get; set; }
    }

    internal sealed class MesWarehouseCustomObjectListData
    {
        [JsonProperty("list")]
        public IList<MesWarehouseCustomObjectListItem> List { get; set; }
    }

    internal sealed class MesWarehouseCustomObjectListItem
    {
        [JsonProperty("instanceId")]
        public long InstanceId { get; set; }
    }
}
