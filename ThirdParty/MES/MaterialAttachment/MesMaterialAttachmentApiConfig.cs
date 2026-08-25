namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment
{
    /// <summary>MES 物料附件（图片/文件）相关接口地址。</summary>
    internal static class MesMaterialAttachmentApiConfig
    {
        public const string UploadUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/imexport/open/v1/file/sdk/_upload";

        public const string BulkUpdateAttachmentUrl =
            "https://mes.nanshanpo.com/api/openapi/domain/web/v1/route/material/open/v1/material/_bulk_update_material_attachment";
    }
}
