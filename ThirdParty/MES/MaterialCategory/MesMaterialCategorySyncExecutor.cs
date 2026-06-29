using Kingdee.BOS;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory.Dto;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory
{
    /// <summary>物料分组同步 MES 的共用执行逻辑（保存时触发）。</summary>
    internal static class MesMaterialCategorySyncExecutor
    {
        private static readonly MesMaterialCategoryClient CategoryClient = new MesMaterialCategoryClient();

        public static void SyncGroup(Context ctx, string groupId)
        {
            ValidateGroupId(groupId);

            IList<MesMaterialCategoryDbRow> chain = MesMaterialCategorySyncStore.LoadGroupChain(ctx, groupId);
            MesMaterialCategoryImportRequest request = MesMaterialCategoryMapper.Map(chain);
            CategoryClient.Import(request);
        }

        private static void ValidateGroupId(string groupId)
        {
            if (string.IsNullOrWhiteSpace(groupId) || !Regex.IsMatch(groupId, @"^\d+$"))
            {
                throw new InvalidOperationException("物料分组内码无效：" + groupId);
            }
        }
    }
}
