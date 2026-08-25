using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Material;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment.Dto;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment
{
    /// <summary>
    /// 物料图片/附件同步 MES（独立于物料导入）：
    /// 1）上传金蝶文件到 MES 文件服务；2）按物料编码批量更新 attachmentIds。
    /// 须在物料导入成功之后调用。
    /// </summary>
    internal static class MesMaterialAttachmentSyncExecutor
    {
        private static readonly MesMaterialAttachmentClient AttachmentClient =
            new MesMaterialAttachmentClient();

        public static void SyncMaterialAttachment(Context ctx, string materialId)
        {
            ValidateMaterialId(materialId);

            if (!MesMaterialAttachmentSyncStore.IsAllowedUseOrgMaterial(ctx, materialId))
            {
                return;
            }

            if (!MesMaterialSyncStore.IsNeedSyncToMes(ctx, materialId))
            {
                return;
            }

            string materialNumber = MesMaterialAttachmentSyncStore.LoadMaterialNumber(ctx, materialId);
            if (string.IsNullOrWhiteSpace(materialNumber))
            {
                throw new InvalidOperationException("物料编码不能为空，FMATERIALID=" + materialId);
            }

            IList<MesMaterialLocalFile> localFiles =
                MesMaterialAttachmentSyncStore.LoadLocalFiles(ctx, materialId, materialNumber);
            if (localFiles == null || localFiles.Count == 0)
            {
                return;
            }

            var attachmentIds = new List<long>();
            foreach (MesMaterialLocalFile file in localFiles)
            {
                long mesFileId = AttachmentClient.UploadFile(file.Content, file.FileName);
                attachmentIds.Add(mesFileId);
            }

            AttachmentClient.BulkUpdateAttachment(materialNumber, attachmentIds);
        }

        private static void ValidateMaterialId(string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId) || !Regex.IsMatch(materialId, @"^\d+$"))
            {
                throw new InvalidOperationException("物料内码无效：" + materialId);
            }
        }
    }
}
