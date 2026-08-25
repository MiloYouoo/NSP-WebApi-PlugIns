using NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.TransferDirectInboundExecute
{
    internal static class MesTransferDirectInboundExecuteMapper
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

        public static MesTransferDirectInboundExecuteRequest Map(MesTransferDirectInboundExecuteDbRow row, MesTransferDirectInboundExecuteEntryDbRow entry)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            if (string.IsNullOrWhiteSpace(row.BillNo))
            {
                throw new InvalidOperationException("单据编号不能为空。");
            }

            DateTime inboundTime = DateTime.Now;
            return new MesTransferDirectInboundExecuteRequest
            {
                BizType = MesTransferDirectInboundExecuteApiConfig.DefaultBizType,
                InboundOrderCode = row.BillNo.Trim(),
                Remark = FirstNonEmpty(entry.Remark, row.Remark),
                CodeCountList = new List<MesTransferDirectInboundCodeCountItem>
                {
                    new MesTransferDirectInboundCodeCountItem
                    {
                        CodeCount = MesTransferDirectInboundExecuteApiConfig.DefaultCodeCount,
                        Amount = new MesTransferDirectInboundAmount
                        {
                            Amount = entry.Qty,
                            UnitCode = entry.UnitCode?.Trim() ?? string.Empty
                        }
                    }
                },
                InventoryAttr = new MesTransferDirectInboundInventoryAttr
                {
                    BatchNo = TrimOrNull(entry.BatchNo),
                    InboundTime = ToUnixMilliseconds(inboundTime),
                    MaterialCode = entry.MaterialCode?.Trim() ?? string.Empty,
                    ProductTime = ToUnixMilliseconds(entry.ProduceDate),
                    StorageLocationCode = entry.ShortageStorageLocationCode?.Trim() ?? string.Empty,
                    SupplierCode = TrimOrNull(entry.SupplierCode),
                    ValidityPeriod = ToUnixMilliseconds(entry.ExpiryDate)
                }
            };
        }

        public static string BuildMesReturnText(bool success, string mesMessage, DateTime syncTime)
        {
            string resultText = success
                ? MesTransferDirectInboundExecuteApiConfig.MesReturnSuccessText
                : MesTransferDirectInboundExecuteApiConfig.MesReturnFailedText;
            string message = (mesMessage ?? string.Empty).Trim();
            string text = string.Format(
                "最后同步时间：{0}[{1}]{2}。{3}",
                syncTime.ToString("yyyy-MM-dd HH:mm:ss"),
                MesTransferDirectInboundExecuteApiConfig.MesReturnBizName,
                resultText,
                message);
            if (text.Length <= MesTransferDirectInboundExecuteApiConfig.MesReturnMaxLength)
            {
                return text;
            }

            return text.Substring(0, MesTransferDirectInboundExecuteApiConfig.MesReturnMaxLength);
        }

        private static long? ToUnixMilliseconds(DateTime? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            DateTime dateTime = value.Value;
            if (dateTime.Kind == DateTimeKind.Unspecified)
            {
                dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Local);
            }

            return new DateTimeOffset(dateTime).ToUnixTimeMilliseconds();
        }

        private static string TrimOrNull(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Trim();
        }

        private static string FirstNonEmpty(string first, string second)
        {
            if (!string.IsNullOrWhiteSpace(first))
            {
                return first.Trim();
            }

            if (!string.IsNullOrWhiteSpace(second))
            {
                return second.Trim();
            }

            return null;
        }
    }
}
