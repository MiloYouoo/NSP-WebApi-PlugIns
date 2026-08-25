using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto;
using System;
using System.Globalization;

namespace NSP.Robin.WebApi.ThirdParty.MES.Warehouse
{
    /// <summary>
    /// MES 仓库及仓库自定义属性接口客户端。
    /// </summary>
    internal sealed class MesWarehouseClient
    {
        private readonly MesHttpClient _httpClient = new MesHttpClient();

        public void Create(MesWarehouseImportRequest warehouse, MesWarehouseAttrFields attrFields)
        {
            ImportWarehouse(warehouse);
            CreateCustomObject(attrFields);
        }

        public void Update(MesWarehouseUpdateRequest warehouse, MesWarehouseAttrFields attrFields)
        {
            UpdateWarehouse(warehouse);
            UpdateCustomObject(attrFields);
        }

        private void ImportWarehouse(MesWarehouseImportRequest warehouse)
        {
            string body = JsonConvert.SerializeObject(warehouse);
            _httpClient.PostWithAccessToken(
                MesWarehouseApiConfig.ImportUrl,
                body,
                "MES 仓库同步失败",
                includePayloadInError: true);
        }

        private void UpdateWarehouse(MesWarehouseUpdateRequest warehouse)
        {
            string body = JsonConvert.SerializeObject(warehouse);
            _httpClient.PostWithAccessToken(
                MesWarehouseApiConfig.UpdateUrl,
                body,
                "MES 仓库修改失败",
                includePayloadInError: true);
        }

        private void CreateCustomObject(MesWarehouseAttrFields attrFields)
        {
            MesWarehouseAttrRequest request = MesWarehouseMapper.BuildAttrRequest(attrFields);
            string body = JsonConvert.SerializeObject(request);
            _httpClient.PostWithAccessToken(
                MesWarehouseApiConfig.CustomObjectCreateUrl,
                body,
                "MES 仓库管理系统字段同步失败",
                includePayloadInError: true);
        }

        private void UpdateCustomObject(MesWarehouseAttrFields attrFields)
        {
            string warehouseCode = attrFields?.MainField;
            if (string.IsNullOrWhiteSpace(warehouseCode))
            {
                throw new InvalidOperationException("仓库编码为空，无法查询 MES 自定义对象 instanceId。");
            }

            string instanceId = ResolveCustomObjectInstanceId(warehouseCode.Trim());
            MesWarehouseAttrUpdateRequest request =
                MesWarehouseMapper.BuildAttrUpdateRequest(attrFields, instanceId);
            string body = JsonConvert.SerializeObject(request);
            _httpClient.PostWithAccessToken(
                MesWarehouseApiConfig.CustomObjectUpdateUrl,
                body,
                "MES 仓库管理系统字段修改失败",
                includePayloadInError: true);
        }

        private string ResolveCustomObjectInstanceId(string warehouseCode)
        {
            MesWarehouseCustomObjectListRequest listRequest =
                MesWarehouseMapper.BuildCustomObjectListRequest(warehouseCode);
            string listBody = JsonConvert.SerializeObject(listRequest);
            string responseText = _httpClient.PostWithAccessTokenRaw(
                MesWarehouseApiConfig.CustomObjectListUrl,
                listBody,
                "MES 仓库管理系统字段查询失败",
                includePayloadInError: true);

            MesWarehouseCustomObjectListResponse response =
                JsonConvert.DeserializeObject<MesWarehouseCustomObjectListResponse>(responseText);
            if (response?.Data?.List == null || response.Data.List.Count == 0)
            {
                throw new InvalidOperationException(
                    "未找到仓库自定义对象 instanceId，warehouseCode=" + warehouseCode);
            }

            long instanceId = response.Data.List[0].InstanceId;
            if (instanceId <= 0)
            {
                throw new InvalidOperationException(
                    "仓库自定义对象 instanceId 无效，warehouseCode=" + warehouseCode);
            }

            return instanceId.ToString(CultureInfo.InvariantCulture);
        }
    }
}
