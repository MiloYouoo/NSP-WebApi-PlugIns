using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.OutStockApply.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply
{
    internal static class MesOutStockApplySyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";

        public static MesOutStockApplyDbRow Load(Context ctx, string billId)
        {
            ValidateBillId(billId);
            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            DynamicObject head = LoadHead(ctx, billId);
            string entryWarehouse;
            IList<MesOutStockApplyEntryDbRow> entries = LoadEntries(ctx, billId, localeId, out entryWarehouse);
            if (entries == null || entries.Count == 0)
            {
                throw new InvalidOperationException("未找到出库申请单明细，FID=" + billId);
            }

            string warehouseCode = FirstNonEmpty(entryWarehouse, ReadString(head, "WarehouseCode"));
            return new MesOutStockApplyDbRow
            {
                BillId = ReadString(head, "BillId"),
                BillNo = ReadString(head, "BillNo"),
                WarehouseCode = warehouseCode,
                Remark = ReadString(head, "Remark"),
                Entries = entries
            };
        }

        private static DynamicObject LoadHead(Context ctx, string billId)
        {
            string sql = string.Format(
                "SELECT FID AS BillId, FBILLNO AS BillNo, " +
                "ISNULL(FNOTE, '') AS Remark, '' AS WarehouseCode " +
                "FROM {0} WHERE FID = {1}",
                MesOutStockApplyFormConfig.HeadTable,
                billId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到出库申请单表头，FID=" + billId);
            }

            return rows[0];
        }

        private static IList<MesOutStockApplyEntryDbRow> LoadEntries(
            Context ctx,
            string billId,
            int localeId,
            out string entryWarehouseCode)
        {
            entryWarehouseCode = string.Empty;
            string sql = string.Format(
                "SELECT FENTRYID AS EntryId, FSEQ AS LineNo, FMATERIALID AS MaterialId, " +
                "FUNITID AS UnitId, FQTY AS Qty, FSTOCKID AS StockId " +
                "FROM {0} WHERE FID = {1} ORDER BY FSEQ",
                MesOutStockApplyFormConfig.EntryTable,
                billId);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return new List<MesOutStockApplyEntryDbRow>();
            }

            var entries = new List<MesOutStockApplyEntryDbRow>();
            foreach (DynamicObject row in rows)
            {
                string materialId = ReadString(row, "MaterialId");
                string unitId = ReadString(row, "UnitId");
                string stockId = ReadString(row, "StockId");
                string warehouseCode = LoadStockNumber(ctx, stockId);
                if (string.IsNullOrWhiteSpace(entryWarehouseCode) && !string.IsNullOrWhiteSpace(warehouseCode))
                {
                    entryWarehouseCode = warehouseCode;
                }

                string entryId = ReadString(row, "EntryId");
                string produceDate = string.Empty;
                string expiryDate = string.Empty;
                LoadEntryDates(ctx, billId, entryId, out produceDate, out expiryDate);
                string stockStatusName = LoadStockStatusName(ctx, billId, entryId, localeId);

                entries.Add(new MesOutStockApplyEntryDbRow
                {
                    EntryId = entryId,
                    LineNo = ReadString(row, "LineNo"),
                    MaterialCode = LoadMaterialNumber(ctx, materialId),
                    UnitName = LoadUnitName(ctx, unitId, localeId),
                    Qty = ReadDecimal(row, "Qty"),
                    BatchNo = string.Empty,
                    ProduceDate = produceDate,
                    ExpiryDate = expiryDate,
                    StockStatusName = stockStatusName,
                    Remark = string.Empty
                });
            }

            return entries;
        }

        public static bool IsSynced(Context ctx, string billId)
        {
            ValidateBillId(billId);
            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM {1} WHERE FID = {2}",
                MesSyncedField,
                MesOutStockApplyFormConfig.HeadTable,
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
                MesOutStockApplyFormConfig.HeadTable,
                MesSyncedField,
                billId);
            DBUtils.Execute(ctx, sql);
        }

        /// <summary>
        /// Save 批次同步兜底：明细表无 FLOT 时尝试 FLOT_TEXT 文本批号。
        /// </summary>
        public static IList<MesInventoryBatchDbRow> LoadBatchRows(Context ctx, string billId)
        {
            ValidateBillId(billId);
            try
            {
                string sql = string.Format(
                    "SELECT ISNULL(M.FNUMBER, '') AS MaterialCode, " +
                    "ISNULL(E.FLOT_TEXT, '') AS BatchNo " +
                    "FROM {0} E " +
                    "LEFT JOIN T_BD_MATERIAL M ON E.FMATERIALID = M.FMATERIALID " +
                    "WHERE E.FID = {1}",
                    MesOutStockApplyFormConfig.EntryTable,
                    billId);

                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                if (rows == null || rows.Count == 0)
                {
                    return new List<MesInventoryBatchDbRow>();
                }

                var result = new List<MesInventoryBatchDbRow>();
                foreach (DynamicObject row in rows)
                {
                    string materialCode = ReadString(row, "MaterialCode");
                    string batchNo = ReadString(row, "BatchNo");
                    if (string.IsNullOrWhiteSpace(materialCode) || string.IsNullOrWhiteSpace(batchNo))
                    {
                        continue;
                    }

                    result.Add(new MesInventoryBatchDbRow
                    {
                        MaterialCode = materialCode,
                        BatchNo = batchNo
                    });
                }

                return result;
            }
            catch
            {
                return new List<MesInventoryBatchDbRow>();
            }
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
            if (string.IsNullOrWhiteSpace(entryId))
            {
                return;
            }

            string sql = string.Format(
                "SELECT CONVERT(VARCHAR(10), FPRODUCEDATE, 23) AS ProduceDate, " +
                "CONVERT(VARCHAR(10), FEXPIRYDATE, 23) AS ExpiryDate " +
                "FROM {0} WHERE FID = {1} AND FENTRYID = {2}",
                MesOutStockApplyFormConfig.EntryTable,
                billId,
                entryId);

            try
            {
                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                if (rows == null || rows.Count == 0)
                {
                    return;
                }

                produceDate = ReadString(rows[0], "ProduceDate");
                expiryDate = ReadString(rows[0], "ExpiryDate");
            }
            catch
            {
                // 部分环境无生产日期/有效期字段，忽略即可
            }
        }

        /// <summary>读取明细库存状态中文名称（FSTOCKSTATUSID → T_BD_STOCKSTATUS_L.FNAME）。</summary>
        private static string LoadStockStatusName(
            Context ctx,
            string billId,
            string entryId,
            int localeId)
        {
            if (string.IsNullOrWhiteSpace(entryId))
            {
                return string.Empty;
            }

            string statusId = string.Empty;
            try
            {
                string sql = string.Format(
                    "SELECT FSTOCKSTATUSID AS StockStatusId FROM {0} WHERE FID = {1} AND FENTRYID = {2}",
                    MesOutStockApplyFormConfig.EntryTable,
                    billId,
                    entryId);
                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
                if (rows != null && rows.Count > 0)
                {
                    statusId = ReadString(rows[0], "StockStatusId");
                }
            }
            catch
            {
                return string.Empty;
            }

            return ResolveStockStatusName(ctx, statusId, localeId);
        }

        private static string ResolveStockStatusName(Context ctx, string statusId, int localeId)
        {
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

        private static string LoadMaterialNumber(Context ctx, string materialId)
        {
            return LoadSingleString(ctx, "T_BD_MATERIAL", "FMATERIALID", materialId, "FNUMBER");
        }

        private static string LoadStockNumber(Context ctx, string stockId)
        {
            return LoadSingleString(ctx, "T_BD_STOCK", "FSTOCKID", stockId, "FNUMBER");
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

        private static void ValidateBillId(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
            {
                throw new InvalidOperationException("单据内码为空。");
            }
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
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
