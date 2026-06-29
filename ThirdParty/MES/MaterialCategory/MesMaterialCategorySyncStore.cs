using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory
{
    /// <summary>
    /// 物料分组库表读取。多语言在 _L 表，统一用 SQL 避免反复报错。
    /// </summary>
    internal static class MesMaterialCategorySyncStore
    {
        private const int DefaultLocaleId = 2052;

        /// <summary>自根节点到当前节点加载分组链路（含当前节点）。</summary>
        public static IList<MesMaterialCategoryDbRow> LoadGroupChain(Context ctx, string groupId)
        {
            if (string.IsNullOrWhiteSpace(groupId))
            {
                throw new InvalidOperationException("物料分组内码为空。");
            }

            var chain = new List<MesMaterialCategoryDbRow>();
            string currentId = groupId;
            int depthGuard = 0;

            while (!string.IsNullOrWhiteSpace(currentId))
            {
                if (depthGuard++ > 20)
                {
                    throw new InvalidOperationException("物料分组层级过深，FID=" + groupId);
                }

                MesMaterialCategoryDbRow row = LoadOne(ctx, currentId);
                chain.Insert(0, row);

                if (row.ParentId <= 0)
                {
                    break;
                }

                currentId = row.ParentId.ToString();
            }

            if (chain.Count == 0)
            {
                throw new InvalidOperationException("未找到物料分组数据，FID=" + groupId);
            }

            return chain;
        }

        private static MesMaterialCategoryDbRow LoadOne(Context ctx, string groupId)
        {
            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT G.FID AS MesGroupId, G.FNUMBER AS MesNumber, G.FPARENTID AS MesParentId, " +
                "ISNULL(L.FNAME, '') AS MesName " +
                "FROM T_BD_MATERIALGROUP G " +
                "LEFT JOIN T_BD_MATERIALGROUP_L L ON G.FID = L.FID AND L.FLOCALEID = {0} " +
                "WHERE G.FID = {1}",
                localeId,
                groupId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到物料分组数据，FID=" + groupId);
            }

            DynamicObject row = rows[0];
            return new MesMaterialCategoryDbRow
            {
                GroupId = ReadString(row, "MesGroupId"),
                ParentId = ReadLong(row, "MesParentId"),
                Number = ReadString(row, "MesNumber"),
                Name = ReadString(row, "MesName")
            };
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }

        private static long ReadLong(DynamicObject row, string key)
        {
            object val = row[key];
            if (val == null)
            {
                return 0;
            }

            long.TryParse(val.ToString(), out long result);
            return result;
        }
    }
}
