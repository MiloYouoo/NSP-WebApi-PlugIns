using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse
{
    internal static class MesWarehouseMapper
    {
        private static readonly Dictionary<string, string> StockPropertyToBizType =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "1", "普通仓库" },
                { "2", "车间仓库" }
            };

        public static string GetStockId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FSTOCKID", "StockId" };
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

        /// <summary>
        /// 映射 MES 仓库及自定义属性。非普通/车间仓库返回 false，调用方应跳过且不打勾 F_NSP_MES。
        /// </summary>
        public static bool TryMap(
            MesWarehouseDbRow row,
            out MesWarehouseImportRequest warehouseRequest,
            out MesWarehouseAttrFields attrFields)
        {
            warehouseRequest = null;
            attrFields = null;

            if (row == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("仓库编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("仓库名称不能为空。");
            }

            if (!TryMapBizType(row.StockProperty, out string bizType))
            {
                return false;
            }

            string warehouseCode = row.Number.Trim();
            string warehouseName = row.Name.Trim();

            warehouseRequest = new MesWarehouseImportRequest
            {
                BizType = bizType,
                EnableStorageLocation = MapEnableStorageLocation(row.IsOpenLocation),
                QcCtrlList = string.Empty,
                WarehouseCode = warehouseCode,
                WarehouseName = warehouseName
            };

            attrFields = new MesWarehouseAttrFields
            {
                MainField = warehouseCode,
                WarehouseName = warehouseName,
                Sys = MesWarehouseApiConfig.ManagementSystems
            };

            return true;
        }

        public static MesWarehouseAttrRequest BuildAttrRequest(MesWarehouseAttrFields fields)
        {
            return new MesWarehouseAttrRequest
            {
                Fields = fields,
                ObjectCode = MesWarehouseApiConfig.CustomObjectCode,
                Sync = true
            };
        }

        private static bool TryMapBizType(string stockProperty, out string bizType)
        {
            bizType = null;
            if (string.IsNullOrWhiteSpace(stockProperty))
            {
                return false;
            }

            return StockPropertyToBizType.TryGetValue(stockProperty.Trim(), out bizType);
        }

        private static string MapEnableStorageLocation(string isOpenLocation)
        {
            if (string.IsNullOrWhiteSpace(isOpenLocation))
            {
                return MesWarehouseApiConfig.DefaultEnableStorageLocation;
            }

            string text = isOpenLocation.Trim();
            if (text == "1" || text.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                return "是";
            }

            if (text == "0" || text.Equals("false", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                return "否";
            }

            return MesWarehouseApiConfig.DefaultEnableStorageLocation;
        }
    }
}
