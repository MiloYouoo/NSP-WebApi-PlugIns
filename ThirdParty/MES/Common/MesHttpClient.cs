using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace NSP.Robin.WebApi.ThirdParty.MES.Common
{
    /// <summary>
    /// MES 公共 HTTP 能力：Token 获取、带 access_token 的 POST 调用。
    /// </summary>
    internal sealed class MesHttpClient
    {
        private static readonly object TokenLock = new object();
        private static string _cachedToken;
        private static DateTime _tokenExpireAt = DateTime.MinValue;

        public string GetAccessToken()
        {
            lock (TokenLock)
            {
                if (!string.IsNullOrEmpty(_cachedToken) &&
                    DateTime.UtcNow < _tokenExpireAt.AddSeconds(-MesApiConfig.TokenRefreshBufferSeconds))
                {
                    return _cachedToken;
                }

                var request = new MesAccessTokenRequest
                {
                    AppKey = MesApiConfig.AppKey,
                    AppSecret = MesApiConfig.AppSecret
                };

                string body = JsonConvert.SerializeObject(request);
                string responseText = PostJson(MesApiConfig.AccessTokenUrl, body);
                var response = JsonConvert.DeserializeObject<MesAccessTokenResponse>(responseText);
                if (response == null || response.Code != 200 || response.Data == null ||
                    string.IsNullOrWhiteSpace(response.Data.AppAccessToken))
                {
                    string msg = response?.Message ?? responseText;
                    throw new InvalidOperationException("获取 MES Token 失败：" + msg);
                }

                _cachedToken = response.Data.AppAccessToken;
                long expireSeconds = response.Data.Expire > 0 ? response.Data.Expire : 3600;
                _tokenExpireAt = DateTime.UtcNow.AddSeconds(expireSeconds);
                return _cachedToken;
            }
        }

        public MesApiResponse PostWithAccessToken(string apiUrl, string jsonBody, string failurePrefix)
        {
            return PostWithAccessToken(apiUrl, jsonBody, failurePrefix, includePayloadInError: false);
        }

        public MesApiResponse PostWithAccessToken(
            string apiUrl,
            string jsonBody,
            string failurePrefix,
            bool includePayloadInError)
        {
            string token = GetAccessToken();
            string url = apiUrl + "?access_token=" + Uri.EscapeDataString(token);
            string responseText = PostJson(url, jsonBody);
            var response = JsonConvert.DeserializeObject<MesApiResponse>(responseText);
            if (response == null)
            {
                string message = failurePrefix + "，返回无法解析：" + responseText;
                if (includePayloadInError)
                {
                    message += "；请求JSON：" + (jsonBody ?? string.Empty);
                }

                throw new InvalidOperationException(message);
            }

            if (response.Code != 200)
            {
                string message = failurePrefix + "：" + (response.Message ?? responseText);
                if (includePayloadInError)
                {
                    message += "；请求JSON：" + (jsonBody ?? string.Empty);
                    message += "；MES返回：" + responseText;
                }

                throw new InvalidOperationException(message);
            }

            return response;
        }

        private static string PostJson(string url, string jsonBody)
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            HttpWebRequest request;
            if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
            {
                ServicePointManager.ServerCertificateValidationCallback = CheckValidationResult;
                request = (HttpWebRequest)WebRequest.Create(url);
                request.ProtocolVersion = HttpVersion.Version10;
            }
            else
            {
                request = (HttpWebRequest)WebRequest.Create(url);
            }

            byte[] data = Encoding.UTF8.GetBytes(jsonBody ?? string.Empty);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = data.Length;

            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }

        private static bool CheckValidationResult(object sender, X509Certificate certificate,
            X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }
    }
}
