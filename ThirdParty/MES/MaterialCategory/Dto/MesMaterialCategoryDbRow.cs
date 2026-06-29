namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory.Dto
{
    /// <summary>
    /// 从 T_BD_MATERIALGROUP / T_BD_MATERIALGROUP_L 读取的分组数据。
    /// </summary>
    internal sealed class MesMaterialCategoryDbRow
    {
        public string GroupId { get; set; }
        public long ParentId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
    }
}
