using System.Net.Security;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net;

internal class NTAuthentication
{
	private bool _isServer;

	private SafeFreeCredentials _credentialsHandle;

	private SafeDeleteContext _securityContext;

	private string _spn;

	private int _tokenSize;

	private ContextFlagsPal _requestedContextFlags;

	private ContextFlagsPal _contextFlags;

	private bool _isCompleted;

	private string _package;

	private string _lastProtocolName;

	private string _protocolName;

	private string _clientSpecifiedSpn;

	private ChannelBinding _channelBinding;

	internal bool IsCompleted => false;

	internal bool IsValidContext => false;

	internal string Package => null;

	internal bool IsServer => false;

	internal string ClientSpecifiedSpn => null;

	internal string ProtocolName => null;

	internal bool IsKerberos => false;

	internal NTAuthentication(bool isServer, string package, NetworkCredential credential, string spn, ContextFlagsPal requestedContextFlags, ChannelBinding channelBinding)
	{
	}

	private void Initialize(bool isServer, string package, NetworkCredential credential, string spn, ContextFlagsPal requestedContextFlags, ChannelBinding channelBinding)
	{
	}

	internal SafeDeleteContext GetContext(out SecurityStatusPal status)
	{
		status = default;
		return null;
	}

	internal void CloseContext()
	{
	}

	internal int VerifySignature(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	internal int MakeSignature(byte[] buffer, int offset, int count, ref byte[] output)
	{
		return 0;
	}

	internal string GetOutgoingBlob(string incomingBlob)
	{
		return null;
	}

	internal byte[] GetOutgoingBlob(byte[] incomingBlob, bool thrownOnError)
	{
		return null;
	}

	internal byte[] GetOutgoingBlob(byte[] incomingBlob, bool throwOnError, out SecurityStatusPal statusCode)
	{
		statusCode = default;
		return null;
	}

	private string GetClientSpecifiedSpn()
	{
		return null;
	}
}
