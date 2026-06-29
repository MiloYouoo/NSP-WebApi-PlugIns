using NSP.Robin.WebApi.ThirdParty.MES.User.Dto;
using System;
using System.Linq;

namespace NSP.Robin.WebApi.ThirdParty.MES.User
{
    internal static class MesUserMapper
    {
        public static MesUserImportRequest Map(MesUserDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.StaffNumber))
            {
                throw new InvalidOperationException("员工编码(FStaffNumber)不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("员工名称不能为空。");
            }

            string name = row.Name.Trim();
            string departmentList = string.Empty;
            if (row.DepartmentCodes != null && row.DepartmentCodes.Count > 0)
            {
                departmentList = string.Join(
                    ",",
                    row.DepartmentCodes
                        .Where(code => !string.IsNullOrWhiteSpace(code))
                        .Select(code => code.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase));
            }

            return new MesUserImportRequest
            {
                Code = row.StaffNumber.Trim(),
                DepartmentList = departmentList,
                Desc = string.Empty,
                Email = string.Empty,
                Name = name,
                Password = MesUserApiConfig.DefaultPassword,
                Phone = string.Empty,
                RoleList = string.Empty,
                SuperiorCode = string.Empty,
                Terminal = MesUserApiConfig.DefaultTerminal,
                Username = name
            };
        }
    }
}
