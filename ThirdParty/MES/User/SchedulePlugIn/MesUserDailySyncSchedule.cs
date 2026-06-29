using Kingdee.BOS;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace NSP.Robin.WebApi.ThirdParty.MES.User.SchedulePlugIn
{
    /// <summary>
    /// 执行计划：每日同步今日有修改的已审核员工用户到 MES。
    /// </summary>
    [HotUpdate]
    [Description("执行计划：员工用户每日同步MES（今日有修改）")]
    public class MesUserDailySyncSchedule : IScheduleService
    {
        public void Run(Context ctx, Schedule schedule)
        {
            IList<string> empIds = MesUserSyncStore.ListTodayModifiedAuditedEmpIds(ctx);
            if (empIds == null || empIds.Count == 0)
            {
                return;
            }

            int successCount = 0;
            var errors = new List<string>();

            foreach (string empId in empIds)
            {
                try
                {
                    MesUserSyncExecutor.SyncUser(ctx, empId);
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add("FID=" + empId + "：" + ex.Message);
                }
            }

            if (errors.Count > 0)
            {
                var message = new StringBuilder();
                message.AppendFormat(
                    "MES员工用户执行计划完成，成功{0}条，失败{1}条。",
                    successCount,
                    errors.Count);
                message.Append(string.Join("；", errors));
                throw new Exception(message.ToString());
            }
        }
    }
}
