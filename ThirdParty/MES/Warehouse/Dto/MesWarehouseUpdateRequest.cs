using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto
{
    /// <summary>MES 仓库修改请求体（warehouseCode 为唯一键，仅用于定位）。</summary>
    internal sealed class MesWarehouseUpdateRequest
    {
        [JsonProperty("bizType")]
        public string BizType { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("warehouseCode")]
        public string WarehouseCode { get; set; }

        [JsonProperty("warehouseName")]
        public string WarehouseName { get; set; }
    }
}
