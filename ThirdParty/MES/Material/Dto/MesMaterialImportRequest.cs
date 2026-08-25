using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material.Dto
{
    /// <summary>MES 物料导入请求体（v2）。</summary>
    internal sealed class MesMaterialImportRequest
    {
        [JsonProperty("materialCategoryCode")]
        public string MaterialCategoryCode { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        /// <summary>入库方式，固定传「规格入库」。</summary>
        [JsonProperty("inboundWay")]
        public string InboundWay { get; set; }

        [JsonProperty("materialName")]
        public string MaterialName { get; set; }

        [JsonProperty("specification")]
        public string Specification { get; set; }

        /// <summary>库存页签-库存单位编码。</summary>
        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }

        [JsonProperty("validityTime")]
        public string ValidityTime { get; set; }

        [JsonProperty("validityUnit")]
        public string ValidityUnit { get; set; }

        [JsonProperty("batchManagementEnable")]
        public string BatchManagementEnable { get; set; }

        [JsonProperty("batchNoRuleCode", NullValueHandling = NullValueHandling.Ignore)]
        public string BatchNoRuleCode { get; set; }

        [JsonProperty("bizType")]
        public string BizType { get; set; }

        [JsonProperty("inventoryAttrDisplay")]
        public string InventoryAttrDisplay { get; set; }

        [JsonProperty("inventoryAttrNotNull")]
        public string InventoryAttrNotNull { get; set; }

        [JsonProperty("bizRange")]
        public string BizRange { get; set; }

        [JsonProperty("defaultWarehouseCode")]
        public string DefaultWarehouseCode { get; set; }

        [JsonProperty("fifoAttr")]
        public string FifoAttr { get; set; }

        [JsonProperty("fifoEnabled")]
        public string FifoEnabled { get; set; }

        /// <summary>生产页签-生产单位编码。</summary>
        [JsonProperty("productionUnitCode")]
        public string ProductionUnitCode { get; set; }

        /// <summary>生产页签-生产单位名称（FPRODUCEUNITID）。</summary>
        [JsonProperty("feedUnitName")]
        public string FeedUnitName { get; set; }

        [JsonProperty("enableFlag")]
        public string EnableFlag { get; set; }

        [JsonProperty("items", NullValueHandling = NullValueHandling.Ignore)]
        public IList<MesMaterialUnitConversionItem> Items { get; set; }

        [JsonProperty("customFields")]
        public IList<MesMaterialCustomFieldItem> CustomFields { get; set; }
    }

    internal sealed class MesMaterialUnitConversionItem
    {
        [JsonProperty("enableFlag")]
        public string EnableFlag { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("fromUnitCount")]
        public string FromUnitCount { get; set; }

        [JsonProperty("toUnitCount")]
        public string ToUnitCount { get; set; }

        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }

        [JsonProperty("unitType")]
        public string UnitType { get; set; }
    }
}
