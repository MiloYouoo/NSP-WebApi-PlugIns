using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto
{
    internal sealed class MesInboundOrderImportRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("bizType")]
        public string BizType { get; set; }

        [JsonProperty("warehouseCode")]
        public string WarehouseCode { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("issueFlag")]
        public bool IssueFlag { get; set; }

        [JsonProperty("customFields")]
        public IList<MesInventoryCustomFieldItem> CustomFields { get; set; }

        [JsonProperty("items")]
        public IList<MesInboundOrderItem> Items { get; set; }
    }

    internal sealed class MesInboundOrderItem
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("lineNo")]
        public string LineNo { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("planAmount")]
        public string PlanAmount { get; set; }

        [JsonProperty("batchNo")]
        public string BatchNo { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("customFields")]
        public IList<MesInventoryCustomFieldItem> CustomFields { get; set; }
    }
}
