using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirect.Dto
{
    internal sealed class MesTransferDirectDbRow
    {
        public string BillId { get; set; }
        public string BillNo { get; set; }
        public string SrcWarehouseCode { get; set; }
        public string DestWarehouseCode { get; set; }
        public string Remark { get; set; }
        public IList<MesTransferDirectEntryDbRow> Entries { get; set; }
    }
}
