using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.AlternativePlan.Dto
{
    internal sealed class MesAlternativePlanDbRow
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string BomMaterialCode { get; set; }

        public string BomVersion { get; set; }

        public string SubstitutionStrategy { get; set; }

        /// <summary>被替代主物料，取自物料清单当前子项（每次同步固定 1 条）。</summary>
        public MesAlternativePlanMainItemDbRow MainItem { get; set; }

        public IList<MesAlternativePlanSubItemDbRow> SubItems { get; set; }
    }

    internal sealed class MesAlternativePlanMainItemDbRow
    {
        public string MaterialNumber { get; set; }

        public string UnitName { get; set; }
    }

    internal sealed class MesAlternativePlanSubItemDbRow
    {
        public string MaterialNumber { get; set; }

        public string Priority { get; set; }

        public string UnitName { get; set; }
    }

    internal sealed class MesBomSubstitutionLinkRow
    {
        public string BomNumber { get; set; }

        public string ChildSeq { get; set; }

        public string SubstitutionId { get; set; }

        /// <summary>替代方案编码（T_ENG_SUBSTITUTE.FNUMBER，如 SUB000008）。</summary>
        public string SubstitutionNumber { get; set; }

        /// <summary>物料清单子项物料编码（被替代主物料）。</summary>
        public string ChildMaterialNumber { get; set; }

        /// <summary>物料清单子项单位名称。</summary>
        public string ChildUnitName { get; set; }
    }
}
