namespace UnityEngine;

[NativeClass("BitField", "struct BitField;")]
[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[NativeHeader("Runtime/BaseClasses/BitField.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct LayerMask
{
	[NativeName("m_Bits")]
	private int m_Mask; //Field offset: 0x0

	public int value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int get_value() { }

	[NativeMethod("LayerToString")]
	[StaticAccessor("GetTagManager()", StaticAccessorType::Dot (0))]
	public static string LayerToName(int layer) { }

	public static int op_Implicit(LayerMask mask) { }

	public static LayerMask op_Implicit(int intVal) { }

	public void set_value(int value) { }

}

