using System.Collections.Generic;
using Nakama;

namespace BlackDeck.Features;

public class CandidateNextChatCursor
{
	private readonly List<IApiChannelMessage> _messages;

	public IReadOnlyList<IApiChannelMessage> Messages => null;

	public string CacheableCursor { get; set; }

	public CandidateNextChatCursor()
	{
	}

	public CandidateNextChatCursor(IEnumerable<IApiChannelMessage> messages, string cacheableCursor)
	{
	}

	public CandidateNextChatCursor(IEnumerable<IApiChannelMessage> messages)
	{
	}

	public CandidateNextChatCursor(CandidateNextChatCursor otherCandidateNextChatCursor, int limit)
	{
	}

	public void AddMessage(IApiChannelMessage message)
	{
	}

	public void RemoveMessages(IEnumerable<IApiChannelMessage> removeMessages)
	{
	}

	public void InsertToBeginMessages(IEnumerable<IApiChannelMessage> addMessages)
	{
	}
}
