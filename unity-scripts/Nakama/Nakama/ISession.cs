using System;

namespace Nakama;

public interface ISession
{
	string AuthToken { get; }

	bool Created { get; }

	long CreateTime { get; }

	long ExpireTime { get; }

	bool IsExpired { get; }

	long RefreshExpireTime { get; }

	string RefreshToken { get; }

	string Username { get; }

	string UserId { get; }

	bool HasExpired(DateTime offset);

	bool HasRefreshExpired(DateTime offset);
}
