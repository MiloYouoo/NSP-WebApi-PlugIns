namespace NSP.Robin.WebApi.ThirdParty.MES.Material.Dto
{
    /// <summary>
    /// 从物料主表及各子单据体（库存/生产/计划）读取的 MES 同步数据。
    /// </summary>
    internal sealed class MesMaterialDbRow
    {
        public string MaterialId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Specification { get; set; }
        public string Description { get; set; }
        public string CategoryNumber { get; set; }
        public string CategoryName { get; set; }
        public string BaseUnitNumber { get; set; }
        public string BaseUnitName { get; set; }
        public string ErpClsId { get; set; }
        public string StoreUnitNumber { get; set; }
        public string StoreUnitName { get; set; }
        public string IsBatchManage { get; set; }
        public string ExpPeriod { get; set; }
        public string ExpUnit { get; set; }
        public string DefaultStockNumber { get; set; }
        public string ProduceUnitNumber { get; set; }
        public string ProduceUnitName { get; set; }
        public decimal MinPackQty { get; set; }

        /// <summary>单据头 F_nsp_Consignor（BD_Customer / BD_Supplier / BD_OwnerOrg）。</summary>
        public string ConsignorType { get; set; }

        /// <summary>单据头 F_Nsp_Customer 对应客户编码。</summary>
        public string CustomerNumber { get; set; }

        /// <summary>单据头 F_Nsp_Supplier 对应供应商编码。</summary>
        public string SupplierNumber { get; set; }

        /// <summary>物料是否在 NSP_LWCPPLPCDZB 批次对照表中。</summary>
        public bool IsInMaterialCategoryBatchMapping { get; set; }

        /// <summary>NSP_LWCPPLPCDZB.F_WLLBPCBM 物料类别批次编码。</summary>
        public string MaterialCategoryBatchCode { get; set; }

        /// <summary>物料图片/附件完整访问地址（优先图片页签，其次附件面板），无文件时为空。</summary>
        public string AttachmentLink { get; set; }
    }
}
