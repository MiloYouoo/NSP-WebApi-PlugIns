namespace NSP.Robin.WebApi.ThirdParty.MES.Customer.Dto
{
    /// <summary>
    /// 从 T_BD_CUSTOMER / T_BD_CUSTOMER_L 读取的客户数据。
    /// </summary>
    internal sealed class MesCustomerDbRow
    {
        public string CustomerId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
