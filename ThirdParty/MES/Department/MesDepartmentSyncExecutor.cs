using Kingdee.BOS;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Department
{
    /// <summary>
    /// 部门同步 MES 的共用执行逻辑（按钮操作与审核操作共用）。
    /// </summary>
    internal static class MesDepartmentSyncExecutor
    {
        private static readonly MesDepartmentClient DepartmentClient = new MesDepartmentClient();

        /// <summary>
        /// 同步部门至 MES。未勾选 F_NSP_MES 时走创建接口；已勾选时走修改接口。
        /// 手动同步与审核行为一致。
        /// </summary>
        public static void SyncDepartment(Context ctx, string deptId)
        {
            ValidateDeptId(deptId);

            if (!MesDepartmentSyncStore.IsAudited(ctx, deptId))
            {
                throw new InvalidOperationException("部门未审核，FDEPTID=" + deptId);
            }

            var row = MesDepartmentSyncStore.LoadMesData(ctx, deptId);
            bool isUpdate = MesDepartmentSyncStore.IsSynced(ctx, deptId);
            if (isUpdate)
            {
                DepartmentClient.Update(MesDepartmentMapper.MapUpdate(row));
            }
            else
            {
                DepartmentClient.Create(MesDepartmentMapper.MapCreate(row));
            }

            MesDepartmentSyncStore.MarkSynced(ctx, deptId);
        }

        private static void ValidateDeptId(string deptId)
        {
            if (string.IsNullOrWhiteSpace(deptId) || !Regex.IsMatch(deptId, @"^\d+$"))
            {
                throw new InvalidOperationException("部门内码无效：" + deptId);
            }
        }
    }
}
