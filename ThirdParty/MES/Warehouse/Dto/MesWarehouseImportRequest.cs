using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto
{
    /// <summary>MES 仓库导入/修改请求体。</summary>
    internal sealed class MesWarehouseImportRequest
    {
        [JsonProperty("bizType")]
        public string BizType { get; set; }

        [JsonProperty("enableStorageLocation")]
        public string EnableStorageLocation { get; set; }

        [JsonProperty("qcCtrlList")]
        public string QcCtrlList { get; set; }

        [JsonProperty("warehouseCode")]
        public string WarehouseCode { get; set; }

        [JsonProperty("warehouseName")]
        public string WarehouseName { get; set; }
    }
}
