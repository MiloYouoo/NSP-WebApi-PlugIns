using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Material;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment.Dto;
using System;
using System.Collections.Generic;
using System.IO;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment
{
    /// <summary>
    /// 读取金蝶物料图片/附件元数据，并通过标准附件下载接口按 FileId 取文件字节。
    /// </summary>
    internal static class MesMaterialAttachmentSyncStore
    {
        public static bool IsAllowedUseOrgMaterial(Context ctx, string materialId)
        {
            return MesMaterialSyncStore.IsAllowedUseOrgMaterial(ctx, materialId);
        }

        public static string LoadMaterialNumber(Context ctx, string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                return string.Empty;
            }

            string sql = string.Format(
                "SELECT TOP 1 ISNULL(FNUMBER, '') AS MaterialNumber " +
                "FROM T_BD_MATERIAL WHERE FMATERIALID = {0}",
                materialId.Trim());
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return string.Empty;
            }

            return ReadString(rows[0], "MaterialNumber");
        }

        /// <summary>
        /// 收集待上传文件：优先图片页签，再附加附件面板文件（按 FFILEID 去重），
        /// 再通过金蝶 AttachmentDownLoad 按 FileId 下载内容。
        /// </summary>
        public static IList<MesMaterialLocalFile> LoadLocalFiles(
            Context ctx,
            string materialId,
            string materialNumber)
        {
            var result = new List<MesMaterialLocalFile>();
            var seenFileIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            MesMaterialLocalFile imageFile = LoadImageFile(ctx, materialId);
            if (imageFile != null)
            {
                TryAddFile(result, seenFileIds, imageFile);
            }

            foreach (MesMaterialLocalFile attachment in LoadAttachmentFiles(ctx, materialNumber))
            {
                TryAddFile(result, seenFileIds, attachment);
            }

            foreach (MesMaterialLocalFile file in result)
            {
                string downloadedName;
                file.Content = MesKingdeeAttachmentDownloader.DownloadByFileId(
                    ctx,
                    file.FileId,
                    out downloadedName);

                if (file.Content == null || file.Content.Length == 0)
                {
                    throw new InvalidOperationException(
                        "金蝶附件下载内容为空，FileId=" + file.FileId);
                }

                if (!string.IsNullOrWhiteSpace(downloadedName))
                {
                    file.FileName = downloadedName.Trim();
                }
                else if (string.IsNullOrWhiteSpace(file.FileName) ||
                         file.FileName.IndexOf('/') >= 0 ||
                         file.FileName.IndexOf('\\') >= 0)
                {
                    string fromPath = string.IsNullOrWhiteSpace(file.RelativePath)
                        ? string.Empty
                        : Path.GetFileName(file.RelativePath.Replace('\\', '/'));
                    file.FileName = string.IsNullOrWhiteSpace(fromPath)
                        ? (file.FileId + ".bin")
                        : fromPath;
                }
            }

            return result;
        }

        private static bool TryAddFile(
            IList<MesMaterialLocalFile> result,
            HashSet<string> seenFileIds,
            MesMaterialLocalFile file)
        {
            if (file == null || string.IsNullOrWhiteSpace(file.FileId))
            {
                return false;
            }

            string fileId = file.FileId.Trim();
            if (!seenFileIds.Add(fileId))
            {
                return false;
            }

            file.FileId = fileId;
            result.Add(file);
            return true;
        }

        private static MesMaterialLocalFile LoadImageFile(Context ctx, string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                return null;
            }

            string sql = string.Format(
                "SELECT TOP 1 " +
                "CONVERT(VARCHAR(50), M.FIMAGEFILESERVER) AS FileId, " +
                "ISNULL(b.FRELATIVEPATH, '') AS RelativePath, " +
                "ISNULL(b.FRELATIVEPATH, '') AS FileName " +
                "FROM T_BD_MATERIAL M " +
                "LEFT JOIN T_BAS_FileServerFileInfo b " +
                "ON CONVERT(VARCHAR(50), M.FIMAGEFILESERVER) = CONVERT(VARCHAR(50), b.FFILEID) " +
                "WHERE M.FMATERIALID = {0} " +
                "AND ISNULL(CONVERT(VARCHAR(50), M.FIMAGEFILESERVER), '') <> ''",
                materialId.Trim());

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return null;
            }

            return ToLocalFile(rows[0]);
        }

        private static IList<MesMaterialLocalFile> LoadAttachmentFiles(Context ctx, string materialNumber)
        {
            var list = new List<MesMaterialLocalFile>();
            if (string.IsNullOrWhiteSpace(materialNumber))
            {
                return list;
            }

            string safeNumber = materialNumber.Trim().Replace("'", "''");
            string sql = string.Format(
                "SELECT " +
                "CONVERT(VARCHAR(50), a.FFILEID) AS FileId, " +
                "ISNULL(b.FRELATIVEPATH, '') AS RelativePath, " +
                "ISNULL(a.FATTACHMENTNAME, '') AS FileName " +
                "FROM T_BAS_Attachment a " +
                "LEFT JOIN T_BAS_FileServerFileInfo b ON a.FFILEID = b.FFILEID " +
                "WHERE a.FBILLNO = N'{0}' AND a.FBILLTYPE = 'BD_MATERIAL' " +
                "AND ISNULL(CONVERT(VARCHAR(50), a.FFILEID), '') <> ''",
                safeNumber);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return list;
            }

            foreach (DynamicObject row in rows)
            {
                MesMaterialLocalFile file = ToLocalFile(row);
                if (file != null)
                {
                    list.Add(file);
                }
            }

            return list;
        }

        private static MesMaterialLocalFile ToLocalFile(DynamicObject row)
        {
            if (row == null)
            {
                return null;
            }

            string fileId = ReadString(row, "FileId");
            if (string.IsNullOrWhiteSpace(fileId))
            {
                return null;
            }

            return new MesMaterialLocalFile
            {
                FileId = fileId,
                RelativePath = ReadString(row, "RelativePath"),
                FileName = ReadString(row, "FileName")
            };
        }

        private static string ReadString(DynamicObject row, string key)
        {
            if (row == null || string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            try
            {
                object val = row[key];
                return val == null ? string.Empty : val.ToString().Trim();
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
