namespace NSP.Robin.WebApi.ThirdParty.MES.Unit.Dto
{
    /// <summary>
    /// 从 T_BD_UNIT / T_BD_UNIT_L 读取的计量单位数据。
    /// </summary>
    internal sealed class MesUnitDbRow
    {
        public string UnitId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Precision { get; set; }
        public string RoundType { get; set; }
    }
}
