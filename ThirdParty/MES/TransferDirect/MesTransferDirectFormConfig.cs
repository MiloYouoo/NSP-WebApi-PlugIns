namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirect
{
    internal static class MesTransferDirectFormConfig
    {
        /// <summary>直接调拨单表单 Id。</summary>
        public const string FormId = "STK_TransferDirect";

        /// <summary>明细实体标识。</summary>
        public const string EntryEntityKey = "FEntity";

        /// <summary>明细属性名（与 BOS 实体属性一致）。</summary>
        public const string EntryProperty = "BillEntry";

        /// <summary>部分环境明细集合属性名。</summary>
        public const string AlternateEntryProperty = "STK_STKTRANSFERINENTRY";

        public const string HeadTable = "T_STK_STKTRANSFERIN";

        public const string EntryTable = "T_STK_STKTRANSFERINENTRY";

        /// <summary>明细表：生产日期数据库字段。</summary>
        public const string DbProduceDateField = "FPRODUCEDATE";

        /// <summary>明细表：有效期至数据库字段。</summary>
        public const string DbExpiryDateField = "FEXPIRYDATE";
    }
}
