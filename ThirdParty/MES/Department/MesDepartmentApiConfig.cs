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
    }
}
