namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialDisable
{
    /// <summary>MES 物料启用/禁用接口地址。</summary>
    internal static class MesMaterialDisableApiConfig
    {
        public const string UpdateEnableFlagUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/material/open/v2/material/_update_enable_flag";

        /// <summary>MES 禁用标识，固定传 0。</summary>
        public const int DisableEnableFlag = 0;

        /// <summary>MES 启用标识，固定传 1。</summary>
        public const int EnableEnableFlag = 1;
    }
}
