using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory
{
    internal static class MesMaterialCategoryMapper
    {
        private const int MaxMesLevels = 3;

        /// <summary>
        /// 仅从操作上下文安全读取主键，不访问分组上可能不存在的业务属性。
        /// </summary>
        public static string GetGroupId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FID", "GroupId" };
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

        public static MesMaterialCategoryImportRequest Map(IList<MesMaterialCategoryDbRow> chain)
        {
            if (chain == null || chain.Count == 0)
            {
                throw new ArgumentException("物料分组链路为空。", nameof(chain));
            }

            if (chain.Count > MaxMesLevels)
            {
                throw new InvalidOperationException(
                    "物料分组层级超过 " + MaxMesLevels + " 级，无法同步 MES。");
            }

            return new MesMaterialCategoryImportRequest
            {
                CategoryCode = GetLevelCode(chain, 0),
                CategoryName = GetLevelName(chain, 0),
                SecondCategoryCode = GetLevelCode(chain, 1),
                SecondCategoryName = GetLevelName(chain, 1),
                ThirdCategoryCode = GetLevelCode(chain, 2),
                ThirdCategoryName = GetLevelName(chain, 2)
            };
        }

        private static string GetLevelCode(IList<MesMaterialCategoryDbRow> chain, int index)
        {
            if (index >= chain.Count)
            {
                return string.Empty;
            }

            MesMaterialCategoryDbRow row = chain[index];
            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("物料分组编码不能为空，FID=" + row.GroupId);
            }

            return row.Number.Trim();
        }

        private static string GetLevelName(IList<MesMaterialCategoryDbRow> chain, int index)
        {
            if (index >= chain.Count)
            {
                return string.Empty;
            }

            MesMaterialCategoryDbRow row = chain[index];
            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("物料分组名称不能为空，FID=" + row.GroupId);
            }

            return row.Name.Trim();
        }
    }
}
