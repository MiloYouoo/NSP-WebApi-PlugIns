using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using NSP.Robin.WebApi.ThirdParty.MES.MaterialDisable.Dto;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialDisable
{
    /// <summary>金蝶物料启用/禁用同步 MES 的执行逻辑。</summary>
    internal static class MesMaterialDisableSyncExecutor
    {
        private static readonly MesMaterialDisableClient DisableClient = new MesMaterialDisableClient();

        public static void DisableMaterial(Context ctx, string materialId)
        {
            UpdateMaterialEnableFlag(
                ctx,
                materialId,
                MesMaterialDisableApiConfig.DisableEnableFlag,
                "MES 物料禁用同步失败");
        }

        public static void EnableMaterial(Context ctx, string materialId)
        {
            UpdateMaterialEnableFlag(
                ctx,
                materialId,
                MesMaterialDisableApiConfig.EnableEnableFlag,
                "MES 物料反禁用同步失败");
        }

        private static void UpdateMaterialEnableFlag(
            Context ctx,
            string materialId,
            int enableFlag,
            string failurePrefix)
        {
            ValidateMaterialId(materialId);

            if (!MesMaterialDisableSyncStore.IsSynced(ctx, materialId))
            {
                return;
            }

            string materialNumber = MesMaterialDisableSyncStore.LoadMaterialNumber(ctx, materialId);
            if (string.IsNullOrWhiteSpace(materialNumber))
            {
                throw new InvalidOperationException("物料编码不能为空，FMATERIALID=" + materialId);
            }

            var request = new MesMaterialDisableRequest
            {
                Codes = new List<string> { materialNumber },
                EnableFlag = enableFlag
            };
            DisableClient.UpdateEnableFlag(request, failurePrefix);
        }

        public static string GetMaterialId(DynamicObject entity)
        {
            if (entity == null)
            {
                return string.Empty;
            }

            string[] keys = { "Id", "id", "FMATERIALID", "MaterialId" };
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

        private static void ValidateMaterialId(string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId) || !Regex.IsMatch(materialId, @"^\d+$"))
            {
                throw new InvalidOperationException("物料内码无效：" + materialId);
            }
        }
    }
}
