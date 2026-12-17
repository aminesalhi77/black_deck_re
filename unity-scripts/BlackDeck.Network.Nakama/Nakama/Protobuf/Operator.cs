using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

public enum Operator
{
	[OriginalName("NO_OVERRIDE")]
	NoOverride = 0,
	[OriginalName("BEST")]
	Best = 1,
	[OriginalName("SET")]
	Set = 2,
	[OriginalName("INCREMENT")]
	Increment = 3,
	[OriginalName("DECREMENT")]
	Decrement = 4
}
