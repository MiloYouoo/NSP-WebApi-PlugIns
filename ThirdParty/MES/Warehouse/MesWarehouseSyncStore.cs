using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto;
using System;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse
{
    /// <summary>
    /// 仓库库表读写。多语言在 _L 表，统一用 SQL 避免反复报错。
    /// </summary>
    internal static class MesWarehouseSyncStore
    {
        private const int DefaultLocaleId = 2052;
        public const string MesSyncedField = "F_NSP_MES";
        public const string DocumentStatusField = "FDOCUMENTSTATUS";
        public const string AuditedStatus = "C";

        public static MesWarehouseDbRow LoadMesData(Context ctx, string stockId)
        {
            if (string.IsNullOrWhiteSpace(stockId))
            {
                throw new InvalidOperationException("仓库内码为空。");
            }

            int localeId = ctx.UserLocale?.LCID ?? DefaultLocaleId;
            string sql = string.Format(
                "SELECT S.FSTOCKID AS MesStockId, S.FNUMBER AS MesNumber, " +
                "ISNULL(L.FNAME, '') AS MesName, " +
                "ISNULL(CONVERT(VARCHAR(20), S.FSTOCKPROPERTY), '') AS MesStockProperty, " +
                "ISNULL(CONVERT(VARCHAR(10), S.FISOPENLOCATION), '0') AS MesIsOpenLocation, " +
                "ISNULL(CONVERT(VARCHAR(50), S.{2}), '') AS MesManagementSystem " +
                "FROM T_BD_STOCK S " +
                "LEFT JOIN T_BD_STOCK_L L ON S.FSTOCKID = L.FSTOCKID AND L.FLOCALEID = {0} " +
                "WHERE S.FSTOCKID = {1}",
                localeId,
                stockId,
                MesWarehouseApiConfig.ManagementSystemField);

            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new InvalidOperationException("未找到仓库数据，FSTOCKID=" + stockId);
            }

            DynamicObject row = rows[0];
            return new MesWarehouseDbRow
            {
                StockId = ReadString(row, "MesStockId"),
                Number = ReadString(row, "MesNumber"),
                Name = ReadString(row, "MesName"),
                StockProperty = ReadString(row, "MesStockProperty"),
                IsOpenLocation = ReadString(row, "MesIsOpenLocation"),
                ManagementSystem = ReadString(row, "MesManagementSystem")
            };
        }

        public static bool IsAudited(Context ctx, string stockId)
        {
            if (string.IsNullOrWhiteSpace(stockId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS DocStatus FROM T_BD_STOCK WHERE FSTOCKID = {1}",
                DocumentStatusField,
                stockId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return false;
            }

            object val = rows[0]["DocStatus"] ?? rows[0][DocumentStatusField];
            return string.Equals(val?.ToString(), AuditedStatus, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSynced(Context ctx, string stockId)
        {
            if (string.IsNullOrWhiteSpace(stockId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM T_BD_STOCK WHERE FSTOCKID = {1}",
                MesSyncedField,
                stockId);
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

        public static void MarkSynced(Context ctx, string stockId)
        {
            string sql = string.Format(
                "UPDATE T_BD_STOCK SET {0} = '1' WHERE FSTOCKID = {1}",
                MesSyncedField,
                stockId);
            DBUtils.Execute(ctx, sql);
        }

        /// <summary>读取仓库「管理系统」枚举值（如 MES_ERP、ERP、MES）。</summary>
        public static string GetManagementSystem(Context ctx, string stockId)
        {
            if (string.IsNullOrWhiteSpace(stockId))
            {
                return string.Empty;
            }

            string sql = string.Format(
                "SELECT ISNULL(CONVERT(VARCHAR(50), {0}), '') AS ManagementSystem FROM T_BD_STOCK WHERE FSTOCKID = {1}",
                MesWarehouseApiConfig.ManagementSystemField,
                stockId);
            return QuerySingleString(ctx, sql, "ManagementSystem");
        }

        /// <summary>按仓库编码读取「管理系统」枚举值。</summary>
        public static string GetManagementSystemByCode(Context ctx, string warehouseCode)
        {
            if (string.IsNullOrWhiteSpace(warehouseCode))
            {
                return string.Empty;
            }

            string sql = string.Format(
                "SELECT ISNULL(CONVERT(VARCHAR(50), {0}), '') AS ManagementSystem FROM T_BD_STOCK WHERE FNUMBER = N'{1}'",
                MesWarehouseApiConfig.ManagementSystemField,
                EscapeSqlLiteral(warehouseCode.Trim()));
            return QuerySingleString(ctx, sql, "ManagementSystem");
        }

        public static bool IsMesErpWarehouse(Context ctx, string stockId)
        {
            return IsManagementSystem(GetManagementSystem(ctx, stockId), MesWarehouseApiConfig.ManagementSystemMesErp);
        }

        public static bool IsMesErpWarehouseByCode(Context ctx, string warehouseCode)
        {
            return IsManagementSystem(
                GetManagementSystemByCode(ctx, warehouseCode),
                MesWarehouseApiConfig.ManagementSystemMesErp);
        }

        public static bool IsErpWarehouseByCode(Context ctx, string warehouseCode)
        {
            return IsManagementSystem(
                GetManagementSystemByCode(ctx, warehouseCode),
                MesWarehouseApiConfig.ManagementSystemErp);
        }

        private static bool IsManagementSystem(string actualValue, string expectedValue)
        {
            if (string.IsNullOrWhiteSpace(actualValue) || string.IsNullOrWhiteSpace(expectedValue))
            {
                return false;
            }

            return string.Equals(actualValue.Trim(), expectedValue.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private static string QuerySingleString(Context ctx, string sql, string columnName)
        {
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                return string.Empty;
            }

            object val = rows[0][columnName];
            return val?.ToString()?.Trim() ?? string.Empty;
        }

        private static string EscapeSqlLiteral(string value)
        {
            return (value ?? string.Empty).Replace("'", "''");
        }

        private static string ReadString(DynamicObject row, string key)
        {
            return row[key]?.ToString() ?? string.Empty;
        }
    }
}
