using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// The SDF evaluator is inlined at every call site, and FXC time grows much
/// faster than the inlined size. An oversized variant exceeds Unity's shader
/// compiler timeout and fails player builds, so its size is guarded here.
/// </summary>
public sealed class NowSdfShaderCompileTests
{
    // The stock fragment program is about 3,200 instructions, the duplicated one
    // that broke builds about 34,000 (roughly 1 MB).
    const int MaxFragmentBytes = 250000;

    static readonly string[] NoKeywords = Array.Empty<string>();
    static readonly string[] CanvasKeywords = { "INSTANCING_ON", "UNITY_UI_CLIP_RECT", "UNITY_UI_ALPHACLIP" };

    [TestCase("Assets/NowUI/Extensions/Sdf/NowSdf.shader")]
    [TestCase("Assets/NowUI/Extensions/Sdf/Examples/NowSdfAurora.shader")]
    [TestCase("Assets/NowUI/Extensions/Sdf/Examples/NowSdfPaperCutout.shader")]
    [TestCase("Assets/NowUI/Extensions/Sdf/Examples/NowSdfTopographic.shader")]
    public void SdfFragmentCompilesSmallAndWithoutWarningsForD3D11(string assetPath)
    {
        if (Application.platform != RuntimePlatform.WindowsEditor)
            Assert.Ignore("FXC is only available in the Windows Editor.");

        var shader = AssetDatabase.LoadAssetAtPath<Shader>(assetPath);
        Assert.That(shader, Is.Not.Null, assetPath);
        var pass = ShaderUtil.GetShaderData(shader).GetSubshader(0).GetPass(0);

        foreach (string[] keywords in new[] { NoKeywords, CanvasKeywords })
        {
            var variant = pass.CompileVariant(
                ShaderType.Fragment,
                keywords,
                ShaderCompilerPlatform.D3D,
                BuildTarget.StandaloneWindows64);
            string messages = string.Join("\n", variant.Messages.Select(m => $"{m.file}({m.line}): {m.message}"));

            Assert.That(variant.Success, Is.True, messages);
            Assert.That(variant.Messages, Is.Empty, messages);
            Assert.That(variant.ShaderData.Length, Is.LessThan(MaxFragmentBytes));
        }
    }
}
