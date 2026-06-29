using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply
{
    internal sealed class MesOutStockApplyClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public MesApiResponse ImportOutbound(MesOutboundOrderImportRequest request)
        {
            string body = JsonConvert.SerializeObject(request, JsonSettings);
            return _httpClient.PostWithAccessToken(
                MesOutStockApplyApiConfig.OutboundImportUrl,
                body,
                "MES 出库申请单同步失败",
                includePayloadInError: true);
        }

        public MesApiResponse BulkSaveBatchNo(MesBatchNoBulkSaveRequest request)
        {
            string body = JsonConvert.SerializeObject(request, JsonSettings);
            return _httpClient.PostWithAccessToken(
                MesOutStockApplyApiConfig.BatchNoBulkSaveUrl,
                body,
                "MES 出库申请单批次同步失败");
        }
    }
}
