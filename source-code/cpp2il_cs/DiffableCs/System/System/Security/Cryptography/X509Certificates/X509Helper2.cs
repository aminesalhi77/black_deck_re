namespace System.Security.Cryptography.X509Certificates;

internal static class X509Helper2
{

	internal static X509ChainImpl CreateChainImpl(bool useMachineContext) { }

	[Obsolete("This is only used by Mono.Security's X509Store and will be replaced shortly.")]
	internal static void ExportAsPEM(X509Certificate certificate, Stream stream, bool includeHumanReadableForm) { }

	internal static Exception GetInvalidChainContextException() { }

	[MonoTODO("Investigate replacement; see comments in source.")]
	internal static X509Certificate GetMonoCertificate(X509Certificate2 certificate) { }

	[Obsolete("This is only used by Mono.Security's X509Store and will be replaced shortly.")]
	internal static long GetSubjectNameHash(X509Certificate certificate) { }

	public static bool IsValid(X509ChainImpl impl) { }

	internal static void ThrowIfContextInvalid(X509ChainImpl impl) { }

}

