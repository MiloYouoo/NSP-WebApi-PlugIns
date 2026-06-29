using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto
{
    internal sealed class MesBomDbRow
    {
        public string BomId { get; set; }

        public string Number { get; set; }

        public string MaterialNumber { get; set; }

        public string YieldRate { get; set; }

        public string IsDsscdd { get; set; }

        public string IsNspSfxh { get; set; }

        public IList<MesBomChildDbRow> Children { get; set; }
    }

    internal sealed class MesBomChildDbRow
    {
        public string Seq { get; set; }

        public string MaterialNumber { get; set; }

        public decimal Numerator { get; set; }

        public decimal Denominator { get; set; }

        public decimal ScrapRate { get; set; }
    }
}
