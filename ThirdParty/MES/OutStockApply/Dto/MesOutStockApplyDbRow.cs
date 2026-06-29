using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply.Dto
{
    internal sealed class MesOutStockApplyDbRow
    {
        public string BillId { get; set; }
        public string BillNo { get; set; }
        public string WarehouseCode { get; set; }
        public string Remark { get; set; }
        public IList<MesOutStockApplyEntryDbRow> Entries { get; set; }
    }
}
