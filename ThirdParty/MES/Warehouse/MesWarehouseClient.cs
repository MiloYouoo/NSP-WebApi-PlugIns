using Newtonsoft.Json;
using NSP.Robin.WebApi.ThirdParty.MES.Common;
using NSP.Robin.WebApi.ThirdParty.MES.Common.Dto;
using NSP.Robin.WebApi.ThirdParty.MES.Warehouse.Dto;
using System;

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

        public void Update(MesWarehouseImportRequest warehouse, MesWarehouseAttrFields attrFields)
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
                "MES 仓库同步失败");
        }

        private void UpdateWarehouse(MesWarehouseImportRequest warehouse)
        {
            EnsureConfigured(
                MesWarehouseApiConfig.UpdateUrl,
                "MES 仓库修改接口地址尚未配置，请联系管理员补充 UpdateUrl。");

            string body = JsonConvert.SerializeObject(warehouse);
            _httpClient.PostWithAccessToken(
                MesWarehouseApiConfig.UpdateUrl,
                body,
                "MES 仓库修改失败");
        }

        private void CreateCustomObject(MesWarehouseAttrFields attrFields)
        {
            MesWarehouseAttrRequest request = MesWarehouseMapper.BuildAttrRequest(attrFields);
            string body = JsonConvert.SerializeObject(request);
            _httpClient.PostWithAccessToken(
                MesWarehouseApiConfig.CustomObjectCreateUrl,
                body,
                "MES 仓库管理系统字段同步失败");
        }

        private void UpdateCustomObject(MesWarehouseAttrFields attrFields)
        {
            EnsureConfigured(
                MesWarehouseApiConfig.CustomObjectUpdateUrl,
                "MES 仓库管理系统字段修改接口地址尚未配置，请联系管理员补充 CustomObjectUpdateUrl。");

            MesWarehouseAttrRequest request = MesWarehouseMapper.BuildAttrRequest(attrFields);
            string body = JsonConvert.SerializeObject(request);
            _httpClient.PostWithAccessToken(
                MesWarehouseApiConfig.CustomObjectUpdateUrl,
                body,
                "MES 仓库管理系统字段修改失败");
        }

        private static void EnsureConfigured(string url, string message)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new InvalidOperationException(message);
            }
        }
    }
}
