using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto
{
    internal sealed class MesWarehouseCustomObjectListRequest
    {
        [JsonProperty("objectCode")]
        public string ObjectCode { get; set; }

        [JsonProperty("singleTextCondition")]
        public IList<MesWarehouseCustomObjectTextCondition> SingleTextCondition { get; set; }
    }

    internal sealed class MesWarehouseCustomObjectTextCondition
    {
        [JsonProperty("fieldCode")]
        public string FieldCode { get; set; }

        [JsonProperty("fieldValues")]
        public IList<string> FieldValues { get; set; }

        [JsonProperty("textConditionType")]
        public int TextConditionType { get; set; }
    }
}
