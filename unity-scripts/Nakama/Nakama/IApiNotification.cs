namespace Nakama;

public interface IApiNotification
{
	int Code { get; }

	string Content { get; }

	string CreateTime { get; }

	string Id { get; }

	string SenderId { get; }

	string Subject { get; }
}
