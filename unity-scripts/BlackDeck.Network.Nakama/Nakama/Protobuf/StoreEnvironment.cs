using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

public enum StoreEnvironment
{
	[OriginalName("UNKNOWN")]
	Unknown = 0,
	[OriginalName("SANDBOX")]
	Sandbox = 1,
	[OriginalName("PRODUCTION")]
	Production = 2
}
