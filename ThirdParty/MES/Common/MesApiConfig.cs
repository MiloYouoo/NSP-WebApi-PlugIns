namespace NSP.Robin.WebApi.ThirdParty.MES.Common
{
    /// <summary>
    /// MES 开放平台公共配置（Token 等，各业务接口 URL 放在对应业务文件夹）。
    /// Debug 编译 → 测试密钥，输出 outdll；Release 编译 → 正式密钥，输出 bin\Release。
    /// </summary>
    internal static class MesApiConfig
    {
#if DEBUG
        public const string AppKey = "cli_1780513218172658";
        public const string AppSecret = "78209786576f4078ae62b08ac690abfe";
#else
        public const string AppKey = "cli_1782724238186192";
        public const string AppSecret = "7a5d590da1b541d4b131c1af06cc33c2";
#endif

        public const string AccessTokenUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/api/v1/access_token/_get_access_token";

        /// <summary>提前多少秒刷新 Token，避免临界过期。</summary>
        public const int TokenRefreshBufferSeconds = 120;

        /// <summary>
        /// 物料自定义字段 link__c 等场景的 HTTP 基址（与 FRELATIVEPATH 拼接）。
        /// 附件上传已改为金蝶标准 AttachmentDownLoad(FileId)，不再依赖本地址读文件。
        /// </summary>
        public const string FileServerBaseUrl = "http://nsp.nanshanpo.com:8099";
    }
}
