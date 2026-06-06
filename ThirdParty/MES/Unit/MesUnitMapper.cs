using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Unit.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Unit
{
    internal static class MesUnitMapper
    {
        /// <summary>
        /// 仅从操作上下文安全读取主键，不访问 UNIT 上可能不存在的业务属性。
        /// </summary>
        public static string GetUnitId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FUNITID", "UnitId" };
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

        public static MesUnitImportRequest Map(MesUnitDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("计量单位编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("计量单位名称不能为空。");
            }

            int precision = row.Precision;
            if (precision < 0)
            {
                precision = 0;
            }

            if (precision > 10)
            {
                precision = 10;
            }

            return new MesUnitImportRequest
            {
                Code = row.Number.Trim(),
                Name = row.Name.Trim(),
                Remark = row.Description?.Trim() ?? string.Empty,
                PrecisionFigure = precision.ToString(),
                EnablePrecision = precision > 0 ? "是" : "否",
                RoundingRole = MapRoundingRole(row.RoundType)
            };
        }

        private static string MapRoundingRole(string roundType)
        {
            if (string.IsNullOrWhiteSpace(roundType))
            {
                return "四舍五入";
            }

            switch (roundType.Trim())
            {
                case "1":
                    return "四舍五入";
                case "2":
                    return "进位";
                case "3":
                    return "舍位";
                case "4":
                    return "奇进偶舍";
                default:
                    return roundType;
            }
        }
    }
}
