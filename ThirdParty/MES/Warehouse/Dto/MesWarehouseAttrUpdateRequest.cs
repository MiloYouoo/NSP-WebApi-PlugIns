using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto
{
    /// <summary>MES 仓库自定义属性修改请求体。</summary>
    internal sealed class MesWarehouseAttrUpdateRequest
    {
        [JsonProperty("instanceId")]
        public string InstanceId { get; set; }

        [JsonProperty("fields")]
        public MesWarehouseAttrFields Fields { get; set; }

        [JsonProperty("objectCode")]
        public string ObjectCode { get; set; }

        [JsonProperty("sync")]
        public bool Sync { get; set; }
    }
}
