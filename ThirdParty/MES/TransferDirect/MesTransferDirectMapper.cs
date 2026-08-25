using NSP.Robin.WebApi.ThirdParty.MES.Inventory;
using NSP.Robin.WebApi.ThirdParty.MES.Inventory.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.TransferDirect.Dto;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirect
{
    internal static class MesTransferDirectMapper
    {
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

        public static MesBatchNoBulkSaveRequest MapBatchNoRequest(IList<MesInventoryBatchDbRow> batchRows)
        {
            return MesInventoryMapper.MapBatchNoRequest(batchRows);
        }

        public static MesInboundOrderImportRequest MapInbound(MesTransferDirectDbRow row)
        {
            ValidateRow(row);
            string billNo = row.BillNo.Trim();
            return new MesInboundOrderImportRequest
            {
                Code = billNo,
                BizType = MesTransferDirectCustomFieldCodes.InboundBizType,
                WarehouseCode = row.DestWarehouseCode?.Trim() ?? string.Empty,
                Remark = row.Remark?.Trim() ?? string.Empty,
                IssueFlag = true,
                CustomFields = MapHeaderCustomFields(row),
                Items = MapInboundItems(row, billNo)
            };
        }

        public static string SerializeInboundRequest(MesInboundOrderImportRequest request)
        {
            return JsonConvert.SerializeObject(
                request,
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        }

        /// <summary>
        /// 明细生产日期、有效期至为空时抛错，并附带完整请求 JSON。
        /// </summary>
        public static void ValidateInboundRequestDates(MesInboundOrderImportRequest request)
        {
            if (request?.Items == null || request.Items.Count == 0)
            {
                throw new InvalidOperationException("直接调拨单明细不能为空。");
            }

            var missingLines = new List<string>();
            foreach (MesInboundOrderItem item in request.Items)
            {
                string produceDate = GetLineCustomFieldValue(item, MesInventoryCustomFieldCodes.ToProductTime);
                string expiryDate = GetLineCustomFieldValue(item, MesInventoryCustomFieldCodes.ToValidity);
                if (!string.IsNullOrWhiteSpace(produceDate) && !string.IsNullOrWhiteSpace(expiryDate))
                {
                    continue;
                }

                missingLines.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "行{0}(物料{1})：生产日期=[{2}]，有效期至=[{3}]",
                    item.LineNo ?? string.Empty,
                    item.MaterialCode ?? string.Empty,
                    produceDate ?? string.Empty,
                    expiryDate ?? string.Empty));
            }

            if (missingLines.Count == 0)
            {
                return;
            }

            string json = SerializeInboundRequest(request);
            var message = new StringBuilder();
            message.Append("直接调拨单明细生产日期或有效期至为空：");
            message.Append(string.Join("；", missingLines));
            message.Append("；请求JSON：");
            message.Append(json);
            throw new InvalidOperationException(message.ToString());
        }

        private static string GetLineCustomFieldValue(MesInboundOrderItem item, string fieldCode)
        {
            if (item?.CustomFields == null || string.IsNullOrWhiteSpace(fieldCode))
            {
                return string.Empty;
            }

            MesInventoryCustomFieldItem field = item.CustomFields
                .FirstOrDefault(f => string.Equals(f.FieldCode, fieldCode, StringComparison.OrdinalIgnoreCase));
            return field?.FieldValue?.Trim() ?? string.Empty;
        }

        private static IList<MesInventoryCustomFieldItem> MapHeaderCustomFields(MesTransferDirectDbRow row)
        {
            return new List<MesInventoryCustomFieldItem>
            {
                BuildCustomField(
                    MesInventoryCustomFieldCodes.SourceDocType,
                    MesTransferDirectCustomFieldCodes.SourceDocTypeTransferDirect,
                    importFlag: true),
                BuildCustomField(
                    MesInventoryCustomFieldCodes.SourceDocId,
                    row.BillId,
                    importFlag: true),
                BuildCustomField(
                    MesInventoryCustomFieldCodes.EventType,
                    MesTransferDirectCustomFieldCodes.EventTypeInbound,
                    importFlag: true)
            };
        }

        private static IList<MesInboundOrderItem> MapInboundItems(MesTransferDirectDbRow row, string billNo)
        {
            var items = new List<MesInboundOrderItem>();
            foreach (MesTransferDirectEntryDbRow entry in row.Entries)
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

        private static IList<MesInventoryCustomFieldItem> MapLineCustomFields(MesTransferDirectEntryDbRow entry)
        {
            return new List<MesInventoryCustomFieldItem>
            {
                BuildCustomField(MesInventoryCustomFieldCodes.SourceDocLineId, entry.EntryId, importFlag: true),
                BuildCustomField(MesInventoryCustomFieldCodes.ToProductTime, entry.ProduceDate, importFlag: true),
                BuildCustomField(MesInventoryCustomFieldCodes.ToValidity, entry.ExpiryDate, importFlag: true),
                BuildCustomField(MesInventoryCustomFieldCodes.QualityStatus, entry.DestStockStatusName, importFlag: true)
            };
        }

        private static MesInventoryCustomFieldItem BuildCustomField(
            string fieldCode,
            string fieldValue,
            bool importFlag)
        {
            var item = new MesInventoryCustomFieldItem
            {
                FieldCode = fieldCode,
                FieldValue = fieldValue?.Trim() ?? string.Empty
            };

            if (importFlag)
            {
                item.ImportFlag = true;
            }

            return item;
        }

        private static string ResolveLineNo(MesTransferDirectEntryDbRow entry)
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

        private static void ValidateRow(MesTransferDirectDbRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (string.IsNullOrWhiteSpace(row.BillNo))
            {
                throw new InvalidOperationException("单据编号不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.SrcWarehouseCode))
            {
                throw new InvalidOperationException("调出仓库编码不能为空。");
            }

            if (string.IsNullOrWhiteSpace(row.DestWarehouseCode))
            {
                throw new InvalidOperationException("调入仓库编码不能为空。");
            }

            if (row.Entries == null || row.Entries.Count == 0)
            {
                throw new InvalidOperationException("单据明细不能为空。");
            }
        }
    }
}
