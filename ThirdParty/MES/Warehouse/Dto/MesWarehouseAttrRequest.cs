using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto
{
    /// <summary>MES 仓库自定义对象（管理系统）请求体。</summary>
    internal sealed class MesWarehouseAttrRequest
    {
        [JsonProperty("fields")]
        public MesWarehouseAttrFields Fields { get; set; }

        [JsonProperty("objectCode")]
        public string ObjectCode { get; set; }

        [JsonProperty("sync")]
        public bool Sync { get; set; }
    }

    internal sealed class MesWarehouseAttrFields
    {
        [JsonProperty("main_field")]
        public string MainField { get; set; }

        [JsonProperty("warehouseName__c")]
        public string WarehouseName { get; set; }

        [JsonProperty("sys__c")]
        public string[] Sys { get; set; }
    }
}
