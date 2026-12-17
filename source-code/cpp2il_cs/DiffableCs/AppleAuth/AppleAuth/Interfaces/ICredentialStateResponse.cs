namespace AppleAuth.Interfaces;

[NullableContext(1)]
public interface ICredentialStateResponse
{

	public CredentialState CredentialState
	{
		 get { } //Length: 0
	}

	public IAppleError Error
	{
		 get { } //Length: 0
	}

	public bool Success
	{
		 get { } //Length: 0
	}

	public CredentialState get_CredentialState() { }

	public IAppleError get_Error() { }

	public bool get_Success() { }

}

