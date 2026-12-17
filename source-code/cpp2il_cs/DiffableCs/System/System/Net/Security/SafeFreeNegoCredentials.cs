namespace System.Net.Security;

internal sealed class SafeFreeNegoCredentials : SafeFreeCredentials
{
	private SafeGssCredHandle _credential; //Field offset: 0x20
	private readonly bool _isNtlmOnly; //Field offset: 0x28
	private readonly string _userName; //Field offset: 0x30
	private readonly bool _isDefault; //Field offset: 0x38

	public SafeGssCredHandle GssCredential
	{
		 get { } //Length: 8
	}

	public bool IsDefault
	{
		 get { } //Length: 8
	}

	public virtual bool IsInvalid
	{
		 get { } //Length: 16
	}

	public bool IsNtlmOnly
	{
		 get { } //Length: 8
	}

	public string UserName
	{
		 get { } //Length: 8
	}

	public SafeFreeNegoCredentials(bool isNtlmOnly, string username, string password, string domain) { }

	public SafeGssCredHandle get_GssCredential() { }

	public bool get_IsDefault() { }

	public virtual bool get_IsInvalid() { }

	public bool get_IsNtlmOnly() { }

	public string get_UserName() { }

	protected virtual bool ReleaseHandle() { }

}

