namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto
{
    internal sealed class MesWarehouseDbRow
    {
        public string StockId { get; set; }

        public string Number { get; set; }

        public string Name { get; set; }

        /// <summary>仓库属性 FSTOCKPROPERTY：1 普通仓库，2 车间仓库。</summary>
        public string StockProperty { get; set; }

        /// <summary>是否启用仓位 FISOPENLOCATION。</summary>
        public string IsOpenLocation { get; set; }

        /// <summary>管理系统 F_NSP_System。</summary>
        public string ManagementSystem { get; set; }
    }
}
