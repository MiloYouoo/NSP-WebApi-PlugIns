using Newtonsoft.Json;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto
{
    internal sealed class MesWorkOrderCustomFieldItem
    {
        [JsonProperty("fieldCode")]
        public string FieldCode { get; set; }

        [JsonProperty("fieldValue")]
        public object FieldValue { get; set; }
    }
}
