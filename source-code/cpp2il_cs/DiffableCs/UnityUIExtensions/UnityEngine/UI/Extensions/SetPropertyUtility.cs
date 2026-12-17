namespace UnityEngine.UI.Extensions;

internal static class SetPropertyUtility
{

	[NullableContext(1)]
	public static bool SetClass(ref T currentValue, T newValue) { }

	public static bool SetColor(ref Color currentValue, Color newValue) { }

	public static bool SetStruct(ref T currentValue, T newValue) { }

}

