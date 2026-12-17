namespace Newtonsoft.Json.Linq;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class Extensions
{

	[Extension]
	[NullableContext(2)]
	internal static U Convert(T token) { }

	[Extension]
	public static U Value(IEnumerable<T> value) { }

	[Extension]
	[NullableContext(2)]
	public static U Value(IEnumerable<JToken> value) { }

}

