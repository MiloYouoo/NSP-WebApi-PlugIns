namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment.Dto
{
    /// <summary>金蝶侧待上传到 MES 的物料本地文件。</summary>
    internal sealed class MesMaterialLocalFile
    {
        public string FileId { get; set; }

        public string FileName { get; set; }

        public string RelativePath { get; set; }

        public byte[] Content { get; set; }
    }
}
