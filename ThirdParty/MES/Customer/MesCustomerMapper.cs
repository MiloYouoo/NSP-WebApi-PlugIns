using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Customer.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Customer
{
    internal static class MesCustomerMapper
    {
        /// <summary>
        /// 仅从操作上下文安全读取主键，不访问 CUSTOMER 上可能不存在的业务属性。
        /// </summary>
        public static string GetCustomerId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FCUSTID", "CustomerId" };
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

        public static MesCustomerImportRequest Map(MesCustomerDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("客户编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("客户名称不能为空。");
            }

            return new MesCustomerImportRequest
            {
                Code = row.Number.Trim(),
                Name = row.Name.Trim(),
                OwnerCode = MesCustomerApiConfig.OwnerCode,
                Remark = row.Description?.Trim() ?? string.Empty
            };
        }
    }
}
