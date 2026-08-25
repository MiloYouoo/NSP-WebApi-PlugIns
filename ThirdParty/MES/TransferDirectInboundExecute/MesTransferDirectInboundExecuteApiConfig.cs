namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute
{
    internal static class MesTransferDirectInboundExecuteApiConfig
    {
        public const string ExecuteInboundUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/inventory/open/v2/inbound_order/execute/_inbound";

        public const string ManagementSystemMesErp = "MES_ERP";

        public const string ManagementSystemWdt = "WDT";

        public const string MesReturnField = "F_NSP_MesReturn";

        public const string ShortageField = "F_NSP_Shortage";

        public const string VarianceQtyField = "F_NSP_VarianceQty";

        public const int MesReturnMaxLength = 2000;

        public const int DefaultBizType = 0;

        public const int DefaultCodeCount = 1;

        public const string MesReturnBizName = "直接调拨单同步";

        public const string MesReturnFailedText = "调用接口失败";

        public const string MesReturnSuccessText = "调用接口成功";

        public const string MesReturnFailedMarker = "[" + MesReturnBizName + "]" + MesReturnFailedText;
    }
}
