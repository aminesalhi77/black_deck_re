namespace AppleAuth.Extensions;

[Extension]
public static class AppleErrorExtensions
{

	[Extension]
	[NullableContext(1)]
	public static AuthorizationErrorCode GetAuthorizationErrorCode(IAppleError error) { }

}

