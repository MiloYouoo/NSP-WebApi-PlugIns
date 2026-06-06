using Kingdee.BOS;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace NSP.Robin.WebApi.ThirdParty.MES.Unit.SchedulePlugIn
{
    /// <summary>
    /// 执行计划：每日同步今日有修改的已审核计量单位到 MES（接口支持覆盖）。
    /// </summary>
    [HotUpdate]
    [Description("执行计划：计量单位每日同步MES（今日有修改）")]
    public class MesUnitDailySyncSchedule : IScheduleService
    {
        public void Run(Context ctx, Schedule schedule)
        {
            IList<string> unitIds = MesUnitSyncStore.ListTodayModifiedAuditedUnitIds(ctx);
            if (unitIds == null || unitIds.Count == 0)
            {
                return;
            }

            int successCount = 0;
            var errors = new List<string>();

            foreach (string unitId in unitIds)
            {
                try
                {
                    // 执行计划按修改时间重推，不因 F_NSP_MES 已勾选而跳过
                    MesUnitSyncExecutor.SyncUnit(ctx, unitId, skipIfSynced: false);
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add("FUNITID=" + unitId + "：" + ex.Message);
                }
            }

            if (errors.Count > 0)
            {
                var message = new StringBuilder();
                message.AppendFormat(
                    "MES计量单位执行计划完成，成功{0}条，失败{1}条。",
                    successCount,
                    errors.Count);
                message.Append(string.Join("；", errors));
                throw new Exception(message.ToString());
            }
        }
    }
}
