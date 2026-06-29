using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto
{
    internal sealed class MesWorkOrderOutputMaterialItem
    {
        [JsonProperty("lineSeq")]
        public string LineSeq { get; set; }

        [JsonProperty("mainFlag")]
        public int MainFlag { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }

        [JsonProperty("plannedAmount")]
        public string PlannedAmount { get; set; }

        [JsonProperty("unitName")]
        public string UnitName { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("autoWarehousingFlag")]
        public string AutoWarehousingFlag { get; set; }

        [JsonProperty("warehousing")]
        public string Warehousing { get; set; }
    }
}
