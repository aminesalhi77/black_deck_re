namespace Nakama;

public interface IApiSession
{
	bool Created { get; }

	string RefreshToken { get; }

	string Token { get; }
}
