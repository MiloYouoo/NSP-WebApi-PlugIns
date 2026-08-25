using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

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
            string responseText = PostWithAccessTokenRaw(apiUrl, jsonBody, failurePrefix, includePayloadInError);
            return JsonConvert.DeserializeObject<MesApiResponse>(responseText);
        }

        /// <summary>POST 调用成功（code=200）时返回完整响应 JSON 文本。</summary>
        public string PostWithAccessTokenRaw(
            string apiUrl,
            string jsonBody,
            string failurePrefix,
            bool includePayloadInError = true)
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

            return responseText;
        }

        /// <summary>
        /// multipart/form-data 上传单个文件，成功（code=200）时返回完整响应 JSON。
        /// </summary>
        public string PostMultipartFileWithAccessToken(
            string apiUrl,
            byte[] fileContent,
            string fileName,
            string formFieldName,
            string failurePrefix)
        {
            if (fileContent == null || fileContent.Length == 0)
            {
                throw new InvalidOperationException(failurePrefix + "：上传文件内容为空");
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new InvalidOperationException(failurePrefix + "：上传文件名为空");
            }

            string token = GetAccessToken();
            string url = apiUrl + "?access_token=" + Uri.EscapeDataString(token);
            string fieldName = string.IsNullOrWhiteSpace(formFieldName) ? "file" : formFieldName.Trim();
            string responseText = PostMultipartFile(url, fileContent, fileName.Trim(), fieldName);
            var response = JsonConvert.DeserializeObject<MesApiResponse>(responseText);
            if (response == null)
            {
                throw new InvalidOperationException(
                    failurePrefix + "，返回无法解析：" + responseText);
            }

            if (response.Code != 200)
            {
                throw new InvalidOperationException(
                    failurePrefix + "：" + (response.Message ?? responseText) +
                    "；MES返回：" + responseText);
            }

            return responseText;
        }

        private static string PostJson(string url, string jsonBody)
        {
            byte[] data = Encoding.UTF8.GetBytes(jsonBody ?? string.Empty);
            return SendHttpRequest(url, "application/json", data);
        }

        private static string PostMultipartFile(
            string url,
            byte[] fileContent,
            string fileName,
            string formFieldName)
        {
            string boundary = "----MesBoundary" + DateTime.UtcNow.Ticks.ToString("x");
            byte[] body = BuildMultipartBody(boundary, formFieldName, fileName, fileContent);
            return SendHttpRequest(url, "multipart/form-data; boundary=" + boundary, body);
        }

        private static byte[] BuildMultipartBody(
            string boundary,
            string formFieldName,
            string fileName,
            byte[] fileContent)
        {
            string header =
                "--" + boundary + "\r\n" +
                "Content-Disposition: form-data; name=\"" + formFieldName +
                "\"; filename=\"" + EscapeContentDispositionFileName(fileName) + "\"\r\n" +
                "Content-Type: application/octet-stream\r\n\r\n";
            string footer = "\r\n--" + boundary + "--\r\n";

            byte[] headerBytes = Encoding.UTF8.GetBytes(header);
            byte[] footerBytes = Encoding.UTF8.GetBytes(footer);
            byte[] body = new byte[headerBytes.Length + fileContent.Length + footerBytes.Length];
            Buffer.BlockCopy(headerBytes, 0, body, 0, headerBytes.Length);
            Buffer.BlockCopy(fileContent, 0, body, headerBytes.Length, fileContent.Length);
            Buffer.BlockCopy(footerBytes, 0, body, headerBytes.Length + fileContent.Length, footerBytes.Length);
            return body;
        }

        private static string EscapeContentDispositionFileName(string fileName)
        {
            return (fileName ?? string.Empty).Replace("\"", "_");
        }

        /// <summary>连接层瞬时失败时最多再试 2 次（共 3 次）。</summary>
        private const int MaxConnectionRetryCount = 2;

        private static string SendHttpRequest(string url, string contentType, byte[] body)
        {
            Exception lastError = null;
            for (int attempt = 0; attempt <= MaxConnectionRetryCount; attempt++)
            {
                try
                {
                    return SendHttpRequestOnce(url, contentType, body);
                }
                catch (WebException ex)
                {
                    lastError = ex;
                    if (attempt >= MaxConnectionRetryCount || !IsTransientConnectionError(ex))
                    {
                        throw;
                    }

                    Thread.Sleep(300 * (attempt + 1));
                }
            }

            throw lastError ?? new InvalidOperationException("MES HTTP 请求失败。");
        }

        private static string SendHttpRequestOnce(string url, string contentType, byte[] body)
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
            {
                ServicePointManager.ServerCertificateValidationCallback = CheckValidationResult;
                request.ProtocolVersion = HttpVersion.Version11;
            }

            request.Method = "POST";
            request.ContentType = contentType;
            request.ContentLength = body == null ? 0 : body.Length;
            request.KeepAlive = false;

            using (Stream stream = request.GetRequestStream())
            {
                if (body != null && body.Length > 0)
                {
                    stream.Write(body, 0, body.Length);
                }
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }

        private static bool IsTransientConnectionError(WebException ex)
        {
            if (ex == null)
            {
                return false;
            }

            if (ex.Status == WebExceptionStatus.KeepAliveFailure ||
                ex.Status == WebExceptionStatus.ConnectionClosed ||
                ex.Status == WebExceptionStatus.ReceiveFailure ||
                ex.Status == WebExceptionStatus.SendFailure ||
                ex.Status == WebExceptionStatus.Timeout ||
                ex.Status == WebExceptionStatus.ConnectFailure)
            {
                return true;
            }

            string message = ex.Message ?? string.Empty;
            return message.IndexOf("连接被意外关闭", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   message.IndexOf("基础连接已经关闭", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   message.IndexOf("underlying connection was closed", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool CheckValidationResult(object sender, X509Certificate certificate,
            X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }
    }
}
