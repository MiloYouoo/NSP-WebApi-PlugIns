using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Material.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.Material
{
    internal static class MesMaterialMapper
    {
        private const string FifoAttrValue = "有效期至";
        private const string FifoEnabledValue = "是";
        private const string EnableFlagValue = "启用";
        private const string ConversionUnitType = "转换单位";
        private const string VirtualMaterialBizType = "虚拟件";
        private const string DefaultBizType = "默认";
        private const string GramUnitCode = "g";
        private const string KgUnitCode = "kg";
        private const string FixedBatchNoRuleCode = "wl";
        private const string InventoryAttrDisplayValue = "生产日期,入厂日期,有效期至";
        private const string InventoryAttrNotNullValue = "生产日期,有效期至";
        private const string InboundWayValue = "规格入库";
        private const string BizRangeDefault = "仓储,采购,销售,自制,质量,投料";
        private const string BizRangePurchased = "仓储,采购,销售,质量,投料";
        private const string PurchasedErpClsId = "1";
        private const string VirtualErpClsId = "5";

        public static string GetMaterialId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FMATERIALID", "MaterialId" };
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

        public static bool IsVirtualMaterial(string erpClsId)
        {
            return string.Equals(erpClsId?.Trim(), VirtualErpClsId, StringComparison.OrdinalIgnoreCase);
        }

        public static MesMaterialImportRequest Map(MesMaterialDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("物料编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("物料名称不能为空。");
            }

            string materialCode = row.Number.Trim();
            string baseUnitNumber = NormalizeUnitNumber(row.BaseUnitNumber);
            string storeUnitNumber = NormalizeUnitNumber(row.StoreUnitNumber);
            if (string.IsNullOrWhiteSpace(storeUnitNumber))
            {
                storeUnitNumber = baseUnitNumber;
            }

            string produceUnitNumber = NormalizeUnitNumber(row.ProduceUnitNumber);
            string produceUnitName = row.ProduceUnitName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(produceUnitNumber))
            {
                produceUnitNumber = baseUnitNumber;
                produceUnitName = row.BaseUnitName?.Trim() ?? string.Empty;
            }

            return new MesMaterialImportRequest
            {
                MaterialCategoryCode = row.CategoryNumber?.Trim() ?? string.Empty,
                MaterialCode = materialCode,
                InboundWay = InboundWayValue,
                MaterialName = row.Name.Trim(),
                Specification = row.Specification?.Trim() ?? string.Empty,
                UnitCode = storeUnitNumber,
                ValidityTime = MapValidityTime(row.ExpPeriod),
                ValidityUnit = MapValidityUnitName(row.ExpUnit),
                BatchManagementEnable = MapBatchManagementEnable(row.IsBatchManage),
                BatchNoRuleCode = MapBatchNoRuleCode(row),
                BizType = MapBizType(row.ErpClsId),
                InventoryAttrDisplay = InventoryAttrDisplayValue,
                InventoryAttrNotNull = InventoryAttrNotNullValue,
                BizRange = MapBizRange(row.ErpClsId),
                DefaultWarehouseCode = row.DefaultStockNumber?.Trim() ?? string.Empty,
                FifoAttr = FifoAttrValue,
                FifoEnabled = FifoEnabledValue,
                ProductionUnitCode = produceUnitNumber,
                FeedUnitName = produceUnitName,
                EnableFlag = EnableFlagValue,
                Items = MapItems(row, materialCode, baseUnitNumber),
                CustomFields = MapCustomFields(row)
            };
        }

        /// <summary>虚拟件（FERPCLSID=5）使用精简 JSON，字段来源与非虚拟件一致。</summary>
        public static MesMaterialVirtualImportRequest MapVirtual(MesMaterialDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.Number))
            {
                throw new InvalidOperationException("物料编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.Name))
            {
                throw new InvalidOperationException("物料名称不能为空。");
            }

            string materialCode = row.Number.Trim();
            string storeUnitNumber = NormalizeUnitNumber(row.StoreUnitNumber);
            string storeUnitName = row.StoreUnitName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(storeUnitNumber))
            {
                storeUnitNumber = NormalizeUnitNumber(row.BaseUnitNumber);
                storeUnitName = row.BaseUnitName?.Trim() ?? string.Empty;
            }

            return new MesMaterialVirtualImportRequest
            {
                MaterialCode = materialCode,
                MaterialName = row.Name.Trim(),
                Remark = row.Description?.Trim() ?? string.Empty,
                Specification = row.Specification?.Trim() ?? string.Empty,
                UnitName = storeUnitName,
                UnitCode = storeUnitNumber,
                BizType = VirtualMaterialBizType,
                EnableFlag = EnableFlagValue,
                MaterialCategory = row.CategoryName?.Trim() ?? string.Empty,
                MaterialCategoryCode = row.CategoryNumber?.Trim() ?? string.Empty,
                CustomFields = MapCustomFields(row)
            };
        }

        private static IList<MesMaterialCustomFieldItem> MapCustomFields(MesMaterialDbRow row)
        {
            string ownerType = NormalizeConsignorType(row.ConsignorType);
            string ownerCode = ResolveOwnerCode(ownerType, row);

            if (string.IsNullOrWhiteSpace(ownerType) && string.IsNullOrWhiteSpace(ownerCode))
            {
                ownerType = MesMaterialCustomFieldCodes.ConsignorOwnerOrg;
                ownerCode = MesMaterialCustomFieldCodes.OwnerOrgCode;
            }

            var fields = new List<MesMaterialCustomFieldItem>
            {
                new MesMaterialCustomFieldItem
                {
                    FieldCode = MesMaterialCustomFieldCodes.OwnerType,
                    FieldValue = ownerType
                },
                new MesMaterialCustomFieldItem
                {
                    FieldCode = MesMaterialCustomFieldCodes.OwnerCode,
                    FieldValue = ownerCode
                },
                new MesMaterialCustomFieldItem
                {
                    FieldCode = MesMaterialCustomFieldCodes.MaterialCategoryBatchCode,
                    FieldValue = row.MaterialCategoryBatchCode?.Trim() ?? string.Empty
                }
            };

            string attachmentLink = row.AttachmentLink?.Trim();
            if (!string.IsNullOrWhiteSpace(attachmentLink))
            {
                fields.Add(new MesMaterialCustomFieldItem
                {
                    FieldCode = MesMaterialCustomFieldCodes.AttachmentLink,
                    FieldValue = attachmentLink
                });
            }

            return fields;
        }

        private static string NormalizeConsignorType(string consignorType)
        {
            if (string.IsNullOrWhiteSpace(consignorType))
            {
                return string.Empty;
            }

            string text = consignorType.Trim();
            if (text.Equals(MesMaterialCustomFieldCodes.ConsignorCustomer, StringComparison.OrdinalIgnoreCase))
            {
                return MesMaterialCustomFieldCodes.ConsignorCustomer;
            }

            if (text.Equals(MesMaterialCustomFieldCodes.ConsignorSupplier, StringComparison.OrdinalIgnoreCase))
            {
                return MesMaterialCustomFieldCodes.ConsignorSupplier;
            }

            if (text.Equals(MesMaterialCustomFieldCodes.ConsignorOwnerOrg, StringComparison.OrdinalIgnoreCase))
            {
                return MesMaterialCustomFieldCodes.ConsignorOwnerOrg;
            }

            return text;
        }

        private static string ResolveOwnerCode(string ownerType, MesMaterialDbRow row)
        {
            if (string.Equals(ownerType, MesMaterialCustomFieldCodes.ConsignorCustomer, StringComparison.OrdinalIgnoreCase))
            {
                return row.CustomerNumber?.Trim() ?? string.Empty;
            }

            if (string.Equals(ownerType, MesMaterialCustomFieldCodes.ConsignorSupplier, StringComparison.OrdinalIgnoreCase))
            {
                return row.SupplierNumber?.Trim() ?? string.Empty;
            }

            if (string.Equals(ownerType, MesMaterialCustomFieldCodes.ConsignorOwnerOrg, StringComparison.OrdinalIgnoreCase))
            {
                return MesMaterialCustomFieldCodes.OwnerOrgCode;
            }

            return string.Empty;
        }

        private static IList<MesMaterialUnitConversionItem> MapItems(
            MesMaterialDbRow row,
            string materialCode,
            string baseUnitNumber)
        {
            string storeUnitNumber = NormalizeUnitNumber(row.StoreUnitNumber);
            if (string.IsNullOrWhiteSpace(storeUnitNumber))
            {
                storeUnitNumber = baseUnitNumber;
            }

            bool isKgBase = IsKgUnit(baseUnitNumber);
            if (!isKgBase &&
                string.Equals(baseUnitNumber, storeUnitNumber, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            decimal minPackQty = row.MinPackQty;

            if (minPackQty <= 0m && !isKgBase)
            {
                return null;
            }

            var items = new List<MesMaterialUnitConversionItem>();
            if (minPackQty <= 0m)
            {
                items.Add(BuildItem(materialCode, "1", "1000", GramUnitCode));
                return items;
            }

            string minPackText = FormatCount(minPackQty);
            if (!isKgBase)
            {
                items.Add(BuildItem(materialCode, "1", minPackText, baseUnitNumber));
                return items;
            }

            bool isKgStore = IsKgUnit(storeUnitNumber);
            if (isKgStore)
            {
                // 基本/库存均为 kg 时，items 不能再传 kg（与外层 unitCode 重复），按克换算
                items.Add(BuildItem(materialCode, "1", FormatCount(minPackQty * 1000m), GramUnitCode));
                return items;
            }

            // 基本单位 kg、库存单位非 kg（如箱）：1 库存单位 = 最小包装量 kg = 最小包装量×1000 g
            items.Add(BuildItem(materialCode, "1", minPackText, KgUnitCode));
            items.Add(BuildItem(materialCode, "1", FormatCount(minPackQty * 1000m), GramUnitCode));
            return items;
        }

        private static MesMaterialUnitConversionItem BuildItem(
            string materialCode,
            string fromUnitCount,
            string toUnitCount,
            string unitCode)
        {
            return new MesMaterialUnitConversionItem
            {
                EnableFlag = FifoEnabledValue,
                MaterialCode = materialCode,
                FromUnitCount = fromUnitCount,
                ToUnitCount = toUnitCount,
                UnitCode = unitCode,
                UnitType = ConversionUnitType
            };
        }

        private static string MapBizType(string erpClsId)
        {
            return string.Equals(erpClsId?.Trim(), VirtualErpClsId, StringComparison.OrdinalIgnoreCase)
                ? VirtualMaterialBizType
                : DefaultBizType;
        }

        /// <summary>虚拟件不传业务范围；外购不含「自制」；其余默认全传。</summary>
        private static string MapBizRange(string erpClsId)
        {
            string clsId = erpClsId?.Trim() ?? string.Empty;
            if (string.Equals(clsId, VirtualErpClsId, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return string.Equals(clsId, PurchasedErpClsId, StringComparison.OrdinalIgnoreCase)
                ? BizRangePurchased
                : BizRangeDefault;
        }

        private static string MapBatchManagementEnable(string isBatchManage)
        {
            if (string.IsNullOrWhiteSpace(isBatchManage))
            {
                return "否";
            }

            string text = isBatchManage.Trim();
            if (text == "1" || text.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                return "是";
            }

            return "否";
        }

        /// <summary>启用批号管理且物料在批次对照表中时传 wl；否则不传该字段。</summary>
        private static string MapBatchNoRuleCode(MesMaterialDbRow row)
        {
            if (row == null || !IsBatchManageEnabled(row.IsBatchManage))
            {
                return null;
            }

            return row.IsInMaterialCategoryBatchMapping ? FixedBatchNoRuleCode : null;
        }

        private static bool IsBatchManageEnabled(string isBatchManage)
        {
            return MapBatchManagementEnable(isBatchManage) == "是";
        }

        private static string MapValidityTime(string expPeriod)
        {
            if (string.IsNullOrWhiteSpace(expPeriod))
            {
                return string.Empty;
            }

            string text = expPeriod.Trim();
            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value) ||
                decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out value))
            {
                if (value <= 0m)
                {
                    return string.Empty;
                }

                return ((long)decimal.Truncate(value)).ToString(CultureInfo.InvariantCulture);
            }

            int dotIndex = text.IndexOf('.');
            if (dotIndex > 0)
            {
                text = text.Substring(0, dotIndex);
            }

            return text;
        }

        private static string MapValidityUnitName(string expUnit)
        {
            if (string.IsNullOrWhiteSpace(expUnit))
            {
                return string.Empty;
            }

            switch (expUnit.Trim().ToUpperInvariant())
            {
                case "Y":
                    return "年";
                case "M":
                    return "月";
                case "D":
                    return "日";
                default:
                    return expUnit.Trim();
            }
        }

        private static bool IsKgUnit(string unitNumber)
        {
            string unit = NormalizeUnitNumber(unitNumber)?.ToLowerInvariant() ?? string.Empty;
            return unit == KgUnitCode || unit == "千克";
        }

        private static string NormalizeUnitNumber(string unitNumber)
        {
            return string.IsNullOrWhiteSpace(unitNumber) ? string.Empty : unitNumber.Trim();
        }

        private static string FormatCount(decimal value)
        {
            if (value == decimal.Truncate(value))
            {
                return ((long)value).ToString(CultureInfo.InvariantCulture);
            }

            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }
    }
}
