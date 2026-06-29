namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply
{
    internal static class MesOutStockApplyFormConfig
    {
        /// <summary>出库申请单表单 Id。</summary>
        public const string FormId = "STK_OutStockApply";

        /// <summary>明细实体标识。</summary>
        public const string EntryEntityKey = "FEntity";

        /// <summary>明细属性名（与 BOS 实体属性一致）。</summary>
        public const string EntryProperty = "BillEntry";

        public const string HeadTable = "T_STK_OUTSTOCKAPPLY";

        public const string EntryTable = "T_STK_OUTSTOCKAPPLYENTRY";
    }
}
