namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory
{
    internal static class MesInventoryCustomFieldCodes
    {
        public const string SourceDocType = "sourceDocType__c";
        public const string SourceDocId = "sourceDocId__c";
        public const string EventType = "eventType__c";
        public const string SourceDocLineId = "sourceDocLineId__c";
        public const string ToProductTime = "toProductTime__c";
        public const string ToValidity = "toValidity__c";
        public const string QualityStatus = "qualityStatus__c";

        public const string SourceDocTypeOtherInbound = "其他入库单";
        public const string SourceDocTypeOtherOutbound = "其他出库单";
        public const string EventTypeInbound = "入库";
        public const string EventTypeOutbound = "出库";
    }
}
