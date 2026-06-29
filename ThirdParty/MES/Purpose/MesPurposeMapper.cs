using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Purpose.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Purpose
{
    internal static class MesPurposeMapper
    {
        /// <summary>
        /// 仅从操作上下文安全读取主键，不访问实体上可能不存在的业务属性。
        /// </summary>
        public static string GetPurposeId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FID", "PurposeId" };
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

        public static MesPurposeImportRequest Map(MesPurposeDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("领料用途编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("领料用途名称不能为空。");
            }

            string number = row.Number.Trim();
            return new MesPurposeImportRequest
            {
                Fields = new MesPurposeFields
                {
                    MainField = number,
                    Purpose = row.Name.Trim(),
                    AbleFlag = MapAbleFlag(row.ForbidStatus)
                },
                ObjectCode = MesPurposeApiConfig.ObjectCode,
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
