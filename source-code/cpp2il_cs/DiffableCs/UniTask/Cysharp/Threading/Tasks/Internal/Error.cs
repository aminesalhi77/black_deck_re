namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class Error
{

	public static void ThrowArgumentNullException(T value, string paramName) { }

	private static void ThrowArgumentNullExceptionCore(string paramName) { }

	private static void ThrowInvalidOperationExceptionCore(string message) { }

	public static void ThrowWhenContinuationIsAlreadyRegistered(T continuationField) { }

}

