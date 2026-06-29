namespace NSP.Robin.WebApi.ThirdParty.MES.Material
{
    /// <summary>MES 物料 customFields 固定 fieldCode。</summary>
    internal static class MesMaterialCustomFieldCodes
    {
        public const string OwnerType = "ownerType__c";
        public const string OwnerCode = "ownerCode__c";
        public const string MaterialCategoryBatchCode = "WLPCBM__c";
        public const string AttachmentLink = "link__c";

        public const string ConsignorCustomer = "BD_Customer";
        public const string ConsignorSupplier = "BD_Supplier";
        public const string ConsignorOwnerOrg = "BD_OwnerOrg";

        /// <summary>货主类型为组织时固定传给 MES 的组织编码。</summary>
        public const string OwnerOrgCode = "GS02";
    }
}
