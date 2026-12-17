namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class CandidateNextChatCursor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IApiChannelMessage> removeMessages; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <RemoveMessages>b__0(IApiChannelMessage m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_1
	{
		[Nullable(0)]
		public IApiChannelMessage m; //Field offset: 0x10

		public <>c__DisplayClass12_1() { }

		[NullableContext(0)]
		internal bool <RemoveMessages>b__1(IApiChannelMessage rM) { }

	}

	private readonly List<IApiChannelMessage> _messages; //Field offset: 0x10
	[CompilerGenerated]
	private string <CacheableCursor>k__BackingField; //Field offset: 0x18

	public string CacheableCursor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IReadOnlyList<IApiChannelMessage> Messages
	{
		 get { } //Length: 8
	}

	public CandidateNextChatCursor() { }

	public CandidateNextChatCursor(IEnumerable<IApiChannelMessage> messages, string cacheableCursor) { }

	public CandidateNextChatCursor(IEnumerable<IApiChannelMessage> messages) { }

	public CandidateNextChatCursor(CandidateNextChatCursor otherCandidateNextChatCursor, int limit) { }

	public void AddMessage(IApiChannelMessage message) { }

	[CompilerGenerated]
	public string get_CacheableCursor() { }

	public IReadOnlyList<IApiChannelMessage> get_Messages() { }

	public void InsertToBeginMessages(IEnumerable<IApiChannelMessage> addMessages) { }

	public void RemoveMessages(IEnumerable<IApiChannelMessage> removeMessages) { }

	[CompilerGenerated]
	public void set_CacheableCursor(string value) { }

}

