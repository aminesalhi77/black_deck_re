namespace UnityEngine.Rendering;

internal class ConstantBufferSingleton : ConstantBuffer<CBType>
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	private static ConstantBufferSingleton<CBType> s_Instance; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	internal static ConstantBufferSingleton<CBType> instance
	{
		internal get { } //Length: 420
		internal set { } //Length: 124
	}

	public ConstantBufferSingleton`1() { }

	internal static ConstantBufferSingleton<CBType> get_instance() { }

	public virtual void Release() { }

	internal static void set_instance(ConstantBufferSingleton<CBType> value) { }

}

