using Newtonsoft.Json;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialAttachment.Dto
{
    /// <summary>MES 批量更新物料附件请求体。</summary>
    internal sealed class MesMaterialAttachmentUpdateRequest
    {
        [JsonProperty("itemList")]
        public IList<MesMaterialAttachmentUpdateItem> ItemList { get; set; }
    }

    internal sealed class MesMaterialAttachmentUpdateItem
    {
        [JsonProperty("attachmentIds")]
        public IList<long> AttachmentIds { get; set; }

        [JsonProperty("materialCode")]
        public string MaterialCode { get; set; }
    }
}
