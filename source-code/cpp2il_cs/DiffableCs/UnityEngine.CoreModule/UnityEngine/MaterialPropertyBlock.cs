namespace UnityEngine;

[NativeHeader("Runtime/Math/SphericalHarmonicsL2.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Shaders/ShaderPropertySheet.h")]
public sealed class MaterialPropertyBlock
{
	internal IntPtr m_Ptr; //Field offset: 0x10

	public bool isEmpty
	{
		[NativeName("IsEmpty")]
		[ThreadSafe]
		 get { } //Length: 60
	}

	public MaterialPropertyBlock() { }

	public void Clear() { }

	[ThreadSafe]
	private void Clear(bool keepMemory) { }

	[NativeMethod(Name = "MaterialPropertyBlockScripting::Create", IsFreeFunction = True)]
	private static IntPtr CreateImpl() { }

	[NativeMethod(Name = "MaterialPropertyBlockScripting::Destroy", IsFreeFunction = True, IsThreadSafe = True)]
	private static void DestroyImpl(IntPtr mpb) { }

	private void Dispose() { }

	protected virtual void Finalize() { }

	[NativeName("IsEmpty")]
	[ThreadSafe]
	public bool get_isEmpty() { }

	public Color GetColor(int nameID) { }

	[NativeName("GetColorFromScript")]
	[ThreadSafe]
	private Color GetColorImpl(int name) { }

	private void GetColorImpl_Injected(int name, out Color ret) { }

	public float GetFloat(int nameID) { }

	[NativeName("GetFloatFromScript")]
	[ThreadSafe]
	private float GetFloatImpl(int name) { }

	public Texture GetTexture(int nameID) { }

	[NativeName("GetTextureFromScript")]
	[ThreadSafe]
	private Texture GetTextureImpl(int name) { }

	public Vector4 GetVector(int nameID) { }

	[NativeName("GetVectorFromScript")]
	[ThreadSafe]
	private Vector4 GetVectorImpl(int name) { }

	private void GetVectorImpl_Injected(int name, out Vector4 ret) { }

	public void SetFloat(string name, float value) { }

	public void SetFloat(int nameID, float value) { }

	private void SetFloatArray(int name, Single[] values, int count) { }

	public void SetFloatArray(string name, Single[] values) { }

	[NativeName("SetFloatArrayFromScript")]
	[ThreadSafe]
	private void SetFloatArrayImpl(int name, Single[] values, int count) { }

	[NativeName("SetFloatFromScript")]
	[ThreadSafe]
	private void SetFloatImpl(int name, float value) { }

	public void SetInt(string name, int value) { }

	public void SetInt(int nameID, int value) { }

	public void SetInteger(int nameID, int value) { }

	[NativeName("SetIntFromScript")]
	[ThreadSafe]
	private void SetIntImpl(int name, int value) { }

	[NativeName("SetRenderTextureFromScript")]
	[ThreadSafe]
	private void SetRenderTextureImpl(int name, RenderTexture value, RenderTextureSubElement element) { }

	public void SetTexture(int nameID, Texture value) { }

	public void SetTexture(int nameID, RenderTexture value, RenderTextureSubElement element) { }

	[NativeName("SetTextureFromScript")]
	[ThreadSafe]
	private void SetTextureImpl(int name, Texture value) { }

	public void SetVector(int nameID, Vector4 value) { }

	public void SetVectorArray(string name, Vector4[] values) { }

	public void SetVectorArray(int nameID, Vector4[] values) { }

	private void SetVectorArray(int name, Vector4[] values, int count) { }

	[NativeName("SetVectorArrayFromScript")]
	[ThreadSafe]
	private void SetVectorArrayImpl(int name, Vector4[] values, int count) { }

	[NativeName("SetVectorFromScript")]
	[ThreadSafe]
	private void SetVectorImpl(int name, Vector4 value) { }

	private void SetVectorImpl_Injected(int name, ref Vector4 value) { }

}

