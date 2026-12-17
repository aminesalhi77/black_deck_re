namespace AppleAuth.Interfaces;

[NullableContext(1)]
public interface IAppleIDCredential : ICredential
{

	public Byte[] AuthorizationCode
	{
		 get { } //Length: 0
	}

	public String[] AuthorizedScopes
	{
		 get { } //Length: 0
	}

	public string Email
	{
		 get { } //Length: 0
	}

	public IPersonName FullName
	{
		 get { } //Length: 0
	}

	public Byte[] IdentityToken
	{
		 get { } //Length: 0
	}

	public RealUserStatus RealUserStatus
	{
		 get { } //Length: 0
	}

	public string State
	{
		 get { } //Length: 0
	}

	public Byte[] get_AuthorizationCode() { }

	public String[] get_AuthorizedScopes() { }

	public string get_Email() { }

	public IPersonName get_FullName() { }

	public Byte[] get_IdentityToken() { }

	public RealUserStatus get_RealUserStatus() { }

	public string get_State() { }

}

