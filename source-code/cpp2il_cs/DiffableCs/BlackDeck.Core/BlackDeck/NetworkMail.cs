namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkMail
{
	public const int MAIL_ARENA_RESULT = 1; //Field offset: 0x0
	public const int MAIL_MAILBOX = 2; //Field offset: 0x0
	public int Code; //Field offset: 0x10
	public string UniqueId; //Field offset: 0x18
	public string Subject; //Field offset: 0x20
	public string Content; //Field offset: 0x28

	public NetworkMail() { }

}

