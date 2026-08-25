using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment
{
    /// <summary>MES 物料附件上传 / 批量更新客户端。</summary>
    internal sealed class MesMaterialAttachmentClient
    {
        private const string UploadFormFieldName = "file";
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public long UploadFile(byte[] fileContent, string fileName)
        {
            string responseText = _httpClient.PostMultipartFileWithAccessToken(
                MesMaterialAttachmentApiConfig.UploadUrl,
                fileContent,
                fileName,
                UploadFormFieldName,
                "MES 物料文件上传失败");

            var response = JsonConvert.DeserializeObject<MesFileUploadResponse>(responseText);
            if (response?.Data == null || response.Data.Id <= 0)
            {
                throw new InvalidOperationException(
                    "MES 物料文件上传失败：未返回有效文件 id；MES返回：" + responseText);
            }

            return response.Data.Id;
        }

        public MesApiResponse BulkUpdateAttachment(string materialCode, IList<long> attachmentIds)
        {
            if (string.IsNullOrWhiteSpace(materialCode))
            {
                throw new InvalidOperationException("MES 物料附件更新失败：物料编码为空");
            }

            if (attachmentIds == null || attachmentIds.Count == 0)
            {
                throw new InvalidOperationException("MES 物料附件更新失败：attachmentIds 为空");
            }

            var request = new MesMaterialAttachmentUpdateRequest
            {
                ItemList = new List<MesMaterialAttachmentUpdateItem>
                {
                    new MesMaterialAttachmentUpdateItem
                    {
                        MaterialCode = materialCode.Trim(),
                        AttachmentIds = attachmentIds
                    }
                }
            };

            string body = JsonConvert.SerializeObject(request);
            return _httpClient.PostWithAccessToken(
                MesMaterialAttachmentApiConfig.BulkUpdateAttachmentUrl,
                body,
                "MES 物料附件更新失败",
                includePayloadInError: true);
        }
    }
}
