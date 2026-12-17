namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureMail : IFeature
{

	public event Action<IDataModelLetter> OnLetterChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnLettersChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnLetterChanged(Action<IDataModelLetter> value) { }

	[CompilerGenerated]
	public void add_OnLettersChanged(Action value) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> ClaimRewards(IReadOnlyList<IDataModelLetter> letters, CancellationToken token) { }

	public UniTask<Boolean> CreateLetterWithGems(int gems, int coins, string letterId, string dynamicId, string source) { }

	public void DeleteAllRead() { }

	public int GetAlertCount() { }

	public string GetLetterButtonText(IDataModelLetter dataLetter) { }

	public IReadOnlyList<IDataModelLetter> GetLetters() { }

	public string GetLetterText(IDataModelLetter dataLetter) { }

	public string GetLetterTitle(IDataModelLetter dataLetter) { }

	public bool IsLetterLootValid(IReadOnlyList<IDataModelItem> letterLoot) { }

	public bool IsLetterValid(IDataModelLetter dataLetter, Nullable<DateTime> time = null) { }

	public bool IsWaitReactLootOverflowToMail() { }

	public UniTask LoadMailConfig(MailConfig mailConfig, Version migrateVersion, CancellationToken token) { }

	public void Read(IDataModelLetter dataLetter) { }

	public UniTask ReadNewMail(MailConfig mailConfig, CancellationToken token) { }

	[CompilerGenerated]
	public void remove_OnLetterChanged(Action<IDataModelLetter> value) { }

	[CompilerGenerated]
	public void remove_OnLettersChanged(Action value) { }

	public void RemoveNewBadgeLetters() { }

	public bool SetHoldEventLootOverflowToMail(bool isHold) { }

	public void ShowPriorityLetters() { }

}

