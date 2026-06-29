using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto
{
    /// <summary>MES 生产工单导入请求体（v2）。</summary>
    internal sealed class MesWorkOrderImportRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("workOrderType")]
        public int WorkOrderType { get; set; }

        [JsonProperty("planFinishTime")]
        public long PlanFinishTime { get; set; }

        [JsonProperty("planStartTime")]
        public long PlanStartTime { get; set; }

        [JsonProperty("priority")]
        public string Priority { get; set; }

        [JsonProperty("productionDepartmentCode")]
        public string ProductionDepartmentCode { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("useBomFlag")]
        public int UseBomFlag { get; set; }

        [JsonProperty("customFields")]
        public IList<MesWorkOrderCustomFieldItem> CustomFields { get; set; }

        [JsonProperty("outputMaterialOpenCOs")]
        public IList<MesWorkOrderOutputMaterialItem> OutputMaterialOpenCOs { get; set; }
    }
}
