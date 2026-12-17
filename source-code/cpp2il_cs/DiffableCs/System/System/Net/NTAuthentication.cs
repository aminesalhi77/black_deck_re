namespace System.Net;

internal class NTAuthentication
{
	private bool _isServer; //Field offset: 0x10
	private SafeFreeCredentials _credentialsHandle; //Field offset: 0x18
	private SafeDeleteContext _securityContext; //Field offset: 0x20
	private string _spn; //Field offset: 0x28
	private int _tokenSize; //Field offset: 0x30
	private ContextFlagsPal _requestedContextFlags; //Field offset: 0x34
	private ContextFlagsPal _contextFlags; //Field offset: 0x38
	private bool _isCompleted; //Field offset: 0x3C
	private string _package; //Field offset: 0x40
	private string _lastProtocolName; //Field offset: 0x48
	private string _protocolName; //Field offset: 0x50
	private string _clientSpecifiedSpn; //Field offset: 0x58
	private ChannelBinding _channelBinding; //Field offset: 0x60

	internal string ClientSpecifiedSpn
	{
		internal get { } //Length: 64
	}

	internal bool IsCompleted
	{
		internal get { } //Length: 8
	}

	internal bool IsKerberos
	{
		internal get { } //Length: 116
	}

	internal bool IsServer
	{
		internal get { } //Length: 8
	}

	internal bool IsValidContext
	{
		internal get { } //Length: 48
	}

	internal string Package
	{
		internal get { } //Length: 8
	}

	internal string ProtocolName
	{
		internal get { } //Length: 160
	}

	internal NTAuthentication(bool isServer, string package, NetworkCredential credential, string spn, ContextFlagsPal requestedContextFlags, ChannelBinding channelBinding) { }

	internal void CloseContext() { }

	internal string get_ClientSpecifiedSpn() { }

	internal bool get_IsCompleted() { }

	internal bool get_IsKerberos() { }

	internal bool get_IsServer() { }

	internal bool get_IsValidContext() { }

	internal string get_Package() { }

	internal string get_ProtocolName() { }

	private string GetClientSpecifiedSpn() { }

	internal SafeDeleteContext GetContext(out SecurityStatusPal status) { }

	internal Byte[] GetOutgoingBlob(Byte[] incomingBlob, bool throwOnError, out SecurityStatusPal statusCode) { }

	internal string GetOutgoingBlob(string incomingBlob) { }

	internal Byte[] GetOutgoingBlob(Byte[] incomingBlob, bool thrownOnError) { }

	private void Initialize(bool isServer, string package, NetworkCredential credential, string spn, ContextFlagsPal requestedContextFlags, ChannelBinding channelBinding) { }

	internal int MakeSignature(Byte[] buffer, int offset, int count, ref Byte[] output) { }

	internal int VerifySignature(Byte[] buffer, int offset, int count) { }

}

