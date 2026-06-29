namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirect.Dto
{
    internal sealed class MesTransferDirectEntryDbRow
    {
        public string EntryId { get; set; }
        public string LineNo { get; set; }
        public string MaterialCode { get; set; }
        public string UnitName { get; set; }
        public decimal Qty { get; set; }
        public string BatchNo { get; set; }
        public string ProduceDate { get; set; }
        public string ExpiryDate { get; set; }
        public string Remark { get; set; }
    }
}
