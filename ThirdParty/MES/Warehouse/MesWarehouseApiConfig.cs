namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse
{
    /// <summary>
    /// MES 仓库及仓库自定义属性接口配置。
    /// </summary>
    internal static class MesWarehouseApiConfig
    {
        public const string ImportUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/storage/open/v1/storage_warehouse/_doimport";

        /// <summary>仓库修改接口，待 MES 提供后填写。</summary>
        public const string UpdateUrl = "";

        public const string CustomObjectCreateUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/custom-object/open/v1/custom_object/create_new";

        /// <summary>仓库自定义属性修改接口，待 MES 提供后填写。</summary>
        public const string CustomObjectUpdateUrl = "";

        public const string CustomObjectCode = "warehouseAttr__c";

        /// <summary>仓库基础资料「管理系统」字段（T_BD_STOCK）。</summary>
        public const string ManagementSystemField = "F_NSP_System";

        /// <summary>管理系统枚举值：MES + ERP 双系统。</summary>
        public const string ManagementSystemMesErp = "MES_ERP";

        /// <summary>管理系统枚举值：仅 ERP。</summary>
        public const string ManagementSystemErp = "ERP";

        /// <summary>管理系统枚举值：仅 MES。</summary>
        public const string ManagementSystemMes = "MES";

        /// <summary>MES 仓库自定义属性 sys__c：MES_ERP 时传 ERP + MES。</summary>
        public static readonly string[] ManagementSystems = { "ERP", "MES" };

        public const string DefaultEnableStorageLocation = "是";
    }
}
