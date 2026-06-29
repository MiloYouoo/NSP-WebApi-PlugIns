namespace NSP.Robin.WebApi.ThirdParty.MES.Common
{
    /// <summary>
    /// MES 开放平台公共配置（Token 等，各业务接口 URL 放在对应业务文件夹）。
    /// </summary>
    internal static class MesApiConfig
    {
        public const string AppKey = "cli_1780513218172658";
        public const string AppSecret = "78209786576f4078ae62b08ac690abfe";

        public const string AccessTokenUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/api/v1/access_token/_get_access_token";

        /// <summary>提前多少秒刷新 Token，避免临界过期。</summary>
        public const int TokenRefreshBufferSeconds = 120;

        /// <summary>
        /// 金蝶文件服务器基础地址（与 FRELATIVEPATH 拼接为完整附件 URL，对应 ShareDataModel.WJUrl）。
        /// ShareDataModel 不可用时可在此配置兜底地址。
        /// </summary>
        public const string FileServerBaseUrl = "http://172.31.2.18:8099";
    }
}
