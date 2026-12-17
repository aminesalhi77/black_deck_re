namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public class NetworkError : IError
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, DictionaryEntry, String> <>9__14_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String, DictionaryEntry, String> <>9__14_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <ConstructFrom>b__14_0(string current, DictionaryEntry entry) { }

		[NullableContext(0)]
		internal string <ConstructFrom>b__14_1(string current, DictionaryEntry entry) { }

	}

	protected const string EMPTY_DESCRIPTION = ""; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Message>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Description>k__BackingField; //Field offset: 0x18
	private readonly string userReadableMessageKey; //Field offset: 0x20

	public override string Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Message
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string UserReadableMessage
	{
		 get { } //Length: 276
	}

	protected NetworkError(string message, string description, string userReadableMessageKey = null) { }

	public static NetworkError ConstructFrom(string message, string description) { }

	public static NetworkError ConstructFrom(string message, string description, bool isFatal) { }

	public static NetworkError ConstructFrom(Exception e, string addDescription = "", ISession session = null) { }

	public static NetworkError ConstructFrom(NetworkCode networkCode, string description = "") { }

	[CompilerGenerated]
	public override string get_Description() { }

	[CompilerGenerated]
	public override string get_Message() { }

	public override string get_UserReadableMessage() { }

	public static NetworkError HttpCodeToError(int httpCode, int grpcStatusCode, string addDescription, ISession session = null) { }

	public virtual string ToString() { }

}

