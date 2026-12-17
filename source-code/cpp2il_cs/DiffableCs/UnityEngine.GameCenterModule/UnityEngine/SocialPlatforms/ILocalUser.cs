namespace UnityEngine.SocialPlatforms;

public interface ILocalUser : IUserProfile
{

	public bool authenticated
	{
		 get { } //Length: 0
	}

	public void Authenticate(Action<Boolean> callback) { }

	public bool get_authenticated() { }

}

