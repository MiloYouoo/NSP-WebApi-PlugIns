using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.OutStockApply.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply
{
    /// <summary>
    /// 从出库申请单实体读取 MES 同步所需数据。
    /// </summary>
    internal static class MesOutStockApplyEntityReader
    {
        private static readonly string[] EntryCollectionKeys =
        {
            MesOutStockApplyFormConfig.EntryProperty,
            "BillEntry",
            MesOutStockApplyFormConfig.EntryEntityKey,
            "FEntity"
        };

        public static MesOutStockApplyDbRow ReadApplyRow(DynamicObject billEntity)
        {
            if (billEntity == null)
            {
                throw new InvalidOperationException("单据实体为空。");
            }

            string billId = MesOutStockApplyMapper.GetBillId(billEntity);
            string billNo = ReadString(billEntity, "BillNo", "FBillNo");
            string remark = ReadString(billEntity, "Note", "FNote", "Description", "Remark");
            string headWarehouse = ReadBaseNumber(billEntity, "StockId", "FStockId");

            DynamicObjectCollection entries = GetEntryCollection(billEntity);
            if (entries == null || entries.Count == 0)
            {
                throw new InvalidOperationException("单据明细为空，无法同步。");
            }

            var entryRows = new List<MesOutStockApplyEntryDbRow>();
            string entryWarehouse = string.Empty;
            int lineIndex = 0;
            foreach (DynamicObject entry in entries)
            {
                lineIndex++;
                string lineWarehouse = ReadBaseNumber(entry, "StockId", "FStockId");
                if (string.IsNullOrWhiteSpace(entryWarehouse) && !string.IsNullOrWhiteSpace(lineWarehouse))
                {
                    entryWarehouse = lineWarehouse;
                }

                entryRows.Add(new MesOutStockApplyEntryDbRow
                {
                    EntryId = ReadString(entry, "Id", "FEntryID", "FEntryId"),
                    LineNo = ResolveLineNo(ReadString(entry, "Seq", "FSeq"), lineIndex),
                    MaterialCode = ReadBaseNumber(entry, "MaterialId", "MaterialID", "FMaterialId"),
                    UnitName = ReadUnitName(entry),
                    Qty = ReadDecimal(entry, "Qty", "FQty", "BaseQty", "FBaseQty", "RealQty", "FRealQty"),
                    BatchNo = ReadBatchNo(entry),
                    ProduceDate = ReadDate(entry, "ProduceDate", "FProduceDate"),
                    ExpiryDate = ReadDate(entry, "ExpiryDate", "FExpiryDate"),
                    StockStatusName = ReadBaseName(entry, "StockStatusId", "FStockStatusId", "STOCKSTATUSID"),
                    Remark = ReadString(entry, "EntryNote", "FEntryNote", "Note", "FNote")
                });
            }

            string warehouseCode = FirstNonEmpty(entryWarehouse, headWarehouse);

            if (string.IsNullOrWhiteSpace(billNo))
            {
                throw new InvalidOperationException("单据编号为空，无法同步。");
            }

            if (string.IsNullOrWhiteSpace(warehouseCode))
            {
                throw new InvalidOperationException("仓库编码为空，无法同步。");
            }

            return new MesOutStockApplyDbRow
            {
                BillId = billId,
                BillNo = billNo,
                WarehouseCode = warehouseCode,
                Remark = remark,
                Entries = entryRows
            };
        }

        public static IList<MesInventoryBatchDbRow> ReadBatchRows(DynamicObject billEntity)
        {
            var result = new List<MesInventoryBatchDbRow>();
            if (billEntity == null)
            {
                return result;
            }

            DynamicObjectCollection entries = GetEntryCollection(billEntity);
            if (entries == null || entries.Count == 0)
            {
                return result;
            }

            var dedupe = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DynamicObject entry in entries)
            {
                string materialCode = ReadBaseNumber(entry, "MaterialId", "MaterialID", "FMaterialId");
                string batchNo = ReadBatchNo(entry);
                if (string.IsNullOrWhiteSpace(materialCode) || string.IsNullOrWhiteSpace(batchNo))
                {
                    continue;
                }

                string key = materialCode.Trim() + "|" + batchNo.Trim();
                if (dedupe.Add(key))
                {
                    result.Add(new MesInventoryBatchDbRow
                    {
                        MaterialCode = materialCode.Trim(),
                        BatchNo = batchNo.Trim()
                    });
                }
            }

            return result;
        }

        private static DynamicObjectCollection GetEntryCollection(DynamicObject billEntity)
        {
            foreach (string key in EntryCollectionKeys)
            {
                try
                {
                    var collection = billEntity[key] as DynamicObjectCollection;
                    if (collection != null && collection.Count > 0)
                    {
                        return collection;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return null;
        }

        private static string ReadUnitName(DynamicObject entry)
        {
            string[] keys = { "UnitId", "FUnitId", "UnitID", "FUnitID" };
            foreach (string key in keys)
            {
                try
                {
                    object val = entry[key];
                    if (val is DynamicObject unit)
                    {
                        string name = ReadString(unit, "Name", "FName");
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            return name;
                        }

                        string number = ReadString(unit, "Number", "FNumber");
                        if (!string.IsNullOrWhiteSpace(number))
                        {
                            return number;
                        }
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static string ReadBatchNo(DynamicObject entry)
        {
            string lotNumber = ReadBaseNumber(entry, "Lot", "FLot");
            if (!string.IsNullOrWhiteSpace(lotNumber))
            {
                return lotNumber;
            }

            return ReadString(entry, "Lot_Text", "FLot_Text", "LotText", "BatchNo", "FBatchNo");
        }

        /// <summary>读取基础资料中文名称（如库存状态 Name）。</summary>
        private static string ReadBaseName(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val is DynamicObject dyn)
                    {
                        string name = ReadString(dyn, "Name", "FName");
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            return name.Trim();
                        }
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static string ReadBaseNumber(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    string number = ReadNumberFromValue(val);
                    if (!string.IsNullOrWhiteSpace(number))
                    {
                        return number;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static string ReadString(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                    {
                        return val.ToString().Trim();
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static decimal ReadDecimal(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val == null)
                    {
                        continue;
                    }

                    if (val is decimal decVal)
                    {
                        return decVal;
                    }

                    if (decimal.TryParse(
                        val.ToString(),
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out decimal result))
                    {
                        return result;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return 0m;
        }

        private static string ReadDate(DynamicObject row, params string[] keys)
        {
            foreach (string key in keys)
            {
                try
                {
                    object val = row[key];
                    if (val == null)
                    {
                        continue;
                    }

                    if (val is DateTime dateTime)
                    {
                        return dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    }

                    if (DateTime.TryParse(val.ToString(), out DateTime parsed))
                    {
                        return parsed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return string.Empty;
        }

        private static string ReadNumberFromValue(object val)
        {
            if (val == null)
            {
                return string.Empty;
            }

            if (val is DynamicObject dyn)
            {
                object number = dyn["Number"] ?? dyn["FNumber"];
                return number?.ToString() ?? string.Empty;
            }

            if (val is string text && !string.IsNullOrWhiteSpace(text))
            {
                return text;
            }

            return string.Empty;
        }

        private static string ResolveLineNo(string lineNo, int lineIndex)
        {
            if (!string.IsNullOrWhiteSpace(lineNo))
            {
                return lineNo.Trim();
            }

            return lineIndex.ToString(CultureInfo.InvariantCulture);
        }

        private static string FirstNonEmpty(string first, string second)
        {
            if (!string.IsNullOrWhiteSpace(first))
            {
                return first.Trim();
            }

            return second?.Trim() ?? string.Empty;
        }
    }
}
