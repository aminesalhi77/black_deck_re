using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureMail : IFeature
{
	event Action<IDataModelLetter> OnLetterChanged;

	event Action OnLettersChanged;

	UniTask LoadMailConfig(MailConfig mailConfig, Version migrateVersion, CancellationToken token);

	UniTask ReadNewMail(MailConfig mailConfig, CancellationToken token);

	IReadOnlyList<IDataModelLetter> GetLetters();

	void ShowPriorityLetters();

	bool IsLetterValid(IDataModelLetter dataLetter, DateTime? time = null);

	string GetLetterTitle(IDataModelLetter dataLetter);

	string GetLetterText(IDataModelLetter dataLetter);

	string GetLetterButtonText(IDataModelLetter dataLetter);

	void Read(IDataModelLetter dataLetter);

	UniTask<IReadOnlyList<IDataModelItem>> ClaimRewards(IReadOnlyList<IDataModelLetter> letters, CancellationToken token);

	void DeleteAllRead();

	bool SetHoldEventLootOverflowToMail(bool isHold);

	bool IsWaitReactLootOverflowToMail();

	int GetAlertCount();

	void RemoveNewBadgeLetters();

	UniTask<bool> CreateLetterWithGems(int gems, int coins, string letterId, string dynamicId, string source);

	bool IsLetterLootValid(IReadOnlyList<IDataModelItem> letterLoot);
}
