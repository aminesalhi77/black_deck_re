using System.ComponentModel;
using Microsoft.Win32.SafeHandles;

namespace System.Net.Security;

internal static class NegotiateStreamPal
{
	internal static string QueryContextClientSpecifiedSpn(SafeDeleteContext securityContext)
	{
		return null;
	}

	internal static string QueryContextAuthenticationPackage(SafeDeleteContext securityContext)
	{
		return null;
	}

	private static byte[] GssWrap(SafeGssContextHandle context, bool encrypt, byte[] buffer, int offset, int count)
	{
		return null;
	}

	private static int GssUnwrap(SafeGssContextHandle context, byte[] buffer, int offset, int count)
	{
		return 0;
	}

	private static bool GssInitSecurityContext(ref SafeGssContextHandle context, SafeGssCredHandle credential, bool isNtlm, SafeGssNameHandle targetName, Interop.NetSecurityNative.GssFlags inFlags, byte[] buffer, out byte[] outputBuffer, out uint outFlags, out int isNtlmUsed)
	{
		outputBuffer = null;
		outFlags = default;
		isNtlmUsed = default;
		return false;
	}

	private static SecurityStatusPal EstablishSecurityContext(SafeFreeNegoCredentials credential, ref SafeDeleteContext context, string targetName, ContextFlagsPal inFlags, SecurityBuffer inputBuffer, SecurityBuffer outputBuffer, ref ContextFlagsPal outFlags)
	{
		return default;
	}

	internal static SecurityStatusPal InitializeSecurityContext(SafeFreeCredentials credentialsHandle, ref SafeDeleteContext securityContext, string spn, ContextFlagsPal requestedContextFlags, SecurityBuffer[] inSecurityBufferArray, SecurityBuffer outSecurityBuffer, ref ContextFlagsPal contextFlags)
	{
		return default;
	}

	internal static SecurityStatusPal AcceptSecurityContext(SafeFreeCredentials credentialsHandle, ref SafeDeleteContext securityContext, ContextFlagsPal requestedContextFlags, SecurityBuffer[] inSecurityBufferArray, SecurityBuffer outSecurityBuffer, ref ContextFlagsPal contextFlags)
	{
		return default;
	}

	internal static Win32Exception CreateExceptionFromError(SecurityStatusPal statusCode)
	{
		return null;
	}

	internal static int QueryMaxTokenSize(string package)
	{
		return 0;
	}

	internal static SafeFreeCredentials AcquireDefaultCredential(string package, bool isServer)
	{
		return null;
	}

	internal static SafeFreeCredentials AcquireCredentialsHandle(string package, bool isServer, NetworkCredential credential)
	{
		return null;
	}

	internal static SecurityStatusPal CompleteAuthToken(ref SafeDeleteContext securityContext, SecurityBuffer[] inSecurityBufferArray)
	{
		return default;
	}

	internal static int VerifySignature(SafeDeleteContext securityContext, byte[] buffer, int offset, int count)
	{
		return 0;
	}

	internal static int MakeSignature(SafeDeleteContext securityContext, byte[] buffer, int offset, int count, ref byte[] output)
	{
		return 0;
	}
}
