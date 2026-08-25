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
        /// 映射 MES 仓库创建及自定义属性。非普通/车间仓库返回 false，调用方应跳过且不打勾 F_NSP_MES。
        /// </summary>
        public static bool TryMap(
            MesWarehouseDbRow row,
            out MesWarehouseImportRequest warehouseRequest,
            out MesWarehouseAttrFields attrFields)
        {
            warehouseRequest = null;
            attrFields = null;

            if (!TryPrepareRow(row, out string warehouseCode, out string warehouseName, out string bizType))
            {
                return false;
            }

            warehouseRequest = MapImport(row, warehouseCode, warehouseName, bizType);
            attrFields = MapAttrFields(row, warehouseCode, warehouseName);
            return true;
        }

        public static MesWarehouseUpdateRequest MapUpdate(MesWarehouseDbRow row)
        {
            if (!TryPrepareRow(row, out string warehouseCode, out string warehouseName, out string bizType))
            {
                throw new InvalidOperationException("仓库类型不支持同步 MES。");
            }

            return new MesWarehouseUpdateRequest
            {
                BizType = bizType,
                Remark = string.Empty,
                WarehouseCode = warehouseCode,
                WarehouseName = warehouseName
            };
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

        public static MesWarehouseAttrUpdateRequest BuildAttrUpdateRequest(
            MesWarehouseAttrFields fields,
            string instanceId)
        {
            return new MesWarehouseAttrUpdateRequest
            {
                InstanceId = instanceId,
                Fields = fields,
                ObjectCode = MesWarehouseApiConfig.CustomObjectCode,
                Sync = true
            };
        }

        public static MesWarehouseCustomObjectListRequest BuildCustomObjectListRequest(string warehouseCode)
        {
            return new MesWarehouseCustomObjectListRequest
            {
                ObjectCode = MesWarehouseApiConfig.CustomObjectCode,
                SingleTextCondition = new List<MesWarehouseCustomObjectTextCondition>
                {
                    new MesWarehouseCustomObjectTextCondition
                    {
                        FieldCode = MesWarehouseApiConfig.CustomObjectMainFieldCode,
                        FieldValues = new List<string> { warehouseCode.Trim() },
                        TextConditionType = MesWarehouseApiConfig.CustomObjectTextConditionTypeEquals
                    }
                }
            };
        }

        private static MesWarehouseImportRequest MapImport(
            MesWarehouseDbRow row,
            string warehouseCode,
            string warehouseName,
            string bizType)
        {
            return new MesWarehouseImportRequest
            {
                BizType = bizType,
                EnableStorageLocation = MapEnableStorageLocation(row),
                QcCtrlList = string.Empty,
                WarehouseCode = warehouseCode,
                WarehouseName = warehouseName
            };
        }

        private static MesWarehouseAttrFields MapAttrFields(
            MesWarehouseDbRow row,
            string warehouseCode,
            string warehouseName)
        {
            return new MesWarehouseAttrFields
            {
                MainField = warehouseCode,
                WarehouseName = warehouseName,
                Sys = MapManagementSystems(row?.ManagementSystem)
            };
        }

        private static bool TryPrepareRow(
            MesWarehouseDbRow row,
            out string warehouseCode,
            out string warehouseName,
            out string bizType)
        {
            warehouseCode = null;
            warehouseName = null;
            bizType = null;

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

            if (!TryMapBizType(row.StockProperty, out bizType))
            {
                return false;
            }

            warehouseCode = row.Number.Trim();
            warehouseName = row.Name.Trim();
            return true;
        }

        private static string[] MapManagementSystems(string managementSystem)
        {
            if (string.IsNullOrWhiteSpace(managementSystem))
            {
                return new[] { MesWarehouseApiConfig.ManagementSystemMes };
            }

            string value = managementSystem.Trim();
            if (value.Equals(MesWarehouseApiConfig.ManagementSystemMesErp, StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    MesWarehouseApiConfig.ManagementSystemErp,
                    MesWarehouseApiConfig.ManagementSystemMes
                };
            }

            if (value.Equals(MesWarehouseApiConfig.ManagementSystemErp, StringComparison.OrdinalIgnoreCase))
            {
                return new[] { MesWarehouseApiConfig.ManagementSystemErp };
            }

            if (value.Equals(MesWarehouseApiConfig.ManagementSystemMes, StringComparison.OrdinalIgnoreCase))
            {
                return new[] { MesWarehouseApiConfig.ManagementSystemMes };
            }

            if (value.Equals(MesWarehouseApiConfig.ManagementSystemWms, StringComparison.OrdinalIgnoreCase))
            {
                return new[] { MesWarehouseApiConfig.ManagementSystemWms };
            }

            return new[] { value };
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

        private static string MapEnableStorageLocation(MesWarehouseDbRow row)
        {
            if (IsWmsManagementSystem(row?.ManagementSystem))
            {
                return MesWarehouseApiConfig.DisabledEnableStorageLocation;
            }

            return MapEnableStorageLocationFromStock(row?.IsOpenLocation);
        }

        private static bool IsWmsManagementSystem(string managementSystem)
        {
            return string.Equals(
                managementSystem?.Trim(),
                MesWarehouseApiConfig.ManagementSystemWms,
                StringComparison.OrdinalIgnoreCase);
        }

        private static string MapEnableStorageLocationFromStock(string isOpenLocation)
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
