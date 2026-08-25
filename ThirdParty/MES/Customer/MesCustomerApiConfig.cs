namespace NSP.Robin.WebApi.ThirdParty.MES.Customer
{
    /// <summary>
    /// MES 客户接口配置。
    /// Debug 编译 → 测试区；Release 编译 → 正式区。
    /// </summary>
    internal static class MesCustomerApiConfig
    {
        public const string ImportUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/order/open/v1/customer/_doimport";

#if DEBUG
        public const string OwnerCode = "2400016";
#else
        public const string OwnerCode = "admin";
#endif
    }
}
