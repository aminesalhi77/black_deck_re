namespace AppleAuth.Interfaces;

[NullableContext(1)]
public interface ILoginWithAppleIdResponse
{

	public IAppleIDCredential AppleIDCredential
	{
		 get { } //Length: 0
	}

	public IAppleError Error
	{
		 get { } //Length: 0
	}

	public IPasswordCredential PasswordCredential
	{
		 get { } //Length: 0
	}

	public bool Success
	{
		 get { } //Length: 0
	}

	public IAppleIDCredential get_AppleIDCredential() { }

	public IAppleError get_Error() { }

	public IPasswordCredential get_PasswordCredential() { }

	public bool get_Success() { }

}

