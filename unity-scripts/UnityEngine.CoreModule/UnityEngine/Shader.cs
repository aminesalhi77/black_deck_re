using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine;

[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Shaders/Shader.h")]
[NativeHeader("Runtime/Shaders/ShaderNameRegistry.h")]
[NativeHeader("Runtime/Shaders/GpuPrograms/ShaderVariantCollection.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Misc/ResourceManager.h")]
public sealed class Shader : Object
{
	[Obsolete("Use Graphics.activeTier instead (UnityUpgradable) -> UnityEngine.Graphics.activeTier", false)]
	public static ShaderHardwareTier globalShaderHardwareTier
	{
		get
		{
			return ShaderHardwareTier.Tier1;
		}
		set
		{
		}
	}

	[NativeProperty("MaxChunksRuntimeOverride")]
	public static int maximumChunksOverride
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[NativeProperty("MaximumShaderLOD")]
	public int maximumLOD
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[NativeProperty("GlobalMaximumShaderLOD")]
	public static int globalMaximumLOD
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool isSupported
	{
		[NativeMethod("IsSupported")]
		get
		{
			return false;
		}
	}

	public static string globalRenderPipeline
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static GlobalKeyword[] enabledGlobalKeywords => null;

	public static GlobalKeyword[] globalKeywords => null;

	public LocalKeywordSpace keywordSpace => default;

	public int renderQueue
	{
		[FreeFunction("ShaderScripting::GetRenderQueue", HasExplicitThis = true)]
		get
		{
			return 0;
		}
	}

	internal DisableBatchingType disableBatching
	{
		[FreeFunction("ShaderScripting::GetDisableBatchingType", HasExplicitThis = true)]
		get
		{
			return DisableBatchingType.False;
		}
	}

	public int passCount
	{
		[FreeFunction(Name = "ShaderScripting::GetPassCount", HasExplicitThis = true)]
		get
		{
			return 0;
		}
	}

	public int subshaderCount
	{
		[FreeFunction(Name = "ShaderScripting::GetSubshaderCount", HasExplicitThis = true)]
		get
		{
			return 0;
		}
	}

	public static Shader Find(string name)
	{
		return null;
	}

	[FreeFunction("GetBuiltinResource<Shader>")]
	internal static Shader FindBuiltin(string name)
	{
		return null;
	}

	[FreeFunction("keywords::GetEnabledGlobalKeywords")]
	internal static GlobalKeyword[] GetEnabledGlobalKeywords()
	{
		return null;
	}

	[FreeFunction("keywords::GetAllGlobalKeywords")]
	internal static GlobalKeyword[] GetAllGlobalKeywords()
	{
		return null;
	}

	[FreeFunction("ShaderScripting::EnableKeyword")]
	public static void EnableKeyword(string keyword)
	{
	}

	[FreeFunction("ShaderScripting::DisableKeyword")]
	public static void DisableKeyword(string keyword)
	{
	}

	[FreeFunction("ShaderScripting::IsKeywordEnabled")]
	public static bool IsKeywordEnabled(string keyword)
	{
		return false;
	}

	[FreeFunction("ShaderScripting::EnableKeyword")]
	internal static void EnableKeywordFast(GlobalKeyword keyword)
	{
	}

	[FreeFunction("ShaderScripting::DisableKeyword")]
	internal static void DisableKeywordFast(GlobalKeyword keyword)
	{
	}

	[FreeFunction("ShaderScripting::SetKeyword")]
	internal static void SetKeywordFast(GlobalKeyword keyword, bool value)
	{
	}

	[FreeFunction("ShaderScripting::IsKeywordEnabled")]
	internal static bool IsKeywordEnabledFast(GlobalKeyword keyword)
	{
		return false;
	}

	public static void EnableKeyword(in GlobalKeyword keyword)
	{
	}

	public static void DisableKeyword(in GlobalKeyword keyword)
	{
	}

	public static void SetKeyword(in GlobalKeyword keyword, bool value)
	{
	}

	public static bool IsKeywordEnabled(in GlobalKeyword keyword)
	{
		return false;
	}

	[FreeFunction]
	public static void WarmupAllShaders()
	{
	}

	[FreeFunction("ShaderScripting::TagToID")]
	internal static int TagToID(string name)
	{
		return 0;
	}

	[FreeFunction("ShaderScripting::IDToTag")]
	internal static string IDToTag(int name)
	{
		return null;
	}

	[FreeFunction(Name = "ShaderScripting::PropertyToID", IsThreadSafe = true)]
	public static int PropertyToID(string name)
	{
		return 0;
	}

	public Shader GetDependency(string name)
	{
		return null;
	}

	[FreeFunction(Name = "ShaderScripting::GetPassCountInSubshader", HasExplicitThis = true)]
	public int GetPassCountInSubshader(int subshaderIndex)
	{
		return 0;
	}

	public ShaderTagId FindPassTagValue(int passIndex, ShaderTagId tagName)
	{
		return default;
	}

	public ShaderTagId FindPassTagValue(int subshaderIndex, int passIndex, ShaderTagId tagName)
	{
		return default;
	}

	public ShaderTagId FindSubshaderTagValue(int subshaderIndex, ShaderTagId tagName)
	{
		return default;
	}

	[FreeFunction(Name = "ShaderScripting::FindPassTagValue", HasExplicitThis = true)]
	private int Internal_FindPassTagValue(int passIndex, int tagName)
	{
		return 0;
	}

	[FreeFunction(Name = "ShaderScripting::FindPassTagValue", HasExplicitThis = true)]
	private int Internal_FindPassTagValueInSubShader(int subShaderIndex, int passIndex, int tagName)
	{
		return 0;
	}

	[FreeFunction(Name = "ShaderScripting::FindSubshaderTagValue", HasExplicitThis = true)]
	private int Internal_FindSubshaderTagValue(int subShaderIndex, int tagName)
	{
		return 0;
	}

	[FreeFunction("ShaderScripting::SetGlobalInt")]
	private static void SetGlobalIntImpl(int name, int value)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalFloat")]
	private static void SetGlobalFloatImpl(int name, float value)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalVector")]
	private static void SetGlobalVectorImpl(int name, Vector4 value)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalMatrix")]
	private static void SetGlobalMatrixImpl(int name, Matrix4x4 value)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalTexture")]
	private static void SetGlobalTextureImpl(int name, Texture value)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalRenderTexture")]
	private static void SetGlobalRenderTextureImpl(int name, RenderTexture value, RenderTextureSubElement element)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalBuffer")]
	private static void SetGlobalBufferImpl(int name, ComputeBuffer value)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalBuffer")]
	private static void SetGlobalGraphicsBufferImpl(int name, GraphicsBuffer value)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalConstantBuffer")]
	private static void SetGlobalConstantBufferImpl(int name, ComputeBuffer value, int offset, int size)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalConstantBuffer")]
	private static void SetGlobalConstantGraphicsBufferImpl(int name, GraphicsBuffer value, int offset, int size)
	{
	}

	[FreeFunction("ShaderScripting::GetGlobalInt")]
	private static int GetGlobalIntImpl(int name)
	{
		return 0;
	}

	[FreeFunction("ShaderScripting::GetGlobalFloat")]
	private static float GetGlobalFloatImpl(int name)
	{
		return 0f;
	}

	[FreeFunction("ShaderScripting::GetGlobalVector")]
	private static Vector4 GetGlobalVectorImpl(int name)
	{
		return default;
	}

	[FreeFunction("ShaderScripting::GetGlobalMatrix")]
	private static Matrix4x4 GetGlobalMatrixImpl(int name)
	{
		return default;
	}

	[FreeFunction("ShaderScripting::GetGlobalTexture")]
	private static Texture GetGlobalTextureImpl(int name)
	{
		return null;
	}

	[FreeFunction("ShaderScripting::SetGlobalFloatArray")]
	private static void SetGlobalFloatArrayImpl(int name, float[] values, int count)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalVectorArray")]
	private static void SetGlobalVectorArrayImpl(int name, Vector4[] values, int count)
	{
	}

	[FreeFunction("ShaderScripting::SetGlobalMatrixArray")]
	private static void SetGlobalMatrixArrayImpl(int name, Matrix4x4[] values, int count)
	{
	}

	[FreeFunction("ShaderScripting::GetGlobalFloatArray")]
	private static float[] GetGlobalFloatArrayImpl(int name)
	{
		return null;
	}

	[FreeFunction("ShaderScripting::GetGlobalVectorArray")]
	private static Vector4[] GetGlobalVectorArrayImpl(int name)
	{
		return null;
	}

	[FreeFunction("ShaderScripting::GetGlobalMatrixArray")]
	private static Matrix4x4[] GetGlobalMatrixArrayImpl(int name)
	{
		return null;
	}

	[FreeFunction("ShaderScripting::GetGlobalFloatArrayCount")]
	private static int GetGlobalFloatArrayCountImpl(int name)
	{
		return 0;
	}

	[FreeFunction("ShaderScripting::GetGlobalVectorArrayCount")]
	private static int GetGlobalVectorArrayCountImpl(int name)
	{
		return 0;
	}

	[FreeFunction("ShaderScripting::GetGlobalMatrixArrayCount")]
	private static int GetGlobalMatrixArrayCountImpl(int name)
	{
		return 0;
	}

	[FreeFunction("ShaderScripting::ExtractGlobalFloatArray")]
	private static void ExtractGlobalFloatArrayImpl(int name, [Out] float[] val)
	{
	}

	[FreeFunction("ShaderScripting::ExtractGlobalVectorArray")]
	private static void ExtractGlobalVectorArrayImpl(int name, [Out] Vector4[] val)
	{
	}

	[FreeFunction("ShaderScripting::ExtractGlobalMatrixArray")]
	private static void ExtractGlobalMatrixArrayImpl(int name, [Out] Matrix4x4[] val)
	{
	}

	private static void SetGlobalFloatArray(int name, float[] values, int count)
	{
	}

	private static void SetGlobalVectorArray(int name, Vector4[] values, int count)
	{
	}

	private static void SetGlobalMatrixArray(int name, Matrix4x4[] values, int count)
	{
	}

	private static void ExtractGlobalFloatArray(int name, List<float> values)
	{
	}

	private static void ExtractGlobalVectorArray(int name, List<Vector4> values)
	{
	}

	private static void ExtractGlobalMatrixArray(int name, List<Matrix4x4> values)
	{
	}

	public static void SetGlobalInt(string name, int value)
	{
	}

	public static void SetGlobalInt(int nameID, int value)
	{
	}

	public static void SetGlobalFloat(string name, float value)
	{
	}

	public static void SetGlobalFloat(int nameID, float value)
	{
	}

	public static void SetGlobalInteger(string name, int value)
	{
	}

	public static void SetGlobalInteger(int nameID, int value)
	{
	}

	public static void SetGlobalVector(string name, Vector4 value)
	{
	}

	public static void SetGlobalVector(int nameID, Vector4 value)
	{
	}

	public static void SetGlobalColor(string name, Color value)
	{
	}

	public static void SetGlobalColor(int nameID, Color value)
	{
	}

	public static void SetGlobalMatrix(string name, Matrix4x4 value)
	{
	}

	public static void SetGlobalMatrix(int nameID, Matrix4x4 value)
	{
	}

	public static void SetGlobalTexture(string name, Texture value)
	{
	}

	public static void SetGlobalTexture(int nameID, Texture value)
	{
	}

	public static void SetGlobalTexture(string name, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public static void SetGlobalTexture(int nameID, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public static void SetGlobalBuffer(string name, ComputeBuffer value)
	{
	}

	public static void SetGlobalBuffer(int nameID, ComputeBuffer value)
	{
	}

	public static void SetGlobalBuffer(string name, GraphicsBuffer value)
	{
	}

	public static void SetGlobalBuffer(int nameID, GraphicsBuffer value)
	{
	}

	public static void SetGlobalConstantBuffer(string name, ComputeBuffer value, int offset, int size)
	{
	}

	public static void SetGlobalConstantBuffer(int nameID, ComputeBuffer value, int offset, int size)
	{
	}

	public static void SetGlobalConstantBuffer(string name, GraphicsBuffer value, int offset, int size)
	{
	}

	public static void SetGlobalConstantBuffer(int nameID, GraphicsBuffer value, int offset, int size)
	{
	}

	public static void SetGlobalFloatArray(string name, List<float> values)
	{
	}

	public static void SetGlobalFloatArray(int nameID, List<float> values)
	{
	}

	public static void SetGlobalFloatArray(string name, float[] values)
	{
	}

	public static void SetGlobalFloatArray(int nameID, float[] values)
	{
	}

	public static void SetGlobalVectorArray(string name, List<Vector4> values)
	{
	}

	public static void SetGlobalVectorArray(int nameID, List<Vector4> values)
	{
	}

	public static void SetGlobalVectorArray(string name, Vector4[] values)
	{
	}

	public static void SetGlobalVectorArray(int nameID, Vector4[] values)
	{
	}

	public static void SetGlobalMatrixArray(string name, List<Matrix4x4> values)
	{
	}

	public static void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values)
	{
	}

	public static void SetGlobalMatrixArray(string name, Matrix4x4[] values)
	{
	}

	public static void SetGlobalMatrixArray(int nameID, Matrix4x4[] values)
	{
	}

	public static int GetGlobalInt(string name)
	{
		return 0;
	}

	public static int GetGlobalInt(int nameID)
	{
		return 0;
	}

	public static float GetGlobalFloat(string name)
	{
		return 0f;
	}

	public static float GetGlobalFloat(int nameID)
	{
		return 0f;
	}

	public static int GetGlobalInteger(string name)
	{
		return 0;
	}

	public static int GetGlobalInteger(int nameID)
	{
		return 0;
	}

	public static Vector4 GetGlobalVector(string name)
	{
		return default;
	}

	public static Vector4 GetGlobalVector(int nameID)
	{
		return default;
	}

	public static Color GetGlobalColor(string name)
	{
		return default;
	}

	public static Color GetGlobalColor(int nameID)
	{
		return default;
	}

	public static Matrix4x4 GetGlobalMatrix(string name)
	{
		return default;
	}

	public static Matrix4x4 GetGlobalMatrix(int nameID)
	{
		return default;
	}

	public static Texture GetGlobalTexture(string name)
	{
		return null;
	}

	public static Texture GetGlobalTexture(int nameID)
	{
		return null;
	}

	public static float[] GetGlobalFloatArray(string name)
	{
		return null;
	}

	public static float[] GetGlobalFloatArray(int nameID)
	{
		return null;
	}

	public static Vector4[] GetGlobalVectorArray(string name)
	{
		return null;
	}

	public static Vector4[] GetGlobalVectorArray(int nameID)
	{
		return null;
	}

	public static Matrix4x4[] GetGlobalMatrixArray(string name)
	{
		return null;
	}

	public static Matrix4x4[] GetGlobalMatrixArray(int nameID)
	{
		return null;
	}

	public static void GetGlobalFloatArray(string name, List<float> values)
	{
	}

	public static void GetGlobalFloatArray(int nameID, List<float> values)
	{
	}

	public static void GetGlobalVectorArray(string name, List<Vector4> values)
	{
	}

	public static void GetGlobalVectorArray(int nameID, List<Vector4> values)
	{
	}

	public static void GetGlobalMatrixArray(string name, List<Matrix4x4> values)
	{
	}

	public static void GetGlobalMatrixArray(int nameID, List<Matrix4x4> values)
	{
	}

	private Shader()
	{
	}

	[FreeFunction("ShaderScripting::GetPropertyName")]
	private static string GetPropertyName([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return null;
	}

	[FreeFunction("ShaderScripting::GetPropertyNameId")]
	private static int GetPropertyNameId([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return 0;
	}

	[FreeFunction("ShaderScripting::GetPropertyType")]
	private static ShaderPropertyType GetPropertyType([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return ShaderPropertyType.Color;
	}

	[FreeFunction("ShaderScripting::GetPropertyDescription")]
	private static string GetPropertyDescription([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return null;
	}

	[FreeFunction("ShaderScripting::GetPropertyFlags")]
	private static ShaderPropertyFlags GetPropertyFlags([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return ShaderPropertyFlags.None;
	}

	[FreeFunction("ShaderScripting::GetPropertyAttributes")]
	private static string[] GetPropertyAttributes([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return null;
	}

	[FreeFunction("ShaderScripting::GetPropertyDefaultIntValue")]
	private static int GetPropertyDefaultIntValue([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return 0;
	}

	[FreeFunction("ShaderScripting::GetPropertyDefaultValue")]
	private static Vector4 GetPropertyDefaultValue([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return default;
	}

	[FreeFunction("ShaderScripting::GetPropertyTextureDimension")]
	private static TextureDimension GetPropertyTextureDimension([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return TextureDimension.None;
	}

	[FreeFunction("ShaderScripting::GetPropertyTextureDefaultName")]
	private static string GetPropertyTextureDefaultName([NotNull("ArgumentNullException")] Shader shader, int propertyIndex)
	{
		return null;
	}

	[FreeFunction("ShaderScripting::FindTextureStack")]
	private static bool FindTextureStackImpl([NotNull("ArgumentNullException")] Shader s, int propertyIdx, out string stackName, out int layerIndex)
	{
		stackName = null;
		layerIndex = default;
		return false;
	}

	private static void CheckPropertyIndex(Shader s, int propertyIndex)
	{
	}

	public int GetPropertyCount()
	{
		return 0;
	}

	public int FindPropertyIndex(string propertyName)
	{
		return 0;
	}

	public string GetPropertyName(int propertyIndex)
	{
		return null;
	}

	public int GetPropertyNameId(int propertyIndex)
	{
		return 0;
	}

	public ShaderPropertyType GetPropertyType(int propertyIndex)
	{
		return ShaderPropertyType.Color;
	}

	public string GetPropertyDescription(int propertyIndex)
	{
		return null;
	}

	public ShaderPropertyFlags GetPropertyFlags(int propertyIndex)
	{
		return ShaderPropertyFlags.None;
	}

	public string[] GetPropertyAttributes(int propertyIndex)
	{
		return null;
	}

	public float GetPropertyDefaultFloatValue(int propertyIndex)
	{
		return 0f;
	}

	public Vector4 GetPropertyDefaultVectorValue(int propertyIndex)
	{
		return default;
	}

	public Vector2 GetPropertyRangeLimits(int propertyIndex)
	{
		return default;
	}

	public int GetPropertyDefaultIntValue(int propertyIndex)
	{
		return 0;
	}

	public TextureDimension GetPropertyTextureDimension(int propertyIndex)
	{
		return TextureDimension.None;
	}

	public string GetPropertyTextureDefaultName(int propertyIndex)
	{
		return null;
	}

	public bool FindTextureStack(int propertyIndex, out string stackName, out int layerIndex)
	{
		stackName = null;
		layerIndex = default;
		return false;
	}

	[SpecialName]
	private void get_keywordSpace_Injected(out LocalKeywordSpace ret)
	{
		ret = default;
	}

	private static void EnableKeywordFast_Injected(ref GlobalKeyword keyword)
	{
	}

	private static void DisableKeywordFast_Injected(ref GlobalKeyword keyword)
	{
	}

	private static void SetKeywordFast_Injected(ref GlobalKeyword keyword, bool value)
	{
	}

	private static bool IsKeywordEnabledFast_Injected(ref GlobalKeyword keyword)
	{
		return false;
	}

	private static void SetGlobalVectorImpl_Injected(int name, ref Vector4 value)
	{
	}

	private static void SetGlobalMatrixImpl_Injected(int name, ref Matrix4x4 value)
	{
	}

	private static void GetGlobalVectorImpl_Injected(int name, out Vector4 ret)
	{
		ret = default;
	}

	private static void GetGlobalMatrixImpl_Injected(int name, out Matrix4x4 ret)
	{
		ret = default;
	}

	private static void GetPropertyDefaultValue_Injected(Shader shader, int propertyIndex, out Vector4 ret)
	{
		ret = default;
	}
}
