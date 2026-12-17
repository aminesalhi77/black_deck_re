namespace AppleAuth.Interfaces;

[NullableContext(1)]
public interface IPasswordCredential : ICredential
{

	public string Password
	{
		 get { } //Length: 0
	}

	public string get_Password() { }

}

