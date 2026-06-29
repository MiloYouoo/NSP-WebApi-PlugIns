using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Material.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material
{
    /// <summary>MES 物料接口客户端。</summary>
    internal sealed class MesMaterialClient
    {
        private const int MaxRequestJsonLength = 3500;
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesMaterialImportRequest material)
        {
            string body = Serialize(material);
            try
            {
                return Post(body, material?.MaterialCode);
            }
            catch (InvalidOperationException ex)
            {
                throw AppendFailureContext(material?.MaterialCode, material?.BatchNoRuleCode, body, ex);
            }
        }

        public MesApiResponse ImportVirtual(MesMaterialVirtualImportRequest material)
        {
            string body = Serialize(material);
            try
            {
                return Post(body, material?.MaterialCode);
            }
            catch (InvalidOperationException ex)
            {
                throw AppendFailureContext(material?.MaterialCode, null, body, ex);
            }
        }

        private MesApiResponse Post(string body, string materialCode)
        {
            return _httpClient.PostWithAccessToken(
                MesMaterialApiConfig.ImportUrl,
                body,
                "MES 物料同步失败");
        }

        private static string Serialize(object material)
        {
            return JsonConvert.SerializeObject(
                material,
                new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
        }

        private static InvalidOperationException AppendFailureContext(
            string materialCode,
            string batchNoRuleCode,
            string requestJson,
            InvalidOperationException ex)
        {
            if (ex.Message.IndexOf("请求JSON=", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ex;
            }

            string message = ex.Message;
            if (IsBatchNoRuleRelatedError(ex.Message))
            {
                string hintValue = string.IsNullOrWhiteSpace(batchNoRuleCode) ? "（空）" : batchNoRuleCode.Trim();
                message += "（本次传入 batchNoRuleCode=" + hintValue + "）";
            }

            if (!string.IsNullOrWhiteSpace(materialCode))
            {
                message += "；物料编码=" + materialCode.Trim();
            }

            message += "；请求JSON=" + TruncateForDisplay(requestJson, MaxRequestJsonLength);
            return new InvalidOperationException(message, ex);
        }

        private static string TruncateForDisplay(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            {
                return text ?? string.Empty;
            }

            return text.Substring(0, maxLength) + "...(JSON过长已截断)";
        }

        private static bool IsBatchNoRuleRelatedError(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return false;
            }

            return message.IndexOf("批次号规则", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   message.IndexOf("批号规则", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   message.IndexOf("batchNoRule", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
