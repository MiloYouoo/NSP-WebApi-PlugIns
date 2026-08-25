using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.Dto
{
    internal sealed class MesTransferDirectInboundExecuteDbRow
    {
        public string BillId { get; set; }
        public string BillNo { get; set; }
        public string SrcWarehouseCode { get; set; }
        public string DestWarehouseCode { get; set; }
        public string Remark { get; set; }
        public IList<MesTransferDirectInboundExecuteEntryDbRow> Entries { get; set; }
    }

    internal sealed class MesTransferDirectInboundExecuteEntryDbRow
    {
        public string EntryId { get; set; }
        public string LineNo { get; set; }
        public string MaterialCode { get; set; }
        public string UnitCode { get; set; }
        public decimal Qty { get; set; }
        public string BatchNo { get; set; }
        public DateTime? ProduceDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string ShortageStorageLocationCode { get; set; }
        public string SupplierCode { get; set; }
        public string Remark { get; set; }
    }

    internal sealed class MesTransferDirectInboundExecuteCallResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    internal sealed class MesTransferDirectInboundExecuteFailedEntryKey
    {
        public string BillId { get; set; }
        public string EntryId { get; set; }
    }
}
