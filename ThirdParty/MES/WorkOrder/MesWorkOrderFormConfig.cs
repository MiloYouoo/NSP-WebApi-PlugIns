namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder
{
    internal static class MesWorkOrderFormConfig
    {
        /// <summary>计划订单表单 Id。</summary>
        public const string FormId = "PLN_PLANORDER";

        public const string HeadTable = "T_PLN_PLANORDER";

        /// <summary>单据头扩展表（BOS 所属拆分表：扩展表）。</summary>
        public const string HeadExtTable = "T_PLN_PLANORDER_E";

        /// <summary>计划 BOM 单据体。</summary>
        public const string BomEntryTable = "T_PLN_PLANORDER_BOM";
    }
}
