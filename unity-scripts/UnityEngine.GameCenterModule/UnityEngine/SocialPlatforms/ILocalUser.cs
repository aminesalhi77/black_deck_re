using System;

namespace UnityEngine.SocialPlatforms;

public interface ILocalUser : IUserProfile
{
	bool authenticated { get; }

	void Authenticate(Action<bool> callback);
}
