using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;

namespace NSP.Robin.WebApi.ThirdParty.MES.Inventory.ServicePlugIn
{
    /// <summary>
    /// 其他出库单（STK_MisDelivery）：
    /// Save 同步批次；Submit / F_NSP_2Mes 按库存方向路由至 MES 入/出库单。
    /// 仓库管理系统非 MES_ERP 时批次与单据均静默跳过。
    /// Submit 时若创建人/当前用户为 Administrator（MES 下推生成）则跳过单据同步，避免与出库申请重复推送。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：其他出库单同步MES（Save批次 / Submit / F_NSP_2Mes）")]
    public class StkMisDeliverySync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SyncOperationKey = "F_NSP_2Mes";
        private const string SubmitOperationKey = "Submit";
        private const string SaveOperationKey = "Save";
        private const string AdministratorAccount = "Administrator";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            PrepareInventoryFields(e);
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            string operation = FormOperation.Operation;
            bool isSave = string.Equals(operation, SaveOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isSubmit = string.Equals(operation, SubmitOperationKey, StringComparison.OrdinalIgnoreCase);
            bool isSyncButton = string.Equals(operation, SyncOperationKey, StringComparison.OrdinalIgnoreCase);
            if (!isSave && !isSubmit && !isSyncButton)
            {
                return;
            }

            if (e.DataEntitys == null || e.DataEntitys.Length == 0)
            {
                return;
            }

            bool skipIfSynced = isSubmit || isSyncButton;
            foreach (DynamicObject entity in e.DataEntitys)
            {
                if (isSave)
                {
                    SyncBatch(entity);
                    continue;
                }

                // MES 下推出库申请生成的其他出库单：提交时不再二次同步。
                if (isSubmit && IsAdministratorBill(entity))
                {
                    continue;
                }

                SyncInventoryOrder(entity, skipIfSynced);
            }
        }

        internal static void PrepareInventoryFields(PreparePropertysEventArgs e)
        {
            e.FieldKeys.Add("Id");
            e.FieldKeys.Add("BillNo");
            e.FieldKeys.Add("StockDirect");
            e.FieldKeys.Add("Note");
            // 创建人：默认引用属性通常有 Name/Number；UserAccount 不一定带出
            e.FieldKeys.Add("CreatorId");
            e.FieldKeys.Add("CreatorId.Name");
            e.FieldKeys.Add("CreatorId.Number");
            e.FieldKeys.Add("CreatorId.UserAccount");
            // 明细：实体标识 FEntity，属性 BillEntry
            e.FieldKeys.Add("BillEntry");
            e.FieldKeys.Add("BillEntry.Id");
            e.FieldKeys.Add("BillEntry.Seq");
            e.FieldKeys.Add("BillEntry.MaterialId");
            e.FieldKeys.Add("BillEntry.UnitId");
            e.FieldKeys.Add("BillEntry.RealQty");
            e.FieldKeys.Add("BillEntry.Qty");
            e.FieldKeys.Add("BillEntry.BaseQty");
            e.FieldKeys.Add("BillEntry.StockId");
            e.FieldKeys.Add("BillEntry.Lot");
            e.FieldKeys.Add("BillEntry.Lot_Text");
            e.FieldKeys.Add("BillEntry.ProduceDate");
            e.FieldKeys.Add("BillEntry.ExpiryDate");
            e.FieldKeys.Add("BillEntry.EntryNote");
            e.FieldKeys.Add("BillEntry.StockStatusId");
            e.FieldKeys.Add("BillEntry.StockStatusId.Name");
        }

        /// <summary>
        /// MES 接口账号下推生成的单据，创建人一般为 Administrator。
        /// 比较忽略大小写；优先 Name/Number（创建人基础资料默认会带），再兜底 UserAccount / 当前登录用户。
        /// </summary>
        private bool IsAdministratorBill(DynamicObject entity)
        {
            if (IsAdministratorText(this.Context?.UserName))
            {
                return true;
            }

            DynamicObject creator = TryGetCreator(entity);
            if (creator == null)
            {
                return false;
            }

            string[] keys = { "Name", "Number", "UserAccount", "FName", "FNumber", "FUserAccount" };
            foreach (string key in keys)
            {
                if (IsAdministratorText(TryGetText(creator, key)))
                {
                    return true;
                }
            }

            return false;
        }

        private static DynamicObject TryGetCreator(DynamicObject entity)
        {
            if (entity == null)
            {
                return null;
            }

            try
            {
                return entity["CreatorId"] as DynamicObject;
            }
            catch
            {
                return null;
            }
        }

        private static string TryGetText(DynamicObject dyn, string key)
        {
            try
            {
                object val = dyn[key];
                if (val == null)
                {
                    return string.Empty;
                }

                // Name 多为多语言 LocaleValue，ToString 即可取当前语言文本
                return Convert.ToString(val)?.Trim() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool IsAdministratorText(string text)
        {
            return !string.IsNullOrWhiteSpace(text) &&
                   string.Equals(text.Trim(), AdministratorAccount, StringComparison.OrdinalIgnoreCase);
        }

        private void SyncBatch(DynamicObject entity)
        {
            try
            {
                MesInventorySyncExecutor.SyncBatchNo(
                    this.Context,
                    this.BusinessInfo,
                    KingdeeInventoryDocType.OtherOutbound,
                    entity);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }

        private void SyncInventoryOrder(DynamicObject entity, bool skipIfSynced)
        {
            try
            {
                MesInventorySyncExecutor.SyncInventoryOrder(
                    this.Context,
                    this.BusinessInfo,
                    KingdeeInventoryDocType.OtherOutbound,
                    entity,
                    skipIfSynced);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
