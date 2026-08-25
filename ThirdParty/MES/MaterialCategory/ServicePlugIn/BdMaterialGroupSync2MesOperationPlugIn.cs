using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Metadata.EntityElement;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialCategory.ServicePlugIn
{
    /// <summary>
    /// 物料分组（BD_MATERIALGROUP）保存 Save：将分组同步至 MES。
    /// 数据分组为平台封装对象，挂在公共分组 Save 时需过滤所属业务，避免牵连供应商等其他分组。
    /// </summary>
    [HotUpdate]
    [Description("服务插件：物料分组同步MES（操作码 Save）")]
    public class BdMaterialGroupSync2MesOperationPlugIn : AbstractOperationServicePlugIn
    {
        private const string SaveOperationKey = "Save";
        private const string MaterialGroupFormId = "BD_MATERIALGROUP";
        private const string MaterialGroupTableName = "T_BD_MATERIALGROUP";
        private const string MaterialGroupTypeToken = "MATERIALGROUP";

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

            // 公共数据分组 Save 会牵连其他基础资料分组：非物料分组静默跳过。
            if (!IsMaterialGroupContext(e.DataEntitys))
            {
                return;
            }

            foreach (DynamicObject entity in e.DataEntitys)
            {
                SyncOneGroup(entity);
            }
        }

        /// <summary>
        /// 判断当前操作是否物料分组：FormId / 物理表 / 实体类型名任一命中即可。
        /// </summary>
        private bool IsMaterialGroupContext(DynamicObject[] dataEntitys)
        {
            try
            {
                string formId = this.BusinessInfo?.GetForm()?.Id;
                if (string.Equals(formId, MaterialGroupFormId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            catch
            {
                // 元数据读取失败时继续用其他依据判断
            }

            try
            {
                if (this.BusinessInfo?.Entrys != null)
                {
                    foreach (Entity entry in this.BusinessInfo.Entrys)
                    {
                        if (string.Equals(entry.TableName, MaterialGroupTableName, StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                }
            }
            catch
            {
                // 同上
            }

            foreach (DynamicObject entity in dataEntitys)
            {
                if (IsMaterialGroupEntity(entity))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsMaterialGroupEntity(DynamicObject entity)
        {
            string typeName = entity?.DynamicObjectType?.Name;
            return !string.IsNullOrEmpty(typeName)
                && typeName.IndexOf(MaterialGroupTypeToken, StringComparison.OrdinalIgnoreCase) >= 0;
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
