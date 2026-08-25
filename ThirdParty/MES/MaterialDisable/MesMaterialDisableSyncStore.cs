using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;

namespace NSP.Robin.WebApi.ThirdParty.MES.MaterialDisable
{
    /// <summary>物料禁用同步所需库表读取。</summary>
    internal static class MesMaterialDisableSyncStore
    {
        public const string MesSyncedField = "F_NSP_MES";

        public static string LoadMaterialNumber(Context ctx, string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                throw new System.InvalidOperationException("物料内码为空。");
            }

            string sql = string.Format(
                "SELECT FNUMBER AS MesNumber FROM T_BD_MATERIAL WHERE FMATERIALID = {0}",
                materialId);
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(ctx, sql);
            if (rows == null || rows.Count == 0)
            {
                throw new System.InvalidOperationException("未找到物料数据，FMATERIALID=" + materialId);
            }

            return rows[0]["MesNumber"]?.ToString()?.Trim() ?? string.Empty;
        }

        public static bool IsSynced(Context ctx, string materialId)
        {
            if (string.IsNullOrWhiteSpace(materialId))
            {
                return false;
            }

            string sql = string.Format(
                "SELECT {0} AS MesSynced FROM T_BD_MATERIAL WHERE FMATERIALID = {1}",
                MesSyncedField,
                materialId);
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
    }
}
