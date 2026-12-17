using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/Material.h")]
public class Material : Object
{
	public Shader shader
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Color color
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Texture mainTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2 mainTextureOffset
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 mainTextureScale
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int renderQueue
	{
		[NativeName("GetActualRenderQueue")]
		get
		{
			return 0;
		}
		[NativeName("SetCustomRenderQueue")]
		set
		{
		}
	}

	internal int rawRenderQueue
	{
		[NativeName("GetCustomRenderQueue")]
		get
		{
			return 0;
		}
	}

	public LocalKeyword[] enabledKeywords
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public MaterialGlobalIlluminationFlags globalIlluminationFlags
	{
		get
		{
			return MaterialGlobalIlluminationFlags.None;
		}
		set
		{
		}
	}

	public bool doubleSidedGI
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[NativeProperty("EnableInstancingVariants")]
	public bool enableInstancing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int passCount
	{
		[NativeName("GetShader()->GetPassCount")]
		get
		{
			return 0;
		}
	}

	public string[] shaderKeywords
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[Obsolete("Creating materials from shader source string will be removed in the future. Use Shader assets instead.", false)]
	public static Material Create(string scriptContents)
	{
		return null;
	}

	[FreeFunction("MaterialScripting::CreateWithShader")]
	private static void CreateWithShader([Writable] Material self, [NotNull("ArgumentNullException")] Shader shader)
	{
	}

	[FreeFunction("MaterialScripting::CreateWithMaterial")]
	private static void CreateWithMaterial([Writable] Material self, [NotNull("ArgumentNullException")] Material source)
	{
	}

	[FreeFunction("MaterialScripting::CreateWithString")]
	private static void CreateWithString([Writable] Material self)
	{
	}

	public Material(Shader shader)
	{
	}

	[RequiredByNativeCode]
	public Material(Material source)
	{
	}

	[Obsolete("Creating materials from shader source string is no longer supported. Use Shader assets instead.", false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Material(string contents)
	{
	}

	internal static Material GetDefaultMaterial()
	{
		return null;
	}

	internal static Material GetDefaultParticleMaterial()
	{
		return null;
	}

	internal static Material GetDefaultLineMaterial()
	{
		return null;
	}

	[NativeName("GetFirstPropertyNameIdByAttributeFromScript")]
	private int GetFirstPropertyNameIdByAttribute(ShaderPropertyFlags attributeFlag)
	{
		return 0;
	}

	[NativeName("HasPropertyFromScript")]
	public bool HasProperty(int nameID)
	{
		return false;
	}

	public bool HasProperty(string name)
	{
		return false;
	}

	[NativeName("HasFloatFromScript")]
	private bool HasFloatImpl(int name)
	{
		return false;
	}

	public bool HasFloat(string name)
	{
		return false;
	}

	public bool HasFloat(int nameID)
	{
		return false;
	}

	public bool HasInt(string name)
	{
		return false;
	}

	public bool HasInt(int nameID)
	{
		return false;
	}

	[NativeName("HasIntegerFromScript")]
	private bool HasIntImpl(int name)
	{
		return false;
	}

	public bool HasInteger(string name)
	{
		return false;
	}

	public bool HasInteger(int nameID)
	{
		return false;
	}

	[NativeName("HasTextureFromScript")]
	private bool HasTextureImpl(int name)
	{
		return false;
	}

	public bool HasTexture(string name)
	{
		return false;
	}

	public bool HasTexture(int nameID)
	{
		return false;
	}

	[NativeName("HasMatrixFromScript")]
	private bool HasMatrixImpl(int name)
	{
		return false;
	}

	public bool HasMatrix(string name)
	{
		return false;
	}

	public bool HasMatrix(int nameID)
	{
		return false;
	}

	[NativeName("HasVectorFromScript")]
	private bool HasVectorImpl(int name)
	{
		return false;
	}

	public bool HasVector(string name)
	{
		return false;
	}

	public bool HasVector(int nameID)
	{
		return false;
	}

	public bool HasColor(string name)
	{
		return false;
	}

	public bool HasColor(int nameID)
	{
		return false;
	}

	[NativeName("HasBufferFromScript")]
	private bool HasBufferImpl(int name)
	{
		return false;
	}

	public bool HasBuffer(string name)
	{
		return false;
	}

	public bool HasBuffer(int nameID)
	{
		return false;
	}

	[NativeName("HasConstantBufferFromScript")]
	private bool HasConstantBufferImpl(int name)
	{
		return false;
	}

	public bool HasConstantBuffer(string name)
	{
		return false;
	}

	public bool HasConstantBuffer(int nameID)
	{
		return false;
	}

	public void EnableKeyword(string keyword)
	{
	}

	public void DisableKeyword(string keyword)
	{
	}

	public bool IsKeywordEnabled(string keyword)
	{
		return false;
	}

	[FreeFunction("MaterialScripting::EnableKeyword", HasExplicitThis = true)]
	private void EnableLocalKeyword(LocalKeyword keyword)
	{
	}

	[FreeFunction("MaterialScripting::DisableKeyword", HasExplicitThis = true)]
	private void DisableLocalKeyword(LocalKeyword keyword)
	{
	}

	[FreeFunction("MaterialScripting::SetKeyword", HasExplicitThis = true)]
	private void SetLocalKeyword(LocalKeyword keyword, bool value)
	{
	}

	[FreeFunction("MaterialScripting::IsKeywordEnabled", HasExplicitThis = true)]
	private bool IsLocalKeywordEnabled(LocalKeyword keyword)
	{
		return false;
	}

	public void EnableKeyword(in LocalKeyword keyword)
	{
	}

	public void DisableKeyword(in LocalKeyword keyword)
	{
	}

	public void SetKeyword(in LocalKeyword keyword, bool value)
	{
	}

	public bool IsKeywordEnabled(in LocalKeyword keyword)
	{
		return false;
	}

	[FreeFunction("MaterialScripting::GetEnabledKeywords", HasExplicitThis = true)]
	private LocalKeyword[] GetEnabledKeywords()
	{
		return null;
	}

	[FreeFunction("MaterialScripting::SetEnabledKeywords", HasExplicitThis = true)]
	private void SetEnabledKeywords(LocalKeyword[] keywords)
	{
	}

	[FreeFunction("MaterialScripting::SetShaderPassEnabled", HasExplicitThis = true)]
	public void SetShaderPassEnabled(string passName, bool enabled)
	{
	}

	[FreeFunction("MaterialScripting::GetShaderPassEnabled", HasExplicitThis = true)]
	public bool GetShaderPassEnabled(string passName)
	{
		return false;
	}

	public string GetPassName(int pass)
	{
		return null;
	}

	public int FindPass(string passName)
	{
		return 0;
	}

	public void SetOverrideTag(string tag, string val)
	{
	}

	[NativeName("GetTag")]
	private string GetTagImpl(string tag, bool currentSubShaderOnly, string defaultValue)
	{
		return null;
	}

	public string GetTag(string tag, bool searchFallbacks, string defaultValue)
	{
		return null;
	}

	public string GetTag(string tag, bool searchFallbacks)
	{
		return null;
	}

	[NativeThrows]
	[FreeFunction("MaterialScripting::Lerp", HasExplicitThis = true)]
	public void Lerp(Material start, Material end, float t)
	{
	}

	[FreeFunction("MaterialScripting::SetPass", HasExplicitThis = true)]
	public bool SetPass(int pass)
	{
		return false;
	}

	[FreeFunction("MaterialScripting::CopyPropertiesFrom", HasExplicitThis = true)]
	public void CopyPropertiesFromMaterial(Material mat)
	{
	}

	[FreeFunction("MaterialScripting::CopyMatchingPropertiesFrom", HasExplicitThis = true)]
	public void CopyMatchingPropertiesFromMaterial(Material mat)
	{
	}

	[FreeFunction("MaterialScripting::GetShaderKeywords", HasExplicitThis = true)]
	private string[] GetShaderKeywords()
	{
		return null;
	}

	[FreeFunction("MaterialScripting::SetShaderKeywords", HasExplicitThis = true)]
	private void SetShaderKeywords(string[] names)
	{
	}

	[FreeFunction("MaterialScripting::GetPropertyNames", HasExplicitThis = true)]
	private string[] GetPropertyNamesImpl(int propertyType)
	{
		return null;
	}

	public int ComputeCRC()
	{
		return 0;
	}

	[FreeFunction("MaterialScripting::GetTexturePropertyNames", HasExplicitThis = true)]
	public string[] GetTexturePropertyNames()
	{
		return null;
	}

	[FreeFunction("MaterialScripting::GetTexturePropertyNameIDs", HasExplicitThis = true)]
	public int[] GetTexturePropertyNameIDs()
	{
		return null;
	}

	[FreeFunction("MaterialScripting::GetTexturePropertyNamesInternal", HasExplicitThis = true)]
	private void GetTexturePropertyNamesInternal(object outNames)
	{
	}

	[FreeFunction("MaterialScripting::GetTexturePropertyNameIDsInternal", HasExplicitThis = true)]
	private void GetTexturePropertyNameIDsInternal(object outNames)
	{
	}

	public void GetTexturePropertyNames(List<string> outNames)
	{
	}

	public void GetTexturePropertyNameIDs(List<int> outNames)
	{
	}

	[NativeName("SetIntFromScript")]
	private void SetIntImpl(int name, int value)
	{
	}

	[NativeName("SetFloatFromScript")]
	private void SetFloatImpl(int name, float value)
	{
	}

	[NativeName("SetColorFromScript")]
	private void SetColorImpl(int name, Color value)
	{
	}

	[NativeName("SetMatrixFromScript")]
	private void SetMatrixImpl(int name, Matrix4x4 value)
	{
	}

	[NativeName("SetTextureFromScript")]
	private void SetTextureImpl(int name, Texture value)
	{
	}

	[NativeName("SetRenderTextureFromScript")]
	private void SetRenderTextureImpl(int name, RenderTexture value, RenderTextureSubElement element)
	{
	}

	[NativeName("SetBufferFromScript")]
	private void SetBufferImpl(int name, ComputeBuffer value)
	{
	}

	[NativeName("SetBufferFromScript")]
	private void SetGraphicsBufferImpl(int name, GraphicsBuffer value)
	{
	}

	[NativeName("SetConstantBufferFromScript")]
	private void SetConstantBufferImpl(int name, ComputeBuffer value, int offset, int size)
	{
	}

	[NativeName("SetConstantBufferFromScript")]
	private void SetConstantGraphicsBufferImpl(int name, GraphicsBuffer value, int offset, int size)
	{
	}

	[NativeName("GetIntFromScript")]
	private int GetIntImpl(int name)
	{
		return 0;
	}

	[NativeName("GetFloatFromScript")]
	private float GetFloatImpl(int name)
	{
		return 0f;
	}

	[NativeName("GetColorFromScript")]
	private Color GetColorImpl(int name)
	{
		return default;
	}

	[NativeName("GetMatrixFromScript")]
	private Matrix4x4 GetMatrixImpl(int name)
	{
		return default;
	}

	[NativeName("GetTextureFromScript")]
	private Texture GetTextureImpl(int name)
	{
		return null;
	}

	[NativeName("GetBufferFromScript")]
	private GraphicsBufferHandle GetBufferImpl(int name)
	{
		return default;
	}

	[NativeName("GetConstantBufferFromScript")]
	private GraphicsBufferHandle GetConstantBufferImpl(int name)
	{
		return default;
	}

	[FreeFunction(Name = "MaterialScripting::SetFloatArray", HasExplicitThis = true)]
	private void SetFloatArrayImpl(int name, float[] values, int count)
	{
	}

	[FreeFunction(Name = "MaterialScripting::SetVectorArray", HasExplicitThis = true)]
	private void SetVectorArrayImpl(int name, Vector4[] values, int count)
	{
	}

	[FreeFunction(Name = "MaterialScripting::SetColorArray", HasExplicitThis = true)]
	private void SetColorArrayImpl(int name, Color[] values, int count)
	{
	}

	[FreeFunction(Name = "MaterialScripting::SetMatrixArray", HasExplicitThis = true)]
	private void SetMatrixArrayImpl(int name, Matrix4x4[] values, int count)
	{
	}

	[FreeFunction(Name = "MaterialScripting::GetFloatArray", HasExplicitThis = true)]
	private float[] GetFloatArrayImpl(int name)
	{
		return null;
	}

	[FreeFunction(Name = "MaterialScripting::GetVectorArray", HasExplicitThis = true)]
	private Vector4[] GetVectorArrayImpl(int name)
	{
		return null;
	}

	[FreeFunction(Name = "MaterialScripting::GetColorArray", HasExplicitThis = true)]
	private Color[] GetColorArrayImpl(int name)
	{
		return null;
	}

	[FreeFunction(Name = "MaterialScripting::GetMatrixArray", HasExplicitThis = true)]
	private Matrix4x4[] GetMatrixArrayImpl(int name)
	{
		return null;
	}

	[FreeFunction(Name = "MaterialScripting::GetFloatArrayCount", HasExplicitThis = true)]
	private int GetFloatArrayCountImpl(int name)
	{
		return 0;
	}

	[FreeFunction(Name = "MaterialScripting::GetVectorArrayCount", HasExplicitThis = true)]
	private int GetVectorArrayCountImpl(int name)
	{
		return 0;
	}

	[FreeFunction(Name = "MaterialScripting::GetColorArrayCount", HasExplicitThis = true)]
	private int GetColorArrayCountImpl(int name)
	{
		return 0;
	}

	[FreeFunction(Name = "MaterialScripting::GetMatrixArrayCount", HasExplicitThis = true)]
	private int GetMatrixArrayCountImpl(int name)
	{
		return 0;
	}

	[FreeFunction(Name = "MaterialScripting::ExtractFloatArray", HasExplicitThis = true)]
	private void ExtractFloatArrayImpl(int name, [Out] float[] val)
	{
	}

	[FreeFunction(Name = "MaterialScripting::ExtractVectorArray", HasExplicitThis = true)]
	private void ExtractVectorArrayImpl(int name, [Out] Vector4[] val)
	{
	}

	[FreeFunction(Name = "MaterialScripting::ExtractColorArray", HasExplicitThis = true)]
	private void ExtractColorArrayImpl(int name, [Out] Color[] val)
	{
	}

	[FreeFunction(Name = "MaterialScripting::ExtractMatrixArray", HasExplicitThis = true)]
	private void ExtractMatrixArrayImpl(int name, [Out] Matrix4x4[] val)
	{
	}

	[NativeName("GetTextureScaleAndOffsetFromScript")]
	private Vector4 GetTextureScaleAndOffsetImpl(int name)
	{
		return default;
	}

	[NativeName("SetTextureOffsetFromScript")]
	private void SetTextureOffsetImpl(int name, Vector2 offset)
	{
	}

	[NativeName("SetTextureScaleFromScript")]
	private void SetTextureScaleImpl(int name, Vector2 scale)
	{
	}

	private void SetFloatArray(int name, float[] values, int count)
	{
	}

	private void SetVectorArray(int name, Vector4[] values, int count)
	{
	}

	private void SetColorArray(int name, Color[] values, int count)
	{
	}

	private void SetMatrixArray(int name, Matrix4x4[] values, int count)
	{
	}

	private void ExtractFloatArray(int name, List<float> values)
	{
	}

	private void ExtractVectorArray(int name, List<Vector4> values)
	{
	}

	private void ExtractColorArray(int name, List<Color> values)
	{
	}

	private void ExtractMatrixArray(int name, List<Matrix4x4> values)
	{
	}

	public void SetInt(string name, int value)
	{
	}

	public void SetInt(int nameID, int value)
	{
	}

	public void SetFloat(string name, float value)
	{
	}

	public void SetFloat(int nameID, float value)
	{
	}

	public void SetInteger(string name, int value)
	{
	}

	public void SetInteger(int nameID, int value)
	{
	}

	public void SetColor(string name, Color value)
	{
	}

	public void SetColor(int nameID, Color value)
	{
	}

	public void SetVector(string name, Vector4 value)
	{
	}

	public void SetVector(int nameID, Vector4 value)
	{
	}

	public void SetMatrix(string name, Matrix4x4 value)
	{
	}

	public void SetMatrix(int nameID, Matrix4x4 value)
	{
	}

	public void SetTexture(string name, Texture value)
	{
	}

	public void SetTexture(int nameID, Texture value)
	{
	}

	public void SetTexture(string name, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public void SetTexture(int nameID, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public void SetBuffer(string name, ComputeBuffer value)
	{
	}

	public void SetBuffer(int nameID, ComputeBuffer value)
	{
	}

	public void SetBuffer(string name, GraphicsBuffer value)
	{
	}

	public void SetBuffer(int nameID, GraphicsBuffer value)
	{
	}

	public void SetConstantBuffer(string name, ComputeBuffer value, int offset, int size)
	{
	}

	public void SetConstantBuffer(int nameID, ComputeBuffer value, int offset, int size)
	{
	}

	public void SetConstantBuffer(string name, GraphicsBuffer value, int offset, int size)
	{
	}

	public void SetConstantBuffer(int nameID, GraphicsBuffer value, int offset, int size)
	{
	}

	public void SetFloatArray(string name, List<float> values)
	{
	}

	public void SetFloatArray(int nameID, List<float> values)
	{
	}

	public void SetFloatArray(string name, float[] values)
	{
	}

	public void SetFloatArray(int nameID, float[] values)
	{
	}

	public void SetColorArray(string name, List<Color> values)
	{
	}

	public void SetColorArray(int nameID, List<Color> values)
	{
	}

	public void SetColorArray(string name, Color[] values)
	{
	}

	public void SetColorArray(int nameID, Color[] values)
	{
	}

	public void SetVectorArray(string name, List<Vector4> values)
	{
	}

	public void SetVectorArray(int nameID, List<Vector4> values)
	{
	}

	public void SetVectorArray(string name, Vector4[] values)
	{
	}

	public void SetVectorArray(int nameID, Vector4[] values)
	{
	}

	public void SetMatrixArray(string name, List<Matrix4x4> values)
	{
	}

	public void SetMatrixArray(int nameID, List<Matrix4x4> values)
	{
	}

	public void SetMatrixArray(string name, Matrix4x4[] values)
	{
	}

	public void SetMatrixArray(int nameID, Matrix4x4[] values)
	{
	}

	public int GetInt(string name)
	{
		return 0;
	}

	public int GetInt(int nameID)
	{
		return 0;
	}

	public float GetFloat(string name)
	{
		return 0f;
	}

	public float GetFloat(int nameID)
	{
		return 0f;
	}

	public int GetInteger(string name)
	{
		return 0;
	}

	public int GetInteger(int nameID)
	{
		return 0;
	}

	public Color GetColor(string name)
	{
		return default;
	}

	public Color GetColor(int nameID)
	{
		return default;
	}

	public Vector4 GetVector(string name)
	{
		return default;
	}

	public Vector4 GetVector(int nameID)
	{
		return default;
	}

	public Matrix4x4 GetMatrix(string name)
	{
		return default;
	}

	public Matrix4x4 GetMatrix(int nameID)
	{
		return default;
	}

	public Texture GetTexture(string name)
	{
		return null;
	}

	public Texture GetTexture(int nameID)
	{
		return null;
	}

	public GraphicsBufferHandle GetBuffer(string name)
	{
		return default;
	}

	public GraphicsBufferHandle GetConstantBuffer(string name)
	{
		return default;
	}

	public float[] GetFloatArray(string name)
	{
		return null;
	}

	public float[] GetFloatArray(int nameID)
	{
		return null;
	}

	public Color[] GetColorArray(string name)
	{
		return null;
	}

	public Color[] GetColorArray(int nameID)
	{
		return null;
	}

	public Vector4[] GetVectorArray(string name)
	{
		return null;
	}

	public Vector4[] GetVectorArray(int nameID)
	{
		return null;
	}

	public Matrix4x4[] GetMatrixArray(string name)
	{
		return null;
	}

	public Matrix4x4[] GetMatrixArray(int nameID)
	{
		return null;
	}

	public void GetFloatArray(string name, List<float> values)
	{
	}

	public void GetFloatArray(int nameID, List<float> values)
	{
	}

	public void GetColorArray(string name, List<Color> values)
	{
	}

	public void GetColorArray(int nameID, List<Color> values)
	{
	}

	public void GetVectorArray(string name, List<Vector4> values)
	{
	}

	public void GetVectorArray(int nameID, List<Vector4> values)
	{
	}

	public void GetMatrixArray(string name, List<Matrix4x4> values)
	{
	}

	public void GetMatrixArray(int nameID, List<Matrix4x4> values)
	{
	}

	public void SetTextureOffset(string name, Vector2 value)
	{
	}

	public void SetTextureOffset(int nameID, Vector2 value)
	{
	}

	public void SetTextureScale(string name, Vector2 value)
	{
	}

	public void SetTextureScale(int nameID, Vector2 value)
	{
	}

	public Vector2 GetTextureOffset(string name)
	{
		return default;
	}

	public Vector2 GetTextureOffset(int nameID)
	{
		return default;
	}

	public Vector2 GetTextureScale(string name)
	{
		return default;
	}

	public Vector2 GetTextureScale(int nameID)
	{
		return default;
	}

	public string[] GetPropertyNames(MaterialPropertyType type)
	{
		return null;
	}

	private void EnableLocalKeyword_Injected(ref LocalKeyword keyword)
	{
	}

	private void DisableLocalKeyword_Injected(ref LocalKeyword keyword)
	{
	}

	private void SetLocalKeyword_Injected(ref LocalKeyword keyword, bool value)
	{
	}

	private bool IsLocalKeywordEnabled_Injected(ref LocalKeyword keyword)
	{
		return false;
	}

	private void SetColorImpl_Injected(int name, ref Color value)
	{
	}

	private void SetMatrixImpl_Injected(int name, ref Matrix4x4 value)
	{
	}

	private void GetColorImpl_Injected(int name, out Color ret)
	{
		ret = default;
	}

	private void GetMatrixImpl_Injected(int name, out Matrix4x4 ret)
	{
		ret = default;
	}

	private void GetBufferImpl_Injected(int name, out GraphicsBufferHandle ret)
	{
		ret = default;
	}

	private void GetConstantBufferImpl_Injected(int name, out GraphicsBufferHandle ret)
	{
		ret = default;
	}

	private void GetTextureScaleAndOffsetImpl_Injected(int name, out Vector4 ret)
	{
		ret = default;
	}

	private void SetTextureOffsetImpl_Injected(int name, ref Vector2 offset)
	{
	}

	private void SetTextureScaleImpl_Injected(int name, ref Vector2 scale)
	{
	}
}
