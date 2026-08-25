using NSP.Robin.WebApi.ThirdParty.MES.Inventory;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.OutStockApply.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NSP.Robin.WebApi.ThirdParty.MES.OutStockApply
{
    internal static class MesOutStockApplyMapper
    {
        private const string OutboundBizType = "其他出库";

        public static string GetBillId(Kingdee.BOS.Orm.DataEntity.DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FID", "BillId" };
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

        public static MesOutboundOrderImportRequest MapOutbound(MesOutStockApplyDbRow row)
        {
            ValidateRow(row);
            string billNo = row.BillNo.Trim();
            return new MesOutboundOrderImportRequest
            {
                Code = billNo,
                BizType = OutboundBizType,
                WareHouseCode = row.WarehouseCode?.Trim() ?? string.Empty,
                Remark = row.Remark?.Trim() ?? string.Empty,
                IssueFlag = true,
                CustomFields = MapHeaderCustomFields(row),
                Items = MapOutboundItems(row, billNo)
            };
        }

        private static IList<MesInventoryCustomFieldItem> MapHeaderCustomFields(MesOutStockApplyDbRow row)
        {
            return new List<MesInventoryCustomFieldItem>
            {
                BuildCustomField(
                    MesOutStockApplyCustomFieldCodes.SourceDocType,
                    MesOutStockApplyCustomFieldCodes.SourceDocTypeOutStockApply),
                BuildCustomField(
                    MesOutStockApplyCustomFieldCodes.SourceDocId,
                    row.BillId),
                BuildCustomField(
                    MesOutStockApplyCustomFieldCodes.EventType,
                    MesOutStockApplyCustomFieldCodes.EventTypeOutbound)
            };
        }

        private static IList<MesOutboundOrderItem> MapOutboundItems(MesOutStockApplyDbRow row, string billNo)
        {
            var items = new List<MesOutboundOrderItem>();
            foreach (MesOutStockApplyEntryDbRow entry in row.Entries)
            {
                items.Add(new MesOutboundOrderItem
                {
                    Code = billNo,
                    LineNo = ResolveLineNo(entry),
                    MaterialCode = entry.MaterialCode?.Trim() ?? string.Empty,
                    PlanAmount = FormatQty(entry.Qty),
                    BatchNo = entry.BatchNo?.Trim() ?? string.Empty,
                    Unit = entry.UnitName?.Trim() ?? string.Empty,
                    Remark = entry.Remark?.Trim(),
                    CustomFields = MapLineCustomFields(entry)
                });
            }

            return items;
        }

        private static IList<MesInventoryCustomFieldItem> MapLineCustomFields(MesOutStockApplyEntryDbRow entry)
        {
            return new List<MesInventoryCustomFieldItem>
            {
                BuildCustomField(MesInventoryCustomFieldCodes.SourceDocLineId, entry.EntryId),
                BuildCustomField(MesInventoryCustomFieldCodes.ToProductTime, entry.ProduceDate),
                BuildCustomField(MesInventoryCustomFieldCodes.ToValidity, entry.ExpiryDate),
                BuildCustomField(MesInventoryCustomFieldCodes.QualityStatus, entry.StockStatusName)
            };
        }

        public static MesBatchNoBulkSaveRequest MapBatchNoRequest(IList<MesInventoryBatchDbRow> batchRows)
        {
            if (batchRows == null || batchRows.Count == 0)
            {
                return new MesBatchNoBulkSaveRequest { List = new List<MesBatchNoItem>() };
            }

            var list = batchRows
                .Where(e => !string.IsNullOrWhiteSpace(e.BatchNo) &&
                            !string.IsNullOrWhiteSpace(e.MaterialCode))
                .Select(e => new MesBatchNoItem
                {
                    BatchNo = e.BatchNo.Trim(),
                    MaterialCode = e.MaterialCode.Trim()
                })
                .GroupBy(x => x.BatchNo + "|" + x.MaterialCode)
                .Select(g => g.First())
                .ToList();

            return new MesBatchNoBulkSaveRequest { List = list };
        }

        private static MesInventoryCustomFieldItem BuildCustomField(string fieldCode, string fieldValue)
        {
            return new MesInventoryCustomFieldItem
            {
                FieldCode = fieldCode,
                FieldValue = fieldValue?.Trim() ?? string.Empty,
                ImportFlag = true
            };
        }

        private static string ResolveLineNo(MesOutStockApplyEntryDbRow entry)
        {
            if (!string.IsNullOrWhiteSpace(entry.LineNo))
            {
                return entry.LineNo.Trim();
            }

            return "1";
        }

        private static string FormatQty(decimal qty)
        {
            if (qty == decimal.Truncate(qty))
            {
                return ((long)qty).ToString(CultureInfo.InvariantCulture);
            }

            return qty.ToString("0.####", CultureInfo.InvariantCulture);
        }

        private static void ValidateRow(MesOutStockApplyDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.BillNo))
            {
                throw new InvalidOperationException("单据编号不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.WarehouseCode))
            {
                throw new InvalidOperationException("仓库编码不能为空。");
            }

            if (row.Entries == null || row.Entries.Count == 0)
            {
                throw new InvalidOperationException("单据明细不能为空。");
            }
        }
    }
}
