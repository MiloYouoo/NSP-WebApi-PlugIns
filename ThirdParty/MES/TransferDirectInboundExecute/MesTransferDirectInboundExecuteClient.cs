using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute
{
    internal sealed class MesTransferDirectInboundExecuteClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public MesTransferDirectInboundExecuteCallResult ExecuteInbound(
            MesTransferDirectInboundExecuteRequest request)
        {
            string body = JsonConvert.SerializeObject(request, JsonSettings);
            try
            {
                MesApiResponse response = _httpClient.PostWithAccessToken(
                    MesTransferDirectInboundExecuteApiConfig.ExecuteInboundUrl,
                    body,
                    "MES 入库执行失败",
                    includePayloadInError: true);
                return new MesTransferDirectInboundExecuteCallResult
                {
                    Success = true,
                    Message = (response?.Message ?? string.Empty).Trim()
                };
            }
            catch (Exception ex)
            {
                return new MesTransferDirectInboundExecuteCallResult
                {
                    Success = false,
                    Message = ExtractMesMessage(ex)
                };
            }
        }

        private static string ExtractMesMessage(Exception ex)
        {
            string text = ex?.Message ?? string.Empty;
            const string marker = "；MES返回：";
            int idx = text.LastIndexOf(marker, StringComparison.Ordinal);
            if (idx >= 0)
            {
                string json = text.Substring(idx + marker.Length);
                try
                {
                    MesApiResponse parsed = JsonConvert.DeserializeObject<MesApiResponse>(json);
                    if (parsed != null && !string.IsNullOrWhiteSpace(parsed.Message))
                    {
                        return parsed.Message.Trim();
                    }
                }
                catch
                {
                    // 回退到异常文本
                }
            }

            return text.Trim();
        }
    }
}
