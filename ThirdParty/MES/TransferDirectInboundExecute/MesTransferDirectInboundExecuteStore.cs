using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirect;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute
{
    internal static class MesTransferDirectInboundExecuteStore
    {
        public static MesTransferDirectInboundExecuteDbRow Load(Context ctx, string billId)
        {
            ValidateBillId(billId);
            DynamicObject head = LoadHead(ctx, billId);
            IList<MesTransferDirectInboundExecuteEntryDbRow> entries = LoadEntries(
                ctx,
                billId,
                out string srcWarehouse,
                out string destWarehouse);
            if (entries == null || entries.Count == 0)
            {
                throw new InvalidOperationException("未找到直接调拨单明细，FID=" + billId);
            }

            return new MesTransferDirectInboundExecuteDbRow
            {
                BillId = ReadString(head, "BillId"),
                BillNo = ReadString(head, "BillNo"),
                SrcWarehouseCode = srcWarehouse,
                DestWarehouseCode = destWarehouse,
                Remark = ReadString(head, "Remark"),
                Entries = entries
            };
        }

        public static void SaveMesReturn(Context ctx, string billId, string entryId, string text)
        {
            ValidateBillId(billId);
            if (string.IsNullOrWhiteSpace(entryId) || !Regex.IsMatch(entryId, @"^\d+$"))
            {
                return;
            }

            string value = text ?? string.Empty;
            if (value.Length > MesTransferDirectInboundExecuteApiConfig.MesReturnMaxLength)
            {
                value = value.Substring(0, MesTransferDirectInboundExecuteApiConfig.MesReturnMaxLength);
            }

            string sql = string.Format(
                "UPDATE {0} SET {1} = N'{2}' WHERE FID = {3} AND FENTRYID = {4}",
                MesTransferDirectFormConfig.EntryTable,
                MesTransferDirectInboundExecuteApiConfig.MesReturnField,
                EscapeSqlLiteral(value),
                billId,
                entryId);
            DBUtils.Execute(ctx, sql);
        }

        /// <summary>
        /// 仅列出明细 F_NSP_MesReturn 含失败标记的行；空值历史数据不返回。
        /// 同时按调出仓 MES_ERP、调入仓 WDT 过滤。
        /// </summary>
        public static IList<MesTransferDirectInboundExecuteFailedEntryKey> ListFailedEntryKeys(Context ctx)
        {
            string entryTable = MesTransferDirectFormConfig.EntryTable;
            string mesReturnField = MesTransferDirectInboundExecuteApiConfig.MesReturnField;
            string systemField = MesWarehouseApiConfig.ManagementSystemField;
            string srcSystem = MesTransferDirectInboundExecuteApiConfig.ManagementSystemMesErp;
            string destSystem = MesTransferDirectInboundExecuteApiConfig.ManagementSystemWdt;
            string failedMarker = MesTransferDirectInboundExecuteApiConfig.MesReturnFailedMarker;
            string[] sqlVariants =
            {
                BuildFailedEntrySql(entryTable, mesReturnField, systemField, "FSRCSTOCKID", "FDESTSTOCKID", srcSystem, destSystem, failedMarker),
                BuildFailedEntrySql(entryTable, mesReturnField, systemField, "FSTOCKOUTID", "FSTOCKINID", srcSystem, destSystem, failedMarker),
                BuildFailedEntrySql(entryTable, mesReturnField, systemField, "FSTOCKOUTID", "FSTOCKID", srcSystem, destSystem, failedMarker)
            };

            Exception lastError = null;
            foreach (string sql in sqlVariants)
            {
                try
                {
                    DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                    return MapFailedEntryKeys(rows);
                }
                catch (Exception ex)
                {
                    lastError = ex;
                }
            }

            if (lastError != null)
            {
                throw new InvalidOperationException(
                    "读取直接调拨单失败明细失败：" + lastError.Message,
                    lastError);
            }

            return new List<MesTransferDirectInboundExecuteFailedEntryKey>();
        }

        private static string BuildFailedEntrySql(
            string entryTable,
            string mesReturnField,
            string systemField,
            string srcStockField,
            string destStockField,
            string srcSystem,
            string destSystem,
            string failedMarker)
        {
            return string.Format(
                "SELECT E.FID AS BillId, E.FENTRYID AS EntryId " +
                "FROM {0} E " +
                "INNER JOIN T_BD_STOCK SRC ON SRC.FSTOCKID = E.{1} " +
                "INNER JOIN T_BD_STOCK DEST ON DEST.FSTOCKID = E.{2} " +
                "WHERE CHARINDEX(N'{3}', ISNULL(CONVERT(NVARCHAR({4}), E.{5}), N'')) > 0 " +
                "AND ISNULL(CONVERT(VARCHAR(50), SRC.{6}), '') = N'{7}' " +
                "AND ISNULL(CONVERT(VARCHAR(50), DEST.{6}), '') = N'{8}' " +
                "AND ISNULL(E.{9}, 0) > 0 " +
                "ORDER BY E.FID, E.FSEQ, E.FENTRYID",
                entryTable,
                srcStockField,
                destStockField,
                EscapeSqlLiteral(failedMarker),
                MesTransferDirectInboundExecuteApiConfig.MesReturnMaxLength,
                mesReturnField,
                systemField,
                EscapeSqlLiteral(srcSystem),
                EscapeSqlLiteral(destSystem),
                MesTransferDirectInboundExecuteApiConfig.VarianceQtyField);
        }

        private static IList<MesTransferDirectInboundExecuteFailedEntryKey> MapFailedEntryKeys(
            DynamicObjectCollection rows)
        {
            var result = new List<MesTransferDirectInboundExecuteFailedEntryKey>();
            if (rows == null || rows.Count == 0)
            {
                return result;
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (DynamicObject row in rows)
            {
                string billId = ReadString(row, "BillId");
                string entryId = ReadString(row, "EntryId");
                if (string.IsNullOrWhiteSpace(billId) ||
                    string.IsNullOrWhiteSpace(entryId) ||
                    !Regex.IsMatch(billId, @"^\d+$") ||
                    !Regex.IsMatch(entryId, @"^\d+$"))
                {
                    continue;
                }

                string key = billId + "|" + entryId;
                if (!seen.Add(key))
                {
                    continue;
                }

                result.Add(new MesTransferDirectInboundExecuteFailedEntryKey
                {
                    BillId = billId,
                    EntryId = entryId
                });
            }

            return result;
        }

        private static DynamicObject LoadHead(Context ctx, string billId)
        {
            string sql = string.Format(
                "SELECT FID AS BillId, FBILLNO AS BillNo, ISNULL(FNOTE, '') AS Remark " +
                "FROM {0} WHERE FID = {1}",
                MesTransferDirectFormConfig.HeadTable,
                billId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到直接调拨单表头，FID=" + billId);
            }

            return rows[0];
        }

        private static IList<MesTransferDirectInboundExecuteEntryDbRow> LoadEntries(
            Context ctx,
            string billId,
            out string srcWarehouseCode,
            out string destWarehouseCode)
        {
            srcWarehouseCode = string.Empty;
            destWarehouseCode = string.Empty;
            DynamicObjectCollection rows = TryLoadEntryRows(ctx, billId);
            if (rows == null || rows.Count == 0)
            {
                return new List<MesTransferDirectInboundExecuteEntryDbRow>();
            }

            var entries = new List<MesTransferDirectInboundExecuteEntryDbRow>();
            foreach (DynamicObject row in rows)
            {
                string entryId = ReadString(row, "EntryId");
                string srcCode = LoadStockNumber(ctx, ReadString(row, "SrcStockId"));
                string destCode = LoadStockNumber(ctx, ReadString(row, "DestStockId"));
                if (string.IsNullOrWhiteSpace(srcWarehouseCode) && !string.IsNullOrWhiteSpace(srcCode))
                {
                    srcWarehouseCode = srcCode;
                }

                if (string.IsNullOrWhiteSpace(destWarehouseCode) && !string.IsNullOrWhiteSpace(destCode))
                {
                    destWarehouseCode = destCode;
                }

                entries.Add(new MesTransferDirectInboundExecuteEntryDbRow
                {
                    EntryId = entryId,
                    LineNo = ReadString(row, "EntrySeq"),
                    MaterialCode = LoadMaterialNumber(ctx, ReadString(row, "MaterialId")),
                    UnitCode = LoadUnitNumber(ctx, ReadString(row, "UnitId")),
                    Qty = ReadDecimal(row, "Qty"),
                    BatchNo = LoadEntryBatchNo(ctx, billId, entryId),
                    ProduceDate = ReadDate(row, "ProduceDate"),
                    ExpiryDate = ReadDate(row, "ExpiryDate"),
                    ShortageStorageLocationCode = ReadShortage(ctx, billId, entryId, row),
                    Remark = string.Empty
                });
            }

            return entries;
        }

        private static DynamicObjectCollection TryLoadEntryRows(Context ctx, string billId)
        {
            string entryTable = MesTransferDirectFormConfig.EntryTable;
            string produceDateField = MesTransferDirectFormConfig.DbProduceDateField;
            string expiryDateField = MesTransferDirectFormConfig.DbExpiryDateField;
            string varianceQtyField = MesTransferDirectInboundExecuteApiConfig.VarianceQtyField;
            string[] sqlVariants =
            {
                string.Format(
                    "SELECT FENTRYID AS EntryId, FSEQ AS EntrySeq, FMATERIALID AS MaterialId, " +
                    "FUNITID AS UnitId, {0} AS Qty, FSRCSTOCKID AS SrcStockId, FDESTSTOCKID AS DestStockId, " +
                    "{1} AS ProduceDate, {2} AS ExpiryDate " +
                    "FROM {3} WHERE FID = {4} ORDER BY FSEQ",
                    varianceQtyField,
                    produceDateField,
                    expiryDateField,
                    entryTable,
                    billId),
                string.Format(
                    "SELECT FENTRYID AS EntryId, FSEQ AS EntrySeq, FMATERIALID AS MaterialId, " +
                    "FUNITID AS UnitId, {0} AS Qty, FSTOCKOUTID AS SrcStockId, FSTOCKINID AS DestStockId, " +
                    "{1} AS ProduceDate, {2} AS ExpiryDate " +
                    "FROM {3} WHERE FID = {4} ORDER BY FSEQ",
                    varianceQtyField,
                    produceDateField,
                    expiryDateField,
                    entryTable,
                    billId),
                string.Format(
                    "SELECT FENTRYID AS EntryId, FSEQ AS EntrySeq, FMATERIALID AS MaterialId, " +
                    "FUNITID AS UnitId, {0} AS Qty, FSTOCKOUTID AS SrcStockId, FSTOCKID AS DestStockId, " +
                    "{1} AS ProduceDate, {2} AS ExpiryDate " +
                    "FROM {3} WHERE FID = {4} ORDER BY FSEQ",
                    varianceQtyField,
                    produceDateField,
                    expiryDateField,
                    entryTable,
                    billId)
            };

            Exception lastError = null;
            foreach (string sql in sqlVariants)
            {
                try
                {
                    DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                    if (rows != null && rows.Count > 0)
                    {
                        return rows;
                    }
                }
                catch (Exception ex)
                {
                    lastError = ex;
                }
            }

            if (lastError != null)
            {
                throw new InvalidOperationException(
                    "读取直接调拨单明细失败，FID=" + billId + "：" + lastError.Message,
                    lastError);
            }

            return null;
        }

        private static string ReadShortage(Context ctx, string billId, string entryId, DynamicObject currentRow)
        {
            try
            {
                string fromRow = ReadString(currentRow, "Shortage");
                if (!string.IsNullOrWhiteSpace(fromRow))
                {
                    return fromRow;
                }
            }
            catch
            {
                // 当前结果集可能不含该列
            }

            if (string.IsNullOrWhiteSpace(entryId))
            {
                return string.Empty;
            }

            try
            {
                string sql = string.Format(
                    "SELECT ISNULL(CONVERT(VARCHAR(200), {0}), '') AS Shortage " +
                    "FROM {1} WHERE FID = {2} AND FENTRYID = {3}",
                    MesTransferDirectInboundExecuteApiConfig.ShortageField,
                    MesTransferDirectFormConfig.EntryTable,
                    billId,
                    entryId);
                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                if (rows != null && rows.Count > 0)
                {
                    return ReadString(rows[0], "Shortage");
                }
            }
            catch
            {
                // 字段不存在时返回空
            }

            return string.Empty;
        }

        private static string LoadEntryBatchNo(Context ctx, string billId, string entryId)
        {
            if (string.IsNullOrWhiteSpace(entryId))
            {
                return string.Empty;
            }

            string entryTable = MesTransferDirectFormConfig.EntryTable;
            string[] sqlVariants =
            {
                string.Format(
                    "SELECT FDESTLOT AS LotId, FLOT AS SrcLotId, ISNULL(FLOT_TEXT, '') AS LotText " +
                    "FROM {0} WHERE FID = {1} AND FENTRYID = {2}",
                    entryTable,
                    billId,
                    entryId),
                string.Format(
                    "SELECT FLOT AS LotId, ISNULL(FLOT_TEXT, '') AS LotText " +
                    "FROM {0} WHERE FID = {1} AND FENTRYID = {2}",
                    entryTable,
                    billId,
                    entryId),
                string.Format(
                    "SELECT ISNULL(FLOT_TEXT, '') AS LotText FROM {0} WHERE FID = {1} AND FENTRYID = {2}",
                    entryTable,
                    billId,
                    entryId)
            };

            foreach (string sql in sqlVariants)
            {
                try
                {
                    DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                    if (rows == null || rows.Count == 0)
                    {
                        continue;
                    }

                    DynamicObject row = rows[0];
                    string destLotId = ReadString(row, "LotId");
                    string batchNo = LoadLotNumber(ctx, destLotId);
                    if (!string.IsNullOrWhiteSpace(batchNo))
                    {
                        return batchNo;
                    }

                    string srcLotId = ReadString(row, "SrcLotId");
                    batchNo = LoadLotNumber(ctx, srcLotId);
                    if (!string.IsNullOrWhiteSpace(batchNo))
                    {
                        return batchNo;
                    }

                    return ReadString(row, "LotText");
                }
                catch
                {
                    // 部分环境批号字段不存在，尝试下一种写法
                }
            }

            return string.Empty;
        }

        private static string LoadMaterialNumber(Context ctx, string materialId)
        {
            return LoadSingleString(ctx, "T_BD_MATERIAL", "FMATERIALID", materialId, "FNUMBER");
        }

        private static string LoadStockNumber(Context ctx, string stockId)
        {
            return LoadSingleString(ctx, "T_BD_STOCK", "FSTOCKID", stockId, "FNUMBER");
        }

        private static string LoadLotNumber(Context ctx, string lotId)
        {
            return LoadSingleString(ctx, "T_BD_LOTMASTER", "FLOTID", lotId, "FNUMBER");
        }

        private static string LoadUnitNumber(Context ctx, string unitId)
        {
            return LoadSingleString(ctx, "T_BD_UNIT", "FUNITID", unitId, "FNUMBER");
        }

        private static string LoadSingleString(
            Context ctx,
            string tableName,
            string keyField,
            string keyValue,
            string resultField)
        {
            if (string.IsNullOrWhiteSpace(keyValue))
            {
                return string.Empty;
            }

            string sql = string.Format(
                "SELECT {0} AS Result FROM {1} WHERE {2} = {3}",
                resultField,
                tableName,
                keyField,
                keyValue);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return string.Empty;
            }

            return ReadString(rows[0], "Result");
        }

        private static void ValidateBillId(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId) || !Regex.IsMatch(billId, @"^\d+$"))
            {
                throw new InvalidOperationException("单据内码无效：" + billId);
            }
        }

        private static string EscapeSqlLiteral(string value)
        {
            return (value ?? string.Empty).Replace("'", "''");
        }

        private static string ReadString(DynamicObject row, string key)
        {
            if (row == null || string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }

            try
            {
                object val = row[key];
                return val?.ToString()?.Trim() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static decimal ReadDecimal(DynamicObject row, string key)
        {
            object val = row[key];
            if (val == null)
            {
                return 0m;
            }

            if (val is decimal decVal)
            {
                return decVal;
            }

            decimal.TryParse(
                val.ToString(),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal result);
            return result;
        }

        private static DateTime? ReadDate(DynamicObject row, string key)
        {
            if (row == null || string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            try
            {
                object val = row[key];
                if (val == null)
                {
                    return null;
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
                return null;
            }

            return null;
        }
    }
}
