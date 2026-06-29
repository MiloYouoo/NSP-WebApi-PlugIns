using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.WorkOrder.Dto
{
    internal sealed class MesWorkOrderDbRow
    {
        public string BillId { get; set; }
        public string BillNo { get; set; }
        public string Remark { get; set; }
        public DateTime PlanStartDate { get; set; }
        public DateTime PlanFinishDate { get; set; }
        public string ProductionDepartmentCode { get; set; }
        public string IsCommerceBom { get; set; }
        public string SaleOrderNo { get; set; }
        public string SaleOrderEntrySeq { get; set; }
        public string MaterialCode { get; set; }
        public decimal OrderQty { get; set; }
        public string UnitName { get; set; }
        public string BomNumber { get; set; }
    }
}
