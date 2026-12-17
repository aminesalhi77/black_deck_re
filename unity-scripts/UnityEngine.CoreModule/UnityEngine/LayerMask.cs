using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[NativeClass("BitField", "struct BitField;")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeHeader("Runtime/BaseClasses/BitField.h")]
public struct LayerMask
{
	[NativeName("m_Bits")]
	private int m_Mask;

	public int value
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static implicit operator int(LayerMask mask)
	{
		return 0;
	}

	public static implicit operator LayerMask(int intVal)
	{
		return default;
	}

	[NativeMethod("LayerToString")]
	[StaticAccessor("GetTagManager()", StaticAccessorType.Dot)]
	public static string LayerToName(int layer)
	{
		return null;
	}
}
