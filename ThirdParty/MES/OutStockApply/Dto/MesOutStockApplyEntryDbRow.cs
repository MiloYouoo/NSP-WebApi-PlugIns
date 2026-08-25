namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply.Dto
{
    internal sealed class MesOutStockApplyEntryDbRow
    {
        public string EntryId { get; set; }
        public string LineNo { get; set; }
        public string MaterialCode { get; set; }
        public string UnitName { get; set; }
        public decimal Qty { get; set; }
        public string BatchNo { get; set; }
        public string ProduceDate { get; set; }
        public string ExpiryDate { get; set; }
        /// <summary>库存状态中文名称（BD_StockStatus.Name）。</summary>
        public string StockStatusName { get; set; }
        public string Remark { get; set; }
    }
}
