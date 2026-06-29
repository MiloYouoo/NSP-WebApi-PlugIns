using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.User.Dto
{
    /// <summary>
    /// 从 T_HR_EMPINFO / T_BD_STAFF 读取的员工用户数据。
    /// </summary>
    internal sealed class MesUserDbRow
    {
        public string EmpId { get; set; }
        public string StaffNumber { get; set; }
        public string Name { get; set; }
        public IList<string> DepartmentCodes { get; set; }
    }
}
