namespace Nakama;

public interface IApiUser
{
	string AppleId { get; }

	string AvatarUrl { get; }

	string CreateTime { get; }

	string DisplayName { get; }

	string FacebookId { get; }

	string GoogleId { get; }

	string Id { get; }

	string Metadata { get; }

	string UpdateTime { get; }
}
