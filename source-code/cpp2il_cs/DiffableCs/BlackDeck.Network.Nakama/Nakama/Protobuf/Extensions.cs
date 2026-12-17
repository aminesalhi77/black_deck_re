namespace Nakama.Protobuf;

[Extension]
internal static class Extensions
{

	[Extension]
	[NullableContext(1)]
	public static string ToStr(Timestamp timestamp) { }

}

