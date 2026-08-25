using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomDbRow
    {
        public string BomId { get; set; }

        public string Number { get; set; }

        public string MaterialNumber { get; set; }

        public string UnitName { get; set; }

        public string ErpClsId { get; set; }

        public string ProcessRouteNumber { get; set; }

        public string IsDsscdd { get; set; }

        public string IsNspSfxh { get; set; }

        public IList<MesBomChildDbRow> Children { get; set; }
    }

    internal sealed class MesBomChildDbRow
    {
        public string Seq { get; set; }

        public string MaterialNumber { get; set; }

        public string UnitName { get; set; }

        public decimal Numerator { get; set; }

        public decimal Denominator { get; set; }

        public decimal ScrapRate { get; set; }

        /// <summary>子项物料生产页签发料方式 FISSUETYPE。</summary>
        public string IssueType { get; set; }
    }
}
