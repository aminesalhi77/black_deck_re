namespace SRF.Helpers;

[Nullable(0)]
[NullableContext(1)]
public static class SRReflection
{

	public static T GetAttribute(MemberInfo t) { }

	public static object GetPropertyValue(object obj, PropertyInfo p) { }

	public static void SetPropertyValue(object obj, PropertyInfo p, object value) { }

}

