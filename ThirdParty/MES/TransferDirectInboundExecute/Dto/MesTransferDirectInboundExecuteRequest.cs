using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.Dto
{
    internal sealed class MesTransferDirectInboundExecuteRequest
    {
        [JsonProperty("bizType")]
        public int BizType { get; set; }

        [JsonProperty("codeCountList")]
        public IList<MesTransferDirectInboundCodeCountItem> CodeCountList { get; set; }

        [JsonProperty("inboundOrderCode")]
        public string InboundOrderCode { get; set; }

        [JsonProperty("inventoryAttr")]
        public MesTransferDirectInboundInventoryAttr InventoryAttr { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }
    }

    internal sealed class MesTransferDirectInboundCodeCountItem
    {
        [JsonProperty("amount")]
        public MesTransferDirectInboundAmount Amount { get; set; }

        [JsonProperty("codeCount")]
        public int CodeCount { get; set; }
    }

    internal sealed class MesTransferDirectInboundAmount
    {
        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }
    }

    internal sealed class MesTransferDirectInboundInventoryAttr
    {
        [JsonProperty("batchNo")]
        public string BatchNo { get; set; }

        [JsonProperty("inboundTime")]
        public long? InboundTime { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("productTime")]
        public long? ProductTime { get; set; }

        [JsonProperty("storageLocationCode")]
        public string StorageLocationCode { get; set; }

        [JsonProperty("supplierCode")]
        public string SupplierCode { get; set; }

        [JsonProperty("validityPeriod")]
        public long? ValidityPeriod { get; set; }
    }
}
