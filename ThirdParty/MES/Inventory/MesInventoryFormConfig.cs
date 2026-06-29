namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory
{
    internal static class MesInventoryFormConfig
    {
        /// <summary>其他出库单表单 Id。</summary>
        public const string OtherOutboundFormId = "STK_MisDelivery";

        /// <summary>其他入库单表单 Id。</summary>
        public const string OtherInboundFormId = "STK_MISCELLANEOUS";

        /// <summary>其他出库：明细实体标识 FEntity，属性 BillEntry。</summary>
        public const string OtherOutboundEntryProperty = "BillEntry";

        /// <summary>其他入库：明细实体标识 FEntity，属性 STK_MISCELLANEOUSENTRY。</summary>
        public const string OtherInboundEntryProperty = "STK_MISCELLANEOUSENTRY";

        public static string GetFormId(KingdeeInventoryDocType docType)
        {
            switch (docType)
            {
                case KingdeeInventoryDocType.OtherOutbound:
                    return OtherOutboundFormId;
                case KingdeeInventoryDocType.OtherInbound:
                    return OtherInboundFormId;
                default:
                    throw new System.InvalidOperationException("不支持的单据类型：" + docType);
            }
        }

        public static string GetEntryProperty(KingdeeInventoryDocType docType)
        {
            switch (docType)
            {
                case KingdeeInventoryDocType.OtherOutbound:
                    return OtherOutboundEntryProperty;
                case KingdeeInventoryDocType.OtherInbound:
                    return OtherInboundEntryProperty;
                default:
                    throw new System.InvalidOperationException("不支持的单据类型：" + docType);
            }
        }
    }
}
