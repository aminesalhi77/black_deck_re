namespace System.Net;

public class AuthenticationManager
{
	private static ArrayList modules; //Field offset: 0x0
	private static object locker; //Field offset: 0x8
	private static ICredentialPolicy credential_policy; //Field offset: 0x10

	public static ICredentialPolicy CredentialPolicy
	{
		 get { } //Length: 88
		 set { } //Length: 96
	}

	[MonoTODO]
	public static StringDictionary CustomTargetNameDictionary
	{
		 get { } //Length: 52
	}

	[MonoTODO]
	internal static bool OSSupportsExtendedProtection
	{
		internal get { } //Length: 8
	}

	public static IEnumerator RegisteredModules
	{
		 get { } //Length: 112
	}

	private static AuthenticationManager() { }

	private AuthenticationManager() { }

	public static Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials) { }

	internal static void Clear() { }

	private static Authorization DoAuthenticate(string challenge, WebRequest request, ICredentials credentials) { }

	private static void DoUnregister(string authenticationScheme, bool throwEx) { }

	private static void EnsureModules() { }

	public static ICredentialPolicy get_CredentialPolicy() { }

	public static StringDictionary get_CustomTargetNameDictionary() { }

	internal static bool get_OSSupportsExtendedProtection() { }

	public static IEnumerator get_RegisteredModules() { }

	private static Exception GetMustImplement() { }

	public static Authorization PreAuthenticate(WebRequest request, ICredentials credentials) { }

	public static void Register(IAuthenticationModule authenticationModule) { }

	public static void set_CredentialPolicy(ICredentialPolicy value) { }

	public static void Unregister(IAuthenticationModule authenticationModule) { }

	public static void Unregister(string authenticationScheme) { }

}

