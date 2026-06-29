namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory
{
    internal static class MesInventoryApiConfig
    {
        public const string OutboundImportUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/inventory/open/v1/outbound_order/_doimport";

        public const string InboundImportUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/inventory/open/v1/inbound_order/_doimport";

        public const string BatchNoBulkSaveUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/material/open/v1/batch_no/_bulk_save";
    }
}
