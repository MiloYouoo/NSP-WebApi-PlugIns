using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto
{
    internal sealed class MesInventoryDbRow
    {
        public string BillId { get; set; }
        public string BillNo { get; set; }
        public string StockDirect { get; set; }
        public string WarehouseCode { get; set; }
        public string Remark { get; set; }
        public IList<MesInventoryEntryDbRow> Entries { get; set; }
    }
}
