namespace NSP.Robin.WebApi.ThirdParty.MES.Supplier.Dto
{
    /// <summary>
    /// 从 T_BD_SUPPLIER / T_BD_SUPPLIER_L 读取的供应商数据。
    /// </summary>
    internal sealed class MesSupplierDbRow
    {
        public string SupplierId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
