using System;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine;

[NativeHeader("Runtime/Math/SphericalHarmonicsL2.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Shaders/ShaderPropertySheet.h")]
public sealed class MaterialPropertyBlock
{
	internal IntPtr m_Ptr;

	public bool isEmpty
	{
		[ThreadSafe]
		[NativeName("IsEmpty")]
		get
		{
			return false;
		}
	}

	[ThreadSafe]
	[NativeName("GetFloatFromScript")]
	private float GetFloatImpl(int name)
	{
		return 0f;
	}

	[ThreadSafe]
	[NativeName("GetVectorFromScript")]
	private Vector4 GetVectorImpl(int name)
	{
		return default;
	}

	[ThreadSafe]
	[NativeName("GetColorFromScript")]
	private Color GetColorImpl(int name)
	{
		return default;
	}

	[ThreadSafe]
	[NativeName("GetTextureFromScript")]
	private Texture GetTextureImpl(int name)
	{
		return null;
	}

	[NativeName("SetIntFromScript")]
	[ThreadSafe]
	private void SetIntImpl(int name, int value)
	{
	}

	[NativeName("SetFloatFromScript")]
	[ThreadSafe]
	private void SetFloatImpl(int name, float value)
	{
	}

	[NativeName("SetVectorFromScript")]
	[ThreadSafe]
	private void SetVectorImpl(int name, Vector4 value)
	{
	}

	[ThreadSafe]
	[NativeName("SetTextureFromScript")]
	private void SetTextureImpl(int name, [NotNull("ArgumentNullException")] Texture value)
	{
	}

	[ThreadSafe]
	[NativeName("SetRenderTextureFromScript")]
	private void SetRenderTextureImpl(int name, [NotNull("ArgumentNullException")] RenderTexture value, RenderTextureSubElement element)
	{
	}

	[NativeName("SetFloatArrayFromScript")]
	[ThreadSafe]
	private void SetFloatArrayImpl(int name, float[] values, int count)
	{
	}

	[NativeName("SetVectorArrayFromScript")]
	[ThreadSafe]
	private void SetVectorArrayImpl(int name, Vector4[] values, int count)
	{
	}

	[NativeMethod(Name = "MaterialPropertyBlockScripting::Create", IsFreeFunction = true)]
	private static IntPtr CreateImpl()
	{
		return (IntPtr)0;
	}

	[NativeMethod(Name = "MaterialPropertyBlockScripting::Destroy", IsFreeFunction = true, IsThreadSafe = true)]
	private static void DestroyImpl(IntPtr mpb)
	{
	}

	[ThreadSafe]
	private void Clear(bool keepMemory)
	{
	}

	public void Clear()
	{
	}

	private void SetFloatArray(int name, float[] values, int count)
	{
	}

	private void SetVectorArray(int name, Vector4[] values, int count)
	{
	}

	~MaterialPropertyBlock()
	{
	}

	private void Dispose()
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

	public void SetInteger(int nameID, int value)
	{
	}

	public void SetVector(int nameID, Vector4 value)
	{
	}

	public void SetTexture(int nameID, Texture value)
	{
	}

	public void SetTexture(int nameID, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public void SetFloatArray(string name, float[] values)
	{
	}

	public void SetVectorArray(string name, Vector4[] values)
	{
	}

	public void SetVectorArray(int nameID, Vector4[] values)
	{
	}

	public float GetFloat(int nameID)
	{
		return 0f;
	}

	public Vector4 GetVector(int nameID)
	{
		return default;
	}

	public Color GetColor(int nameID)
	{
		return default;
	}

	public Texture GetTexture(int nameID)
	{
		return null;
	}

	private void GetVectorImpl_Injected(int name, out Vector4 ret)
	{
		ret = default;
	}

	private void GetColorImpl_Injected(int name, out Color ret)
	{
		ret = default;
	}

	private void SetVectorImpl_Injected(int name, ref Vector4 value)
	{
	}
}
