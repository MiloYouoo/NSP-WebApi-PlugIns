namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder
{
    internal static class MesWorkOrderCustomFieldCodes
    {
        /// <summary>电商 BOM，对应金蝶 F_DSSCDD。</summary>
        public const string CommerceBom = "commercebom__c";

        /// <summary>循环 BOM，固定 false。</summary>
        public const string CircularBom = "circularbom__c";

        /// <summary>需求单据，对应金蝶 FSaleOrderNo。</summary>
        public const string ReqDoc = "reqDoc__c";

        /// <summary>需求行号，对应金蝶 FSaleOrderEntrySeq。</summary>
        public const string ReqLine = "reqLine__c";
    }
}
