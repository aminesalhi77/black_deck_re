namespace UnityEngine.Rendering;

public class ConstantBuffer : ConstantBufferBase
{
	[Nullable(1)]
	private HashSet<Int32> m_GlobalBindings; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	private CBType[] m_Data; //Field offset: 0x0
	[Nullable(1)]
	private ComputeBuffer m_GPUConstantBuffer; //Field offset: 0x0

	public ConstantBuffer`1() { }

	public void PushGlobal(CommandBuffer cmd, in CBType data, int shaderId) { }

	public void PushGlobal(in CBType data, int shaderId) { }

	public virtual void Release() { }

	[NullableContext(1)]
	public void Set(CommandBuffer cmd, ComputeShader cs, int shaderId) { }

	[NullableContext(1)]
	public void Set(ComputeShader cs, int shaderId) { }

	[NullableContext(1)]
	public void Set(Material mat, int shaderId) { }

	[NullableContext(1)]
	public void SetGlobal(CommandBuffer cmd, int shaderId) { }

	public void SetGlobal(int shaderId) { }

	public void UpdateData(CommandBuffer cmd, in CBType data) { }

	public void UpdateData(in CBType data) { }

}

