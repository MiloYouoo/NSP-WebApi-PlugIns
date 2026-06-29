namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply
{
    internal static class MesOutStockApplyApiConfig
    {
        public const string OutboundImportUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/inventory/open/v1/outbound_order/_doimport";

        public const string BatchNoBulkSaveUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/material/open/v1/batch_no/_bulk_save";
    }
}
