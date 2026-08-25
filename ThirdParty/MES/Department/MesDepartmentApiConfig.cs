namespace NSP.Robin.WebApi.ThirdParty.MES.Department
{
    /// <summary>
    /// MES 部门接口配置。
    /// </summary>
    internal static class MesDepartmentApiConfig
    {
        public const string CreateUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/user/open/v1/department/_create";

        public const string UpdateUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/user/open/v1/department/_update";

        /// <summary>无上级部门时传给 MES 的固定编码。</summary>
        public const string TopDepartmentCode = "top_department";

        /// <summary>部门基础资料「管理系统」字段（T_BD_DEPARTMENT）。</summary>
        public const string ManagementSystemField = "F_NSP_System";

        /// <summary>管理系统枚举值：MES + ERP 双系统（枚举项名称 MES,ERP）。</summary>
        public const string ManagementSystemMesErp = "MES_ERP";
    }
}
