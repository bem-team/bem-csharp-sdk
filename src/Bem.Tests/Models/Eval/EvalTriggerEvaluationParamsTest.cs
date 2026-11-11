using System;
using System.Collections.Generic;
using Bem.Models.Eval;
using Bem.Models.Workflows;

namespace Bem.Tests.Models.Eval;

public class EvalTriggerEvaluationParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EvalTriggerEvaluationParams
        {
            TransformationIds = ["tr_01HXAB...", "tr_01HXCD..."],
            EvaluationFunctionVersion = new()
            {
                ID = "id",
                Name = "name",
                VersionNum = 0,
            },
        };

        List<string> expectedTransformationIds = ["tr_01HXAB...", "tr_01HXCD..."];
        FunctionVersionIdentifier expectedEvaluationFunctionVersion = new()
        {
            ID = "id",
            Name = "name",
            VersionNum = 0,
        };

        Assert.Equal(expectedTransformationIds.Count, parameters.TransformationIds.Count);
        for (int i = 0; i < expectedTransformationIds.Count; i++)
        {
            Assert.Equal(expectedTransformationIds[i], parameters.TransformationIds[i]);
        }
        Assert.Equal(expectedEvaluationFunctionVersion, parameters.EvaluationFunctionVersion);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new EvalTriggerEvaluationParams
        {
            TransformationIds = ["tr_01HXAB...", "tr_01HXCD..."],
        };

        Assert.Null(parameters.EvaluationFunctionVersion);
        Assert.False(parameters.RawBodyData.ContainsKey("evaluationFunctionVersion"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new EvalTriggerEvaluationParams
        {
            TransformationIds = ["tr_01HXAB...", "tr_01HXCD..."],

            // Null should be interpreted as omitted for these properties
            EvaluationFunctionVersion = null,
        };

        Assert.Null(parameters.EvaluationFunctionVersion);
        Assert.False(parameters.RawBodyData.ContainsKey("evaluationFunctionVersion"));
    }

    [Fact]
    public void Url_Works()
    {
        EvalTriggerEvaluationParams parameters = new()
        {
            TransformationIds = ["tr_01HXAB...", "tr_01HXCD..."],
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.bem.ai/v3/eval"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EvalTriggerEvaluationParams
        {
            TransformationIds = ["tr_01HXAB...", "tr_01HXCD..."],
            EvaluationFunctionVersion = new()
            {
                ID = "id",
                Name = "name",
                VersionNum = 0,
            },
        };

        EvalTriggerEvaluationParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
