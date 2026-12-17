using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Nakama;

namespace BlackDeck;

public interface IFeatureGuildChat : IFeature
{
	bool IsWorkChat { get; }

	CancellationToken Token { get; }

	IReadOnlyList<IBaseChatMessage> Messages { get; }

	IReadOnlyDictionary<string, IUserPresence> Users { get; }

	event Action OnWorkChatChanged;

	event Action OnMessagesChanged;

	event Action OnUsersChanged;

	event Action OnLastReadMessageChanged;

	string GetPrevCursor();

	string GetNextCursor();

	bool IsAutoLoadPrev();

	bool IsAutoLoadNext();

	UniTask<NetworkResultListChannelMessages> GetMessagesAsync(bool isNext, bool isSetDirty, CancellationToken token);

	IChatNewMessagesLabel UpdateNewMessagesLabel();

	bool SaveLastReadMessage(string lastReadMessageId, ref long lastReadMessageCreateTime);

	UniTask WriteTextMessage(string message, CancellationToken token);

	int GetNewCount(string lastReadMessageId);

	void TransitionToNewMessages();

	void TransitionToNewMessagesEnd();

	int GetFragmentRequestsCount(IBaseChatMessage visibleElement, bool isUp);

	void CheckGuildFragments(NetworkGuildData validationData);

	int GetJoinRequestCount();
}
