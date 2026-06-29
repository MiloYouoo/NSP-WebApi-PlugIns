using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Project.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Project
{
    internal static class MesProjectMapper
    {
        /// <summary>
        /// 仅从操作上下文安全读取主键，不访问实体上可能不存在的业务属性。
        /// </summary>
        public static string GetProjectId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FID", "ProjectId" };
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

        public static MesProjectImportRequest Map(MesProjectDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("研发项目编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("研发项目名称不能为空。");
            }

            string number = row.Number.Trim();
            return new MesProjectImportRequest
            {
                Fields = new MesProjectFields
                {
                    MainField = number,
                    Item = row.Name.Trim(),
                    AbleFlag = MapAbleFlag(row.ForbidStatus)
                },
                ObjectCode = MesProjectApiConfig.ObjectCode,
                Sync = true
            };
        }

        /// <summary>
        /// FForbidStatus：A=未禁用，B=已禁用。未禁用传 true，禁用传 false。
        /// </summary>
        private static bool MapAbleFlag(string forbidStatus)
        {
            if (string.IsNullOrWhiteSpace(forbidStatus))
            {
                return true;
            }

            return !string.Equals(forbidStatus.Trim(), "B", StringComparison.OrdinalIgnoreCase);
        }
    }
}
