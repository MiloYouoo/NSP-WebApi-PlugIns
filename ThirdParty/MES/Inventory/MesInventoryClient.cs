using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory
{
    internal sealed class MesInventoryClient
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
                MesInventoryApiConfig.OutboundImportUrl,
                body,
                "MES 其他出库单同步失败",
                includePayloadInError: true);
        }

        public MesApiResponse ImportInbound(MesInboundOrderImportRequest request)
        {
            string body = JsonConvert.SerializeObject(request, JsonSettings);
            return _httpClient.PostWithAccessToken(
                MesInventoryApiConfig.InboundImportUrl,
                body,
                "MES 其他入库单同步失败",
                includePayloadInError: true);
        }

        public MesApiResponse BulkSaveBatchNo(MesBatchNoBulkSaveRequest request)
        {
            string body = JsonConvert.SerializeObject(request, JsonSettings);
            return _httpClient.PostWithAccessToken(
                MesInventoryApiConfig.BatchNoBulkSaveUrl,
                body,
                "MES 批次同步失败",
                includePayloadInError: true);
        }
    }
}
