namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse
{
    /// <summary>
    /// MES 仓库及仓库自定义属性接口配置。
    /// </summary>
    internal static class MesWarehouseApiConfig
    {
        public const string ImportUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/storage/open/v1/storage_warehouse/_doimport";

        public const string UpdateUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/storage/open/v1/storage_warehouse/_update";

        public const string CustomObjectCreateUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/custom-object/open/v1/custom_object/create_new";

        public const string CustomObjectUpdateUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/custom-object/open/v1/custom_object/update_new";

        public const string CustomObjectListUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/custom-object/open/v1/custom_object/list";

        public const string CustomObjectCode = "warehouseAttr__c";

        public const string CustomObjectMainFieldCode = "main_field";

        public const int CustomObjectTextConditionTypeEquals = 1;

        /// <summary>仓库基础资料「管理系统」字段（T_BD_STOCK）。</summary>
        public const string ManagementSystemField = "F_NSP_System";

        /// <summary>管理系统枚举值：MES + ERP 双系统。</summary>
        public const string ManagementSystemMesErp = "MES_ERP";

        /// <summary>管理系统枚举值：仅 ERP。</summary>
        public const string ManagementSystemErp = "ERP";

        /// <summary>管理系统枚举值：仅 MES。</summary>
        public const string ManagementSystemMes = "MES";

        /// <summary>管理系统枚举值：WMS。</summary>
        public const string ManagementSystemWms = "WMS";

        public const string DefaultEnableStorageLocation = "是";

        public const string DisabledEnableStorageLocation = "否";
    }
}
