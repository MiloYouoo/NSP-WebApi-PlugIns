using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory.ServicePlugIn
{
    /// <summary>
    /// 物料分组（BD_MATERIALGROUP）保存 Save：将分组同步至 MES。
    /// 数据分组为平台封装对象，不支持自定义字段，保存即触发同步。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：物料分组同步MES（操作码 Save）")]
    public class BdMaterialGroupSync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SaveOperationKey = "Save";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            e.FieldKeys.Add("Id");
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            if (!string.Equals(FormOperation.Operation, SaveOperationKey, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (e.DataEntitys == null || e.DataEntitys.Length == 0)
            {
                return;
            }

            foreach (DynamicObject entity in e.DataEntitys)
            {
                SyncOneGroup(entity);
            }
        }

        private void SyncOneGroup(DynamicObject entity)
        {
            string groupId = MesMaterialCategoryMapper.GetGroupId(entity);
            if (string.IsNullOrWhiteSpace(groupId) || !Regex.IsMatch(groupId, @"^\d+$"))
            {
                throw new KDBusinessException("", "无法获取物料分组内码。");
            }

            try
            {
                MesMaterialCategorySyncExecutor.SyncGroup(this.Context, groupId);
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
