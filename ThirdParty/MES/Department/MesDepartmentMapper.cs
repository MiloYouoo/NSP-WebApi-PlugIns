using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Department.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Department
{
    internal static class MesDepartmentMapper
    {
        /// <summary>
        /// 仅从操作上下文安全读取主键，不访问 DEPARTMENT 上可能不存在的业务属性。
        /// </summary>
        public static string GetDeptId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FDEPTID", "DeptId" };
            foreach (string key in keys)
            {
                try
                {
                    object val = entity[key];
                    if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                    {
                        return val.ToString();
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        public static MesDepartmentCreateRequest MapCreate(MesDepartmentDbRow row)
        {
            ValidateRow(row);

            return new MesDepartmentCreateRequest
            {
                Code = row.Number.Trim(),
                Name = row.Name.Trim(),
                Desc = row.Description?.Trim() ?? string.Empty,
                ParentDeptCode = MapParentDeptCode(row)
            };
        }

        public static MesDepartmentUpdateRequest MapUpdate(MesDepartmentDbRow row)
        {
            ValidateRow(row);

            string deptCode = row.Number.Trim();
            return new MesDepartmentUpdateRequest
            {
                Desc = row.Description?.Trim() ?? string.Empty,
                Name = row.Name.Trim(),
                NewDepartmentCode = deptCode,
                OldDepartmentCode = deptCode,
                OwnerCode = string.Empty,
                ParentDeptCode = MapParentDeptCode(row)
            };
        }

        private static void ValidateRow(MesDepartmentDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("部门编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("部门名称不能为空。");
            }
        }

        private static string MapParentDeptCode(MesDepartmentDbRow row)
        {
            if (!HasParentDepartment(row.ParentId))
            {
                return MesDepartmentApiConfig.TopDepartmentCode;
            }

            if (string.IsNullOrWhiteSpace(row.ParentNumber))
            {
                throw new InvalidOperationException(
                    "上级部门内码为 " + row.ParentId + "，但未找到对应编码。");
            }

            return row.ParentNumber.Trim();
        }

        private static bool HasParentDepartment(string parentId)
        {
            if (string.IsNullOrWhiteSpace(parentId))
            {
                return false;
            }

            string text = parentId.Trim();
            return text != "0";
        }
    }
}
