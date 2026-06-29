namespace NSP.Robin.WebApi.ThirdParty.MES.User
{
    /// <summary>MES 用户接口地址与固定参数。</summary>
    internal static class MesUserApiConfig
    {
        public const string ImportUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/user/open/v1/user/_doimport";

        public const string DefaultPassword = "cloud#888";
        public const string DefaultTerminal = "网页端+移动端";
    }
}
