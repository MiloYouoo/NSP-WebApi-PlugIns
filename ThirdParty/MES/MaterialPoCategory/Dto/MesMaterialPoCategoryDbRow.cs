namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialPoCategory.Dto
{
    /// <summary>物料产品类别批次编码对照表 NSP_LWCPPLPCDZB 读取行。</summary>
    internal sealed class MesMaterialPoCategoryDbRow
    {
        /// <summary>对照表内码。</summary>
        public string MappingId { get; set; }

        /// <summary>F_WLBM 物料内码（可能不是 100 组织）。</summary>
        public string MaterialId { get; set; }

        /// <summary>对照表上物料编码（由 F_WLBM 解析）。</summary>
        public string MaterialNumber { get; set; }

        /// <summary>F_WLLBPCBM 物料类别批次编码，写入 MES customFields.WLPCBM__c。</summary>
        public string MaterialCategoryBatchCode { get; set; }
    }
}
