using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom
{
    /// <summary>MES 物料清单接口客户端。</summary>
    internal sealed class MesBomClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public MesApiResponse Import(MesBomImportRequest bom)
        {
            string body = JsonConvert.SerializeObject(
                bom,
                new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
            try
            {
                return _httpClient.PostWithAccessToken(
                    MesBomApiConfig.ImportUrl,
                    body,
                    "MES 物料清单同步失败");
            }
            catch (InvalidOperationException ex)
            {
                throw AppendFailureContext(bom, body, ex);
            }
        }

        private static InvalidOperationException AppendFailureContext(
            MesBomImportRequest bom,
            string requestJson,
            InvalidOperationException ex)
        {
            if (ex.Message.IndexOf("请求JSON=", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ex;
            }

            string message = ex.Message;
            if (!string.IsNullOrWhiteSpace(bom?.MaterialCode))
            {
                message += "；物料编码=" + bom.MaterialCode.Trim();
            }

            if (!string.IsNullOrWhiteSpace(bom?.Version))
            {
                message += "；BOM版本=" + bom.Version.Trim();
            }

            message += "；请求JSON=" + (requestJson ?? string.Empty);
            return new InvalidOperationException(message, ex);
        }
    }
}
