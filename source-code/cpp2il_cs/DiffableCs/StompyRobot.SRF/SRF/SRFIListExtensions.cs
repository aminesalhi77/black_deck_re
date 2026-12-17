namespace SRF;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SRFIListExtensions
{

	[Extension]
	public static T PopLast(IList<T> list) { }

	[Extension]
	public static T Random(IList<T> list) { }

	[Extension]
	public static T RandomOrDefault(IList<T> list) { }

}

