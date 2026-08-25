using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    /// <summary>从 MES 物料清单详情接口提取的、更新时需保留的字段快照。</summary>
    internal sealed class MesBomDetailSnapshot
    {
        public string ProcessRouteCode { get; set; }

        public string WorkReportSopControlCode { get; set; }

        public IDictionary<string, MesBomDetailInputMaterialSnapshot> InputMaterialsByMaterialCode { get; set; }
    }

    internal sealed class MesBomDetailInputMaterialSnapshot
    {
        public string WeighingSchemeCode { get; set; }

        public string InputSopControlCode { get; set; }
    }
}
