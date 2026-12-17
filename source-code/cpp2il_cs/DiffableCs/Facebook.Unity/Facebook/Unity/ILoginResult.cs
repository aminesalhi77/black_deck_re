namespace Facebook.Unity;

public interface ILoginResult : IResult
{

	public AccessToken AccessToken
	{
		 get { } //Length: 0
	}

	public AccessToken get_AccessToken() { }

}

