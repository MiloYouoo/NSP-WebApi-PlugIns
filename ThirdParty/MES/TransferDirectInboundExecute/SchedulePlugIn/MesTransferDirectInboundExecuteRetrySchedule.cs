using Kingdee.BOS;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using Kingdee.BOS.Util;
using System.ComponentModel;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.SchedulePlugIn
{
    /// <summary>
    /// 执行计划：直接调拨单入库执行失败行重发。
    /// 仅处理明细 F_NSP_MesReturn 含「调用接口失败」的行；字段为空的历史数据不发。
    /// 仓库门槛与审核同步一致：调出仓 MES_ERP、调入仓 WDT。
    /// 建议间隔 5 分钟。
    /// </summary>
    [HotUpdate]
    [Description("执行计划：直接调拨单MES入库执行失败重发（每5分钟）")]
    public class MesTransferDirectInboundExecuteRetrySchedule : IScheduleService
    {
        public void Run(Context ctx, Schedule schedule)
        {
            MesTransferDirectInboundExecuteExecutor.RetryFailedEntries(ctx);
        }
    }
}
