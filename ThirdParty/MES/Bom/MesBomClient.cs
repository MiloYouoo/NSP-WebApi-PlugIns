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

        public MesBomDetailSnapshot QueryDetail(string materialCode, string version)
        {
            var request = new MesBomDetailRequest
            {
                MaterialCode = materialCode?.Trim(),
                Version = version?.Trim()
            };
            string body = JsonConvert.SerializeObject(request);
            try
            {
                string responseText = _httpClient.PostWithAccessTokenRaw(
                    MesBomApiConfig.DetailUrl,
                    body,
                    "MES 物料清单查询失败",
                    includePayloadInError: true);
                try
                {
                    return MesBomDetailParser.Parse(responseText);
                }
                catch (InvalidOperationException parseEx)
                {
                    if (parseEx.Message.IndexOf("MES返回", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        throw parseEx;
                    }

                    throw new InvalidOperationException(
                        parseEx.Message + "；MES返回：" + responseText,
                        parseEx);
                }
            }
            catch (InvalidOperationException ex)
            {
                throw AppendQueryFailureContext(materialCode, version, body, ex);
            }
        }

        public MesApiResponse Import(MesBomImportRequest bom)
        {
            string body = Serialize(bom);
            try
            {
                return PostImport(body, bom?.MaterialCode, bom?.Version);
            }
            catch (InvalidOperationException ex)
            {
                throw AppendImportFailureContext(bom?.MaterialCode, bom?.Version, body, ex);
            }
        }

        public MesApiResponse ImportVirtual(MesBomVirtualImportRequest bom)
        {
            string body = Serialize(bom);
            try
            {
                return PostImport(body, bom?.MaterialCode, bom?.Version);
            }
            catch (InvalidOperationException ex)
            {
                throw AppendImportFailureContext(bom?.MaterialCode, bom?.Version, body, ex);
            }
        }

        private MesApiResponse PostImport(string body, string materialCode, string version)
        {
            return _httpClient.PostWithAccessToken(
                MesBomApiConfig.ImportUrl,
                body,
                "MES 物料清单同步失败",
                includePayloadInError: true);
        }

        private static string Serialize(object bom)
        {
            return JsonConvert.SerializeObject(
                bom,
                new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
        }

        private static InvalidOperationException AppendQueryFailureContext(
            string materialCode,
            string version,
            string requestJson,
            InvalidOperationException ex)
        {
            if (ex.Message.IndexOf("请求JSON", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ex;
            }

            string message = ex.Message;
            if (!string.IsNullOrWhiteSpace(materialCode))
            {
                message += "；物料编码=" + materialCode.Trim();
            }

            if (!string.IsNullOrWhiteSpace(version))
            {
                message += "；BOM版本=" + version.Trim();
            }

            message += "；请求JSON：" + (requestJson ?? string.Empty);
            return new InvalidOperationException(message, ex);
        }

        private static InvalidOperationException AppendImportFailureContext(
            string materialCode,
            string version,
            string requestJson,
            InvalidOperationException ex)
        {
            if (ex.Message.IndexOf("请求JSON", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ex;
            }

            string message = ex.Message;
            if (!string.IsNullOrWhiteSpace(materialCode))
            {
                message += "；物料编码=" + materialCode.Trim();
            }

            if (!string.IsNullOrWhiteSpace(version))
            {
                message += "；BOM版本=" + version.Trim();
            }

            message += "；请求JSON：" + (requestJson ?? string.Empty);
            return new InvalidOperationException(message, ex);
        }
    }
}
