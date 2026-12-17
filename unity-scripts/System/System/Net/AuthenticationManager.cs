using System.Collections;
using System.Collections.Specialized;

namespace System.Net;

public class AuthenticationManager
{
	private static ArrayList modules;

	private static object locker;

	private static ICredentialPolicy credential_policy;

	public static ICredentialPolicy CredentialPolicy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[System.MonoTODO]
	public static StringDictionary CustomTargetNameDictionary => null;

	public static IEnumerator RegisteredModules => null;

	[System.MonoTODO]
	internal static bool OSSupportsExtendedProtection => false;

	private AuthenticationManager()
	{
	}

	private static void EnsureModules()
	{
	}

	private static Exception GetMustImplement()
	{
		return null;
	}

	internal static void Clear()
	{
	}

	public static Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials)
	{
		return null;
	}

	private static Authorization DoAuthenticate(string challenge, WebRequest request, ICredentials credentials)
	{
		return null;
	}

	public static Authorization PreAuthenticate(WebRequest request, ICredentials credentials)
	{
		return null;
	}

	public static void Register(IAuthenticationModule authenticationModule)
	{
	}

	public static void Unregister(IAuthenticationModule authenticationModule)
	{
	}

	public static void Unregister(string authenticationScheme)
	{
	}

	private static void DoUnregister(string authenticationScheme, bool throwEx)
	{
	}
}
