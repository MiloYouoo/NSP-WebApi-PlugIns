using Newtonsoft.Json.Linq;
using NSP.Robin.WebApi.ThirdParty.MES.Bom.Dto;
using System;
using System.Collections.Generic;

namespace NSP.Robin.WebApi.ThirdParty.MES.Bom
{
    internal static class MesBomDetailParser
    {
        public static MesBomDetailSnapshot Parse(string responseJson)
        {
            if (string.IsNullOrWhiteSpace(responseJson))
            {
                throw new InvalidOperationException("MES 物料清单查询返回为空。");
            }

            try
            {
                JObject root = JObject.Parse(responseJson);
                int code = root.Value<int?>("code") ?? 0;
                if (code != 200)
                {
                    throw new InvalidOperationException(
                        "MES 物料清单查询返回异常；MES返回：" + responseJson);
                }

                JToken data = root["data"];
                if (!IsObject(data))
                {
                    throw new InvalidOperationException(
                        "MES 物料清单查询无数据；MES返回：" + responseJson);
                }

                var snapshot = new MesBomDetailSnapshot
                {
                    ProcessRouteCode = ReadNestedText(data, "processRouteSimpleVO", "code"),
                    WorkReportSopControlCode = ReadText(data["workReportSopControlCode"]),
                    InputMaterialsByMaterialCode =
                        new Dictionary<string, MesBomDetailInputMaterialSnapshot>(StringComparer.OrdinalIgnoreCase)
                };

                JArray inputMaterials = data["bomInputMaterials"] as JArray;
                if (inputMaterials == null)
                {
                    return snapshot;
                }

                foreach (JToken item in inputMaterials)
                {
                    if (!IsObject(item))
                    {
                        continue;
                    }

                    string materialCode = ReadNestedText(item, "material", "baseInfo", "code");
                    if (string.IsNullOrWhiteSpace(materialCode))
                    {
                        continue;
                    }

                    string weighingSchemeCode = ReadNestedText(item, "weighingScheme", "code");
                    string inputSopControlCode = ReadFirstInputSopControlCode(item["bomFeedingControls"] as JArray);

                    JArray lines = item["bomInputMaterialLines"] as JArray;
                    if (lines != null)
                    {
                        foreach (JToken line in lines)
                        {
                            if (!IsObject(line))
                            {
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(weighingSchemeCode))
                            {
                                weighingSchemeCode = ReadNestedText(line, "weighingScheme", "code");
                                if (string.IsNullOrWhiteSpace(weighingSchemeCode))
                                {
                                    weighingSchemeCode = ReadText(line["weighingSchemeCode"]);
                                }
                            }

                            if (string.IsNullOrWhiteSpace(inputSopControlCode))
                            {
                                inputSopControlCode = ReadFirstInputSopControlCode(
                                    line["bomFeedingControls"] as JArray);
                            }
                        }
                    }

                    snapshot.InputMaterialsByMaterialCode[materialCode] = new MesBomDetailInputMaterialSnapshot
                    {
                        WeighingSchemeCode = weighingSchemeCode,
                        InputSopControlCode = inputSopControlCode
                    };
                }

                return snapshot;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "MES 物料清单查询结果解析失败：" + ex.Message + "；MES返回：" + responseJson,
                    ex);
            }
        }

        private static string ReadFirstInputSopControlCode(JArray feedingControls)
        {
            if (feedingControls == null || feedingControls.Count == 0)
            {
                return string.Empty;
            }

            JToken first = feedingControls[0];
            if (!IsObject(first))
            {
                return string.Empty;
            }

            return ReadText(first["inputSopControlCode"]);
        }

        private static string ReadNestedText(JToken parent, params string[] path)
        {
            JToken current = parent;
            foreach (string segment in path)
            {
                if (!IsObject(current))
                {
                    return string.Empty;
                }

                current = current[segment];
            }

            return ReadText(current);
        }

        private static bool IsObject(JToken token)
        {
            return token != null && token.Type == JTokenType.Object;
        }

        private static string ReadText(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null)
            {
                return string.Empty;
            }

            if (token.Type == JTokenType.Object || token.Type == JTokenType.Array)
            {
                return string.Empty;
            }

            return token.ToString().Trim();
        }
    }
}
