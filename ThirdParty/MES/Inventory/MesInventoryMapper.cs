using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory
{
    internal static class MesInventoryMapper
    {
        private const string OutboundBizType = "其他出库";
        private const string InboundBizType = "其他入库";

        public static string GetBillId(DynamicObject entity)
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

        public static MesOutboundOrderImportRequest MapOutbound(
            MesInventoryDbRow row,
            KingdeeInventoryDocType docType,
            MesInventoryEventType eventType)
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
                CustomFields = MapHeaderCustomFields(row, docType, eventType, includeImportFlag: false),
                Items = MapOutboundItems(row, billNo)
            };
        }

        public static MesInboundOrderImportRequest MapInbound(
            MesInventoryDbRow row,
            KingdeeInventoryDocType docType,
            MesInventoryEventType eventType)
        {
            ValidateRow(row);
            string billNo = row.BillNo.Trim();
            return new MesInboundOrderImportRequest
            {
                Code = billNo,
                BizType = InboundBizType,
                WarehouseCode = row.WarehouseCode?.Trim() ?? string.Empty,
                Remark = row.Remark?.Trim() ?? string.Empty,
                IssueFlag = true,
                CustomFields = MapHeaderCustomFields(row, docType, eventType, includeImportFlag: true),
                Items = MapInboundItems(row, billNo)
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

        private static IList<MesInventoryCustomFieldItem> MapHeaderCustomFields(
            MesInventoryDbRow row,
            KingdeeInventoryDocType docType,
            MesInventoryEventType eventType,
            bool includeImportFlag)
        {
            string sourceDocType = docType == KingdeeInventoryDocType.OtherInbound
                ? MesInventoryCustomFieldCodes.SourceDocTypeOtherInbound
                : MesInventoryCustomFieldCodes.SourceDocTypeOtherOutbound;
            string eventTypeValue = eventType == MesInventoryEventType.Inbound
                ? MesInventoryCustomFieldCodes.EventTypeInbound
                : MesInventoryCustomFieldCodes.EventTypeOutbound;

            return new List<MesInventoryCustomFieldItem>
            {
                BuildCustomField(MesInventoryCustomFieldCodes.SourceDocType, sourceDocType, includeImportFlag, false),
                BuildCustomField(MesInventoryCustomFieldCodes.SourceDocId, row.BillId, includeImportFlag, false),
                BuildCustomField(MesInventoryCustomFieldCodes.EventType, eventTypeValue, includeImportFlag, false)
            };
        }

        private static IList<MesOutboundOrderItem> MapOutboundItems(MesInventoryDbRow row, string billNo)
        {
            var items = new List<MesOutboundOrderItem>();
            foreach (MesInventoryEntryDbRow entry in row.Entries)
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

        private static IList<MesInboundOrderItem> MapInboundItems(MesInventoryDbRow row, string billNo)
        {
            var items = new List<MesInboundOrderItem>();
            foreach (MesInventoryEntryDbRow entry in row.Entries)
            {
                items.Add(new MesInboundOrderItem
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

        private static IList<MesInventoryCustomFieldItem> MapLineCustomFields(MesInventoryEntryDbRow entry)
        {
            return new List<MesInventoryCustomFieldItem>
            {
                BuildCustomField(
                    MesInventoryCustomFieldCodes.SourceDocLineId,
                    entry.EntryId,
                    importFlag: true,
                    importFlagValue: true),
                BuildCustomField(
                    MesInventoryCustomFieldCodes.ToProductTime,
                    entry.ProduceDate,
                    importFlag: true,
                    importFlagValue: true),
                BuildCustomField(
                    MesInventoryCustomFieldCodes.ToValidity,
                    entry.ExpiryDate,
                    importFlag: true,
                    importFlagValue: true),
                BuildCustomField(
                    MesInventoryCustomFieldCodes.QualityStatus,
                    entry.StockStatusName,
                    importFlag: true,
                    importFlagValue: true)
            };
        }

        private static MesInventoryCustomFieldItem BuildCustomField(
            string fieldCode,
            string fieldValue,
            bool importFlag,
            bool importFlagValue)
        {
            var item = new MesInventoryCustomFieldItem
            {
                FieldCode = fieldCode,
                FieldValue = fieldValue?.Trim() ?? string.Empty
            };

            if (importFlag)
            {
                item.ImportFlag = importFlagValue;
            }

            return item;
        }

        private static string ResolveLineNo(MesInventoryEntryDbRow entry)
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

        private static void ValidateRow(MesInventoryDbRow row)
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
