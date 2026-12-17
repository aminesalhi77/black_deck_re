namespace UnityEngine.SocialPlatforms.Impl;

public class LocalUser : UserProfile, ILocalUser, IUserProfile
{
	private IUserProfile[] m_Friends; //Field offset: 0x40
	private bool m_Authenticated; //Field offset: 0x48
	private bool m_Underage; //Field offset: 0x49

	public override bool authenticated
	{
		 get { } //Length: 8
	}

	public LocalUser() { }

	public override void Authenticate(Action<Boolean> callback) { }

	public override bool get_authenticated() { }

	public void SetAuthenticated(bool value) { }

	public void SetUnderage(bool value) { }

}

