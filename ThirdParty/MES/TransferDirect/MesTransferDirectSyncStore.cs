using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirect.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirect
{
    internal static class MesTransferDirectSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";

        public static MesTransferDirectDbRow Load(Context ctx, string billId)
        {
            ValidateBillId(billId);
            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            DynamicObject head = LoadHead(ctx, billId);
            string srcWarehouse;
            string destWarehouse;
            IList<MesTransferDirectEntryDbRow> entries = LoadEntries(
                ctx,
                billId,
                localeId,
                out srcWarehouse,
                out destWarehouse);
            if (entries == null || entries.Count == 0)
            {
                throw new InvalidOperationException("未找到直接调拨单明细，FID=" + billId);
            }

            return new MesTransferDirectDbRow
            {
                BillId = ReadString(head, "BillId"),
                BillNo = ReadString(head, "BillNo"),
                SrcWarehouseCode = srcWarehouse,
                DestWarehouseCode = destWarehouse,
                Remark = ReadString(head, "Remark"),
                Entries = entries
            };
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

        private static IList<MesTransferDirectEntryDbRow> LoadEntries(
            Context ctx,
            string billId,
            int localeId,
            out string srcWarehouseCode,
            out string destWarehouseCode)
        {
            srcWarehouseCode = string.Empty;
            destWarehouseCode = string.Empty;
            DynamicObjectCollection rows = TryLoadEntryRows(ctx, billId);
            if (rows == null || rows.Count == 0)
            {
                return new List<MesTransferDirectEntryDbRow>();
            }

            var entries = new List<MesTransferDirectEntryDbRow>();
            foreach (DynamicObject row in rows)
            {
                string entryId = ReadString(row, "EntryId");
                string materialId = ReadString(row, "MaterialId");
                string unitId = ReadString(row, "UnitId");
                string srcStockId = ReadString(row, "SrcStockId");
                string destStockId = ReadString(row, "DestStockId");
                string srcCode = LoadStockNumber(ctx, srcStockId);
                string destCode = LoadStockNumber(ctx, destStockId);
                if (string.IsNullOrWhiteSpace(srcWarehouseCode) && !string.IsNullOrWhiteSpace(srcCode))
                {
                    srcWarehouseCode = srcCode;
                }

                if (string.IsNullOrWhiteSpace(destWarehouseCode) && !string.IsNullOrWhiteSpace(destCode))
                {
                    destWarehouseCode = destCode;
                }

                LoadEntryDates(ctx, billId, entryId, out string produceDate, out string expiryDate);
                string destStockStatusName = LoadDestStockStatusName(ctx, billId, entryId, localeId);

                entries.Add(new MesTransferDirectEntryDbRow
                {
                    EntryId = entryId,
                    LineNo = ReadString(row, "EntrySeq"),
                    MaterialCode = LoadMaterialNumber(ctx, materialId),
                    UnitName = LoadUnitName(ctx, unitId, localeId),
                    Qty = ReadDecimal(row, "Qty"),
                    BatchNo = LoadEntryBatchNo(ctx, billId, entryId),
                    ProduceDate = produceDate,
                    ExpiryDate = expiryDate,
                    DestStockStatusName = destStockStatusName,
                    Remark = string.Empty
                });
            }

            return entries;
        }

        public static void EnrichEntryDatesFromDb(
            Context ctx,
            string billId,
            IList<MesTransferDirectEntryDbRow> entries)
        {
            if (entries == null || entries.Count == 0 || string.IsNullOrWhiteSpace(billId))
            {
                return;
            }

            foreach (MesTransferDirectEntryDbRow entry in entries)
            {
                LoadEntryDates(ctx, billId, entry.EntryId, out string produceDate, out string expiryDate);
                if (!string.IsNullOrWhiteSpace(produceDate))
                {
                    entry.ProduceDate = produceDate;
                }

                if (!string.IsNullOrWhiteSpace(expiryDate))
                {
                    entry.ExpiryDate = expiryDate;
                }
            }
        }

        public static string ResolveBillIdByBillNo(Context ctx, string billNo)
        {
            if (string.IsNullOrWhiteSpace(billNo))
            {
                return string.Empty;
            }

            string sql = string.Format(
                "SELECT FID AS Result FROM {0} WHERE FBILLNO = N'{1}'",
                MesTransferDirectFormConfig.HeadTable,
                EscapeSqlLiteral(billNo.Trim()));
            return QuerySingleResult(ctx, sql);
        }

        /// <summary>
        /// 明细 SQL 兜底：主表不含 FLOT（批号可能在拆分表或文本字段）；仓库 ID 列名因版本可能不同。
        /// </summary>
        private static DynamicObjectCollection TryLoadEntryRows(Context ctx, string billId)
        {
            string entryTable = MesTransferDirectFormConfig.EntryTable;
            string[] sqlVariants =
            {
                string.Format(
                    "SELECT FENTRYID AS EntryId, FSEQ AS EntrySeq, FMATERIALID AS MaterialId, " +
                    "FUNITID AS UnitId, FQTY AS Qty, FSRCSTOCKID AS SrcStockId, FDESTSTOCKID AS DestStockId " +
                    "FROM {0} WHERE FID = {1} ORDER BY FSEQ",
                    entryTable,
                    billId),
                string.Format(
                    "SELECT FENTRYID AS EntryId, FSEQ AS EntrySeq, FMATERIALID AS MaterialId, " +
                    "FUNITID AS UnitId, FQTY AS Qty, FSTOCKOUTID AS SrcStockId, FSTOCKINID AS DestStockId " +
                    "FROM {0} WHERE FID = {1} ORDER BY FSEQ",
                    entryTable,
                    billId),
                string.Format(
                    "SELECT FENTRYID AS EntryId, FSEQ AS EntrySeq, FMATERIALID AS MaterialId, " +
                    "FUNITID AS UnitId, FQTY AS Qty, FSTOCKOUTID AS SrcStockId, FSTOCKID AS DestStockId " +
                    "FROM {0} WHERE FID = {1} ORDER BY FSEQ",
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

        /// <summary>
        /// 调入批号优先 FDESTLOT，其次 FLOT，最后 FLOT_TEXT。
        /// </summary>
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

        /// <summary>
        /// Save 批次同步兜底：优先调入批号 FDESTLOT，其次 FLOT，最后 FLOT_TEXT。
        /// </summary>
        public static IList<MesInventoryBatchDbRow> LoadBatchRows(Context ctx, string billId)
        {
            ValidateBillId(billId);
            string entryTable = MesTransferDirectFormConfig.EntryTable;
            string[] sqlVariants =
            {
                string.Format(
                    "SELECT ISNULL(M.FNUMBER, '') AS MaterialCode, " +
                    "ISNULL(DL.FNUMBER, ISNULL(SL.FNUMBER, ISNULL(E.FLOT_TEXT, ''))) AS BatchNo " +
                    "FROM {0} E " +
                    "LEFT JOIN T_BD_MATERIAL M ON E.FMATERIALID = M.FMATERIALID " +
                    "LEFT JOIN T_BD_LOTMASTER DL ON E.FDESTLOT = DL.FLOTID " +
                    "LEFT JOIN T_BD_LOTMASTER SL ON E.FLOT = SL.FLOTID " +
                    "WHERE E.FID = {1}",
                    entryTable,
                    billId),
                string.Format(
                    "SELECT ISNULL(M.FNUMBER, '') AS MaterialCode, " +
                    "ISNULL(L.FNUMBER, ISNULL(E.FLOT_TEXT, '')) AS BatchNo " +
                    "FROM {0} E " +
                    "LEFT JOIN T_BD_MATERIAL M ON E.FMATERIALID = M.FMATERIALID " +
                    "LEFT JOIN T_BD_LOTMASTER L ON E.FLOT = L.FLOTID " +
                    "WHERE E.FID = {1}",
                    entryTable,
                    billId)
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

                    var result = new List<MesInventoryBatchDbRow>();
                    var dedupe = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (DynamicObject row in rows)
                    {
                        string materialCode = ReadString(row, "MaterialCode");
                        string batchNo = ReadString(row, "BatchNo");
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

                    if (result.Count > 0)
                    {
                        return result;
                    }
                }
                catch
                {
                    // 部分环境批号字段不存在，尝试下一种写法
                }
            }

            return new List<MesInventoryBatchDbRow>();
        }

        public static bool IsSynced(Context ctx, string billId)
        {
            ValidateBillId(billId);
            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM {1} WHERE FID = {2}",
                MesSyncedField,
                MesTransferDirectFormConfig.HeadTable,
                billId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["MesSynced"] ?? rows[0][MesSyncedField];
            if (val == null)
            {
                return false;
            }

            if (val is bool boolVal)
            {
                return boolVal;
            }

            string text = val.ToString();
            return text == "True" || text == "1" || text == "Y";
        }

        public static void MarkSynced(Context ctx, string billId)
        {
            ValidateBillId(billId);
            string sql = string.Format(
                "UPDATE {0} SET {1} = '1' WHERE FID = {2}",
                MesTransferDirectFormConfig.HeadTable,
                MesSyncedField,
                billId);
            DBUtils.Execute(ctx, sql);
        }

        private static void LoadEntryDates(
            Context ctx,
            string billId,
            string entryId,
            out string produceDate,
            out string expiryDate)
        {
            produceDate = string.Empty;
            expiryDate = string.Empty;
            if (string.IsNullOrWhiteSpace(entryId) || string.IsNullOrWhiteSpace(billId))
            {
                return;
            }

            string entryTable = MesTransferDirectFormConfig.EntryTable;
            string produceDateField = MesTransferDirectFormConfig.DbProduceDateField;
            string expiryDateField = MesTransferDirectFormConfig.DbExpiryDateField;
            string sql = string.Format(
                "SELECT {0}, {1} FROM {2} WHERE FID = {3} AND FENTRYID = {4}",
                produceDateField,
                expiryDateField,
                entryTable,
                billId,
                entryId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return;
            }

            DynamicObject row = rows[0];
            produceDate = ReadDateField(row, produceDateField);
            expiryDate = ReadDateField(row, expiryDateField);
        }

        /// <summary>读取调入库存状态中文名称（FDESTSTOCKSTATUSID → T_BD_STOCKSTATUS_L.FNAME）。</summary>
        private static string LoadDestStockStatusName(
            Context ctx,
            string billId,
            string entryId,
            int localeId)
        {
            if (string.IsNullOrWhiteSpace(entryId) || string.IsNullOrWhiteSpace(billId))
            {
                return string.Empty;
            }

            string statusId = string.Empty;
            try
            {
                string sql = string.Format(
                    "SELECT FDESTSTOCKSTATUSID AS DestStockStatusId FROM {0} WHERE FID = {1} AND FENTRYID = {2}",
                    MesTransferDirectFormConfig.EntryTable,
                    billId,
                    entryId);
                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                if (rows != null && rows.Count > 0)
                {
                    statusId = ReadString(rows[0], "DestStockStatusId");
                }
            }
            catch
            {
                return string.Empty;
            }

            if (string.IsNullOrWhiteSpace(statusId))
            {
                return string.Empty;
            }

            try
            {
                string nameSql = string.Format(
                    "SELECT FNAME AS Result FROM T_BD_STOCKSTATUS_L WHERE FSTOCKSTATUSID = {0} AND FLOCALEID = {1}",
                    statusId,
                    localeId);
                string name = QuerySingleResult(ctx, nameSql);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }
            }
            catch
            {
                // 多语言表不可用时不再回退编码，MES 需要中文名称
            }

            return string.Empty;
        }

        private static string ReadDateField(DynamicObject row, string fieldName)
        {
            if (row == null || string.IsNullOrWhiteSpace(fieldName))
            {
                return string.Empty;
            }

            try
            {
                object val = row[fieldName];
                return FormatDateValue(val);
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string FormatDateValue(object val)
        {
            if (val == null)
            {
                return string.Empty;
            }

            if (val is DateTime dateTime)
            {
                return dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            string text = val.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            if (DateTime.TryParse(text, out DateTime parsed))
            {
                return parsed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            return text;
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

        private static string LoadUnitName(Context ctx, string unitId, int localeId)
        {
            if (string.IsNullOrWhiteSpace(unitId))
            {
                return string.Empty;
            }

            string nameSql = string.Format(
                "SELECT FNAME AS Result FROM T_BD_UNIT_L WHERE FUNITID = {0} AND FLOCALEID = {1}",
                unitId,
                localeId);
            try
            {
                string name = QuerySingleResult(ctx, nameSql);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }
            }
            catch
            {
                // 多语言表不可用时回退单位编码
            }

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
            return QuerySingleResult(ctx, sql);
        }

        private static string QuerySingleResult(Context ctx, string sql)
        {
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return string.Empty;
            }

            return ReadString(rows[0], "Result");
        }

        private static string EscapeSqlLiteral(string value)
        {
            return (value ?? string.Empty).Replace("'", "''");
        }

        private static void ValidateBillId(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
            {
                throw new InvalidOperationException("单据内码为空。");
            }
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
                return val?.ToString() ?? string.Empty;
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
    }
}
