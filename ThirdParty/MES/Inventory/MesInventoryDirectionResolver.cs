namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory
{
    internal enum KingdeeInventoryDocType
    {
        OtherInbound,
        OtherOutbound
    }

    internal enum MesInventoryEventType
    {
        Inbound,
        Outbound
    }

    /// <summary>
    /// 根据金蝶单据类型与库存方向（FSTOCKDIRECT）决定 MES 入/出库。
    /// 普通 GENERAL：与单据类型一致；退货 RETURN：与单据类型相反。
    /// </summary>
    internal static class MesInventoryDirectionResolver
    {
        public const string StockDirectGeneral = "GENERAL";
        public const string StockDirectReturn = "RETURN";

        public static MesInventoryEventType Resolve(KingdeeInventoryDocType docType, string stockDirect)
        {
            bool isReturn = IsReturn(stockDirect);
            switch (docType)
            {
                case KingdeeInventoryDocType.OtherInbound:
                    return isReturn ? MesInventoryEventType.Outbound : MesInventoryEventType.Inbound;
                case KingdeeInventoryDocType.OtherOutbound:
                    return isReturn ? MesInventoryEventType.Inbound : MesInventoryEventType.Outbound;
                default:
                    throw new System.InvalidOperationException("不支持的单据类型：" + docType);
            }
        }

        public static bool IsReturn(string stockDirect)
        {
            if (string.IsNullOrWhiteSpace(stockDirect))
            {
                return false;
            }

            string text = stockDirect.Trim();
            return text.Equals(StockDirectReturn, System.StringComparison.OrdinalIgnoreCase) ||
                   text == "退货" ||
                   text == "1";
        }
    }
}
