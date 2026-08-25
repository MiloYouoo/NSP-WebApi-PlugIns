using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirect;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute
{
    internal static class MesTransferDirectInboundExecuteEntityReader
    {
        private static readonly string[] EntryCollectionKeys =
        {
            MesTransferDirectFormConfig.EntryProperty,
            MesTransferDirectFormConfig.AlternateEntryProperty,
            "BillEntry",
            MesTransferDirectFormConfig.EntryEntityKey,
            "FEntity"
        };

        private static readonly string[] SrcStockKeys =
        {
            "SrcStockId",
            "FSrcStockId",
            "SrcStock",
            "FSrcStock",
            "StockOutId",
            "FStockOutId"
        };

        private static readonly string[] DestStockKeys =
        {
            "DestStockId",
            "FDestStockId",
            "DestStock",
            "FDestStock",
            "StockInId",
            "FStockInId",
            "StockId",
            "FStockId"
        };

        public static bool TryRead(DynamicObject billEntity, out MesTransferDirectInboundExecuteDbRow row)
        {
            row = null;
            if (!HasEntryCollection(billEntity))
            {
                return false;
            }

            try
            {
                row = Read(billEntity);
                return row?.Entries != null && row.Entries.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool HasEntryCollection(DynamicObject billEntity)
        {
            if (billEntity == null)
            {
                return false;
            }

            foreach (string key in EntryCollectionKeys)
            {
                try
                {
                    var collection = billEntity[key] as DynamicObjectCollection;
                    if (collection != null && collection.Count > 0)
                    {
                        return true;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return false;
        }

        public static MesTransferDirectInboundExecuteDbRow Read(DynamicObject billEntity)
        {
            if (billEntity == null)
            {
                throw new InvalidOperationException("单据实体为空。");
            }

            DynamicObjectCollection entries = GetEntryCollection(billEntity);
            if (entries == null || entries.Count == 0)
            {
                throw new InvalidOperationException("单据明细为空，无法同步。");
            }

            var entryRows = new List<MesTransferDirectInboundExecuteEntryDbRow>();
            string srcWarehouse = string.Empty;
            string destWarehouse = string.Empty;
            int lineIndex = 0;
            foreach (DynamicObject entry in entries)
            {
                lineIndex++;
                string lineSrc = ReadBaseNumber(entry, SrcStockKeys);
                string lineDest = ReadBaseNumber(entry, DestStockKeys);
                if (string.IsNullOrWhiteSpace(srcWarehouse) && !string.IsNullOrWhiteSpace(lineSrc))
                {
                    srcWarehouse = lineSrc;
                }

                if (string.IsNullOrWhiteSpace(destWarehouse) && !string.IsNullOrWhiteSpace(lineDest))
                {
                    destWarehouse = lineDest;
                }

                entryRows.Add(new MesTransferDirectInboundExecuteEntryDbRow
                {
                    EntryId = ReadString(entry, "Id", "FEntryID", "FEntryId"),
                    LineNo = ResolveLineNo(ReadString(entry, "Seq", "FSeq"), lineIndex),
                    MaterialCode = ReadBaseNumber(entry, "MaterialId", "MaterialID", "FMaterialId"),
                    UnitCode = ReadUnitCode(entry),
                    Qty = ReadDecimal(
                        entry,
                        MesTransferDirectInboundExecuteApiConfig.VarianceQtyField,
                        "NSP_VarianceQty"),
                    BatchNo = ReadBatchNo(entry),
                    ProduceDate = ReadInboundProduceDate(entry),
                    ExpiryDate = ReadInboundExpiryDate(entry),
                    ShortageStorageLocationCode = ReadString(
                        entry,
                        MesTransferDirectInboundExecuteApiConfig.ShortageField,
                        "NSP_Shortage"),
                    SupplierCode = ReadBaseNumber(entry, "SupplierId", "FSupplierId", "Supplier", "FSupplier"),
                    Remark = ReadString(entry, "EntryNote", "FEntryNote", "Note", "FNote")
                });
            }

            return new MesTransferDirectInboundExecuteDbRow
            {
                BillId = MesTransferDirectInboundExecuteMapper.GetBillId(billEntity),
                BillNo = ReadString(billEntity, "BillNo", "FBillNo"),
                SrcWarehouseCode = srcWarehouse,
                DestWarehouseCode = destWarehouse,
                Remark = ReadString(billEntity, "Note", "FNote", "Description", "Remark"),
                Entries = entryRows
            };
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

        private static string ReadUnitCode(DynamicObject entry)
        {
            string[] keys = { "UnitId", "FUnitId", "UnitID", "FUnitID" };
            foreach (string key in keys)
            {
                try
                {
                    object val = entry[key];
                    if (val is DynamicObject unit)
                    {
                        string number = ReadString(unit, "Number", "FNumber");
                        if (!string.IsNullOrWhiteSpace(number))
                        {
                            return number;
                        }
                    }

                    string textNumber = ReadNumberFromValue(val);
                    if (!string.IsNullOrWhiteSpace(textNumber))
                    {
                        return textNumber;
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
            string destLotNumber = ReadBaseNumber(entry, "DestLot", "FDestLot");
            if (!string.IsNullOrWhiteSpace(destLotNumber))
            {
                return destLotNumber;
            }

            string lotNumber = ReadBaseNumber(entry, "Lot", "FLot");
            if (!string.IsNullOrWhiteSpace(lotNumber))
            {
                return lotNumber;
            }

            return ReadString(entry, "Lot_Text", "FLot_Text", "LotText", "BatchNo", "FBatchNo");
        }

        private static DateTime? ReadInboundProduceDate(DynamicObject entry)
        {
            return ReadDate(
                entry,
                "ProduceDate",
                "FProduceDate",
                "DestProduceDate",
                "FDestProduceDate");
        }

        private static DateTime? ReadInboundExpiryDate(DynamicObject entry)
        {
            return ReadDate(
                entry,
                "ExpiryDate",
                "FExpiryDate",
                "DestExpiryDate",
                "FDestExpiryDate");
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

        private static DateTime? ReadDate(DynamicObject row, params string[] keys)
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

                    if (val is DateTime dateTime && dateTime > DateTime.MinValue)
                    {
                        return dateTime;
                    }

                    if (DateTime.TryParse(val.ToString(), out DateTime parsed) && parsed > DateTime.MinValue)
                    {
                        return parsed;
                    }
                }
                catch
                {
                    // 实体上无此属性时跳过
                }
            }

            return null;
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
    }
}
