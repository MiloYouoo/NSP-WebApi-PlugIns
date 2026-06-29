namespace NSP.Robin.WebApi.ThirdParty.MES.Department.Dto
{
    /// <summary>金蝶部门库表行。</summary>
    internal sealed class MesDepartmentDbRow
    {
        public string DeptId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ParentId { get; set; }
        public string ParentNumber { get; set; }
    }
}
