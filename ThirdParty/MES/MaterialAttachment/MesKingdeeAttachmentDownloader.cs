using Kingdee.BOS;
using Kingdee.BOS.WebApi.FormService;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment
{
    /// <summary>
    /// 通过金蝶标准附件下载接口按 FileId 取文件内容（使用当前 Context，无需额外账号密码）。
    /// </summary>
    internal static class MesKingdeeAttachmentDownloader
    {
        private const int MaxChunks = 512;

        public static byte[] DownloadByFileId(Context ctx, string fileId, out string fileName)
        {
            fileName = string.Empty;
            if (ctx == null)
            {
                throw new InvalidOperationException("金蝶附件下载失败：Context 为空");
            }

            if (string.IsNullOrWhiteSpace(fileId))
            {
                throw new InvalidOperationException("金蝶附件下载失败：FileId 为空");
            }

            string id = fileId.Trim();
            long startIndex = 0;
            var parts = new List<byte[]>();
            long totalLength = 0;

            for (int i = 0; i < MaxChunks; i++)
            {
                string requestJson = BuildRequestJson(id, startIndex);
                object raw = WebApiServiceCall.AttachmentDownLoad(ctx, requestJson);
                JObject result = ParseResultObject(raw);
                EnsureSuccess(result, id, requestJson, raw);

                string partBase64 = GetString(result, "FilePart");
                if (string.IsNullOrWhiteSpace(partBase64))
                {
                    throw new InvalidOperationException(
                        "金蝶附件下载失败：返回 FilePart 为空，FileId=" + id);
                }

                byte[] chunk = Convert.FromBase64String(partBase64);
                parts.Add(chunk);
                totalLength += chunk.Length;

                if (string.IsNullOrWhiteSpace(fileName))
                {
                    fileName = GetString(result, "FileName");
                }

                bool isLast = GetBool(result, "IsLast");
                if (isLast)
                {
                    break;
                }

                long nextIndex = GetLong(result, "StartIndex");
                if (nextIndex <= startIndex)
                {
                    // 兼容部分版本用累加长度作为下一偏移
                    nextIndex = startIndex + chunk.Length;
                }

                if (nextIndex <= startIndex)
                {
                    throw new InvalidOperationException(
                        "金蝶附件下载失败：分片偏移未前进，FileId=" + id +
                        "，StartIndex=" + startIndex);
                }

                startIndex = nextIndex;

                if (i == MaxChunks - 1)
                {
                    throw new InvalidOperationException(
                        "金蝶附件下载失败：分片次数超过上限，FileId=" + id);
                }
            }

            return Combine(parts, totalLength);
        }

        private static string BuildRequestJson(string fileId, long startIndex)
        {
            return "{\"FileId\":\"" + EscapeJson(fileId) + "\",\"StartIndex\":" + startIndex + "}";
        }

        private static string EscapeJson(string value)
        {
            return (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"");
        }

        private static JObject ParseResultObject(object raw)
        {
            if (raw == null)
            {
                throw new InvalidOperationException("金蝶附件下载失败：返回为空");
            }

            JToken root;
            string asString = raw as string;
            if (!string.IsNullOrWhiteSpace(asString))
            {
                root = JToken.Parse(asString);
            }
            else
            {
                root = JToken.FromObject(raw);
            }

            if (root == null || root.Type == JTokenType.Null)
            {
                throw new InvalidOperationException("金蝶附件下载失败：返回无法解析");
            }

            JToken result = root["Result"] ?? root["result"];
            if (result is JObject resultObj)
            {
                return resultObj;
            }

            if (root is JObject rootObj && rootObj["FilePart"] != null)
            {
                return rootObj;
            }

            throw new InvalidOperationException(
                "金蝶附件下载失败：返回缺少 Result。原始返回=" + Truncate(raw.ToString(), 1000));
        }

        private static void EnsureSuccess(JObject result, string fileId, string requestJson, object raw)
        {
            JToken status = result["ResponseStatus"] ?? result["responseStatus"];
            if (status == null)
            {
                return;
            }

            bool? isSuccess = status.Value<bool?>("IsSuccess") ?? status.Value<bool?>("isSuccess");
            if (isSuccess == false)
            {
                string message = status.Value<string>("Errors") ??
                                 status.ToString(Formatting.None);
                throw new InvalidOperationException(
                    "金蝶附件下载失败：FileId=" + fileId +
                    "；请求=" + requestJson +
                    "；错误=" + message +
                    "；原始返回=" + Truncate(Convert.ToString(raw), 1000));
            }
        }

        private static string GetString(JObject obj, string name)
        {
            JToken token = obj[name] ?? obj[ToCamel(name)];
            return token == null || token.Type == JTokenType.Null
                ? string.Empty
                : token.ToString();
        }

        private static bool GetBool(JObject obj, string name)
        {
            JToken token = obj[name] ?? obj[ToCamel(name)];
            if (token == null || token.Type == JTokenType.Null)
            {
                return false;
            }

            if (token.Type == JTokenType.Boolean)
            {
                return token.Value<bool>();
            }

            bool parsed;
            return bool.TryParse(token.ToString(), out parsed) && parsed;
        }

        private static long GetLong(JObject obj, string name)
        {
            JToken token = obj[name] ?? obj[ToCamel(name)];
            if (token == null || token.Type == JTokenType.Null)
            {
                return 0;
            }

            long value;
            return long.TryParse(token.ToString(), out value) ? value : 0;
        }

        private static string ToCamel(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return name;
            }

            return char.ToLowerInvariant(name[0]) + name.Substring(1);
        }

        private static byte[] Combine(IList<byte[]> parts, long totalLength)
        {
            if (parts == null || parts.Count == 0)
            {
                return new byte[0];
            }

            if (parts.Count == 1)
            {
                return parts[0];
            }

            var buffer = new byte[totalLength];
            int offset = 0;
            foreach (byte[] part in parts)
            {
                Buffer.BlockCopy(part, 0, buffer, offset, part.Length);
                offset += part.Length;
            }

            return buffer;
        }

        private static string Truncate(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            {
                return text ?? string.Empty;
            }

            return text.Substring(0, maxLength) + "...";
        }
    }
}
