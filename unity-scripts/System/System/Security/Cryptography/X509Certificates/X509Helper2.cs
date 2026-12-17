using System.IO;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

internal static class X509Helper2
{
	[System.MonoTODO("Investigate replacement; see comments in source.")]
	internal static Mono.Security.X509.X509Certificate GetMonoCertificate(X509Certificate2 certificate)
	{
		return null;
	}

	internal static X509ChainImpl CreateChainImpl(bool useMachineContext)
	{
		return null;
	}

	public static bool IsValid(X509ChainImpl impl)
	{
		return false;
	}

	internal static void ThrowIfContextInvalid(X509ChainImpl impl)
	{
	}

	internal static Exception GetInvalidChainContextException()
	{
		return null;
	}

	[Obsolete("This is only used by Mono.Security's X509Store and will be replaced shortly.")]
	internal static long GetSubjectNameHash(X509Certificate certificate)
	{
		return 0L;
	}

	[Obsolete("This is only used by Mono.Security's X509Store and will be replaced shortly.")]
	internal static void ExportAsPEM(X509Certificate certificate, Stream stream, bool includeHumanReadableForm)
	{
	}
}
