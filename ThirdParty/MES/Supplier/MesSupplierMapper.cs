using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Supplier.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Supplier
{
    internal static class MesSupplierMapper
    {
        /// <summary>
        /// 仅从操作上下文安全读取主键，不访问 SUPPLIER 上可能不存在的业务属性。
        /// </summary>
        public static string GetSupplierId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FSUPPLIERID", "SupplierId" };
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

        public static MesSupplierImportRequest Map(MesSupplierDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("供应商编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("供应商名称不能为空。");
            }

            return new MesSupplierImportRequest
            {
                Code = row.Number.Trim(),
                Name = row.Name.Trim(),
                Remark = row.Description?.Trim() ?? string.Empty
            };
        }
    }
}
