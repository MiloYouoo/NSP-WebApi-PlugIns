using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.User.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.User
{
    /// <summary>
    /// 员工用户同步 MES 的共用执行逻辑（执行计划调用）。
    /// </summary>
    internal static class MesUserSyncExecutor
    {
        private static readonly MesUserClient UserClient = new MesUserClient();

        public static void SyncUser(Context ctx, string empId)
        {
            ValidateEmpId(empId);

            if (!MesUserSyncStore.IsAudited(ctx, empId))
            {
                throw new InvalidOperationException("员工未审核，FID=" + empId);
            }

            MesUserDbRow row = MesUserSyncStore.LoadMesData(ctx, empId);
            MesUserImportRequest request = MesUserMapper.Map(row);
            UserClient.Import(request);
        }

        private static void ValidateEmpId(string empId)
        {
            if (string.IsNullOrWhiteSpace(empId) || !Regex.IsMatch(empId, @"^\d+$"))
            {
                throw new InvalidOperationException("员工内码无效：" + empId);
            }
        }
    }
}
