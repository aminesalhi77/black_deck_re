namespace Grpc.Shared;

[Nullable(0)]
[NullableContext(2)]
internal static class ArgumentNullThrowHelper
{

	[DoesNotReturn]
	internal static void Throw(string paramName) { }

	public static void ThrowIfNull(object argument, string paramName = null) { }

}

