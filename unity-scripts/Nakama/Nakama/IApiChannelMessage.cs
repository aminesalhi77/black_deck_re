namespace Nakama;

public interface IApiChannelMessage
{
	int Code { get; }

	string Content { get; }

	string CreateTime { get; }

	string MessageId { get; }

	bool Persistent { get; }

	string SenderId { get; }

	string UpdateTime { get; }

	string Username { get; }
}
