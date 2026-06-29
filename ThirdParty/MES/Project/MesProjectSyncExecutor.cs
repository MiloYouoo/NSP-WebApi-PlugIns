using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.Project.Dto;
using System;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.Project
{
    /// <summary>
    /// 研发项目同步 MES 的共用执行逻辑（按钮操作与审核操作共用）。
    /// </summary>
    internal static class MesProjectSyncExecutor
    {
        private static readonly MesProjectClient ProjectClient = new MesProjectClient();

        public static void SyncProject(Context ctx, string projectId, bool skipIfSynced)
        {
            ValidateProjectId(projectId);

            if (skipIfSynced && MesProjectSyncStore.IsSynced(ctx, projectId))
            {
                return;
            }

            if (!MesProjectSyncStore.IsAudited(ctx, projectId))
            {
                throw new InvalidOperationException("研发项目未审核，FID=" + projectId);
            }

            MesProjectDbRow row = MesProjectSyncStore.LoadMesData(ctx, projectId);
            MesProjectImportRequest request = MesProjectMapper.Map(row);
            ProjectClient.Create(request);
            MesProjectSyncStore.MarkSynced(ctx, projectId);
        }

        private static void ValidateProjectId(string projectId)
        {
            if (string.IsNullOrWhiteSpace(projectId) || !Regex.IsMatch(projectId, @"^\d+$"))
            {
                throw new InvalidOperationException("研发项目内码无效：" + projectId);
            }
        }
    }
}
