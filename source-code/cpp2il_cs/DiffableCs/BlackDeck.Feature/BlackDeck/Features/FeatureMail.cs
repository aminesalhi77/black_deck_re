namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureMail : FeatureBase, IFeatureMail, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__23_0; //Field offset: 0x8
		[Nullable(0)]
		public static Action <>9__24_0; //Field offset: 0x10
		[Nullable(0)]
		public static Action <>9__24_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<NetworkMail, Boolean> <>9__28_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<NetworkMail, String> <>9__31_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<NetworkMail, String> <>9__32_1; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IDataModelLetter, DateTime> <>9__33_1; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IDataModelLetter, UInt64> <>9__40_0; //Field offset: 0x40
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__40_1; //Field offset: 0x48
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__40_2; //Field offset: 0x50
		[Nullable(0)]
		public static Func<IDataModelLetter, Boolean> <>9__41_0; //Field offset: 0x58
		[Nullable(0)]
		public static Func<IDataModelLetter, UInt64> <>9__41_1; //Field offset: 0x60
		[Nullable(0)]
		public static Func<IDataModelLetter, Boolean> <>9__44_0; //Field offset: 0x68
		[Nullable(0)]
		public static Func<IDataModelLetter, Boolean> <>9__44_1; //Field offset: 0x70

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ulong <ClaimRewards>b__40_0(IDataModelLetter l) { }

		[NullableContext(0)]
		internal bool <ClaimRewards>b__40_1(IDataModelItem l) { }

		[NullableContext(0)]
		internal int <ClaimRewards>b__40_2(IDataModelItem i) { }

		[NullableContext(0)]
		internal bool <DeleteAllRead>b__41_0(IDataModelLetter l) { }

		[NullableContext(0)]
		internal ulong <DeleteAllRead>b__41_1(IDataModelLetter l) { }

		[NullableContext(0)]
		internal bool <GetAlertCount>b__44_0(IDataModelLetter l) { }

		[NullableContext(0)]
		internal bool <GetAlertCount>b__44_1(IDataModelLetter l) { }

		[NullableContext(0)]
		internal DateTime <GetLetters>b__33_1(IDataModelLetter l) { }

		internal void <InvokeLootOverflowToMail>b__23_0() { }

		[NullableContext(0)]
		internal string <LoadMailConfig>b__31_0(NetworkMail x) { }

		internal void <OnLootOverflow>b__24_0() { }

		internal void <OnLootOverflow>b__24_1() { }

		[NullableContext(0)]
		internal string <ReadNewMail>b__32_1(NetworkMail x) { }

		[NullableContext(0)]
		internal bool <SelectSystemMessages>b__28_0(NetworkMail x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		[Nullable(0)]
		public IDeckCard leader; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal void <OnLootOverflow>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public NetworkMail backendMail; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <BackendMailIdsOfMailsDeletedFromMailbox>b__0(IDataModelLetter l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> idsToDelete; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal void <ReadNewMail>b__0(NetworkMail m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		[Nullable(0)]
		public FeatureMail <>4__this; //Field offset: 0x10
		public DateTime time; //Field offset: 0x18

		public <>c__DisplayClass33_0() { }

		[NullableContext(0)]
		internal bool <GetLetters>b__0(IDataModelLetter l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(0)]
		public IDataModelLetter dataLetter; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		internal void <Read>b__0(ReadLetterRequest r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass46_0
	{
		[Nullable(0)]
		public string letterId; //Field offset: 0x10

		public <>c__DisplayClass46_0() { }

		[NullableContext(0)]
		internal bool <CreateLetterWithGems>b__0(MailLetterConfig letterConfig) { }

	}

	[CompilerGenerated]
	private struct <ClaimRewards>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IDataModelLetter> letters; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		public FeatureMail <>4__this; //Field offset: 0x30
		[Nullable(0)]
		private ClaimRewardLettersRequest <request>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDataModelItem> <rewards>5__3; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<ClaimRewardLettersRequest> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CleanupBackendMail>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> ids; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private INetworkBackendMailApi <mailBackend>5__2; //Field offset: 0x28
		private int <limit>5__3; //Field offset: 0x30
		private int <n>5__4; //Field offset: 0x34
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateLetterWithGems>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string letterId; //Field offset: 0x20
		public int gems; //Field offset: 0x28
		public int coins; //Field offset: 0x2C
		[Nullable(0)]
		public string dynamicId; //Field offset: 0x30
		[Nullable(0)]
		public string source; //Field offset: 0x38
		[Nullable(0)]
		public FeatureMail <>4__this; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CreateDynamicLetterRequest> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadBackendMail>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<List`1<NetworkMail>> <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkMailResponse>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadMailConfig>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureMail <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public MailConfig mailConfig; //Field offset: 0x28
		[Nullable(0)]
		public Version migrateVersion; //Field offset: 0x30
		[Nullable(0)]
		private List<NetworkMail> <allBackendMail>5__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<List<NetworkMail>> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<LoadMailConfigRequest> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadNewMail>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureMail <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass32_0 <>8__1; //Field offset: 0x28
		[Nullable(0)]
		public MailConfig mailConfig; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<NetworkMail> <allBackendMail>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<List<NetworkMail>> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaCheckMailDefense> <>u__2; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<Boolean> <>u__3; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float CHECK_MAIL_DELAY = 60; //Field offset: 0x0
	private DateTime _nextCheckMail; //Field offset: 0x10
	private IFeatureTimer _featureTimer; //Field offset: 0x18
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x20
	private IFeatureRewards _featureRewards; //Field offset: 0x28
	private IFeatureGuilds _featureGuilds; //Field offset: 0x30
	private IFeatureDecks _featureDecks; //Field offset: 0x38
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x40
	private DataFeatureMail _dataFeatureMail; //Field offset: 0x48
	private IBaseWindow _lastWindowBeforeLootOverflowToMail; //Field offset: 0x50
	private IDataEventLootOverflowToMail _eventLootOverflowToMail; //Field offset: 0x58
	private bool _isHoldEventLootOverflowToMail; //Field offset: 0x60
	[CompilerGenerated]
	private Action<IDataModelLetter> OnLetterChanged; //Field offset: 0x68
	[CompilerGenerated]
	private Action OnLettersChanged; //Field offset: 0x70

	public override event Action<IDataModelLetter> OnLetterChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnLettersChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public FeatureMail() { }

	[CompilerGenerated]
	public override void add_OnLetterChanged(Action<IDataModelLetter> value) { }

	[CompilerGenerated]
	public override void add_OnLettersChanged(Action value) { }

	public HashSet<String> BackendMailIdsOfDisabledMailTypes(MailConfig mailConfig, List<NetworkMail> allBackendMail) { }

	public HashSet<String> BackendMailIdsOfMailsDeletedFromMailbox(List<NetworkMail> allBackendMail) { }

	[AsyncStateMachine(typeof(<ClaimRewards>d__40))]
	public override UniTask<IReadOnlyList`1<IDataModelItem>> ClaimRewards(IReadOnlyList<IDataModelLetter> letters, CancellationToken token) { }

	[AsyncStateMachine(typeof(<CleanupBackendMail>d__30))]
	public UniTask CleanupBackendMail(HashSet<String> ids, CancellationToken token) { }

	[AsyncStateMachine(typeof(<CreateLetterWithGems>d__46))]
	public override UniTask<Boolean> CreateLetterWithGems(int gems, int coins, string letterId, string dynamicId, string source) { }

	public override void DeleteAllRead() { }

	public override int GetAlertCount() { }

	public override string GetLetterButtonText(IDataModelLetter dataLetter) { }

	public override IReadOnlyList<IDataModelLetter> GetLetters() { }

	public override string GetLetterText(IDataModelLetter dataLetter) { }

	public override string GetLetterTitle(IDataModelLetter dataLetter) { }

	private void InvokeLootOverflowToMail(IDataEventLootOverflowToMail eventLootOverflowToMail) { }

	private void InvokeOnLetterChanged(IEventBase eventBase) { }

	private void InvokeOnLettersChanged() { }

	public override bool IsLetterLootValid(IReadOnlyList<IDataModelItem> letterLoot) { }

	public override bool IsLetterValid(IDataModelLetter dataLetter, Nullable<DateTime> time = null) { }

	public override bool IsWaitReactLootOverflowToMail() { }

	[AsyncStateMachine(typeof(<LoadBackendMail>d__25))]
	private UniTask<List`1<NetworkMail>> LoadBackendMail(CancellationToken token) { }

	[AsyncStateMachine(typeof(<LoadMailConfig>d__31))]
	public override UniTask LoadMailConfig(MailConfig mailConfig, Version migrateVersion, CancellationToken token) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnLootOverflow(IEventBase eventBase) { }

	private void OnLootOverflowToMail(IEventBase eventBase) { }

	private List<MailLetterConfig> ParseMailboxMails(List<NetworkMail> allMail, MailConfig mailConfig) { }

	public override void Read(IDataModelLetter dataLetter) { }

	[AsyncStateMachine(typeof(<ReadNewMail>d__32))]
	public override UniTask ReadNewMail(MailConfig mailConfig, CancellationToken token) { }

	[CompilerGenerated]
	public override void remove_OnLetterChanged(Action<IDataModelLetter> value) { }

	[CompilerGenerated]
	public override void remove_OnLettersChanged(Action value) { }

	public override void RemoveNewBadgeLetters() { }

	public IEnumerable<NetworkMail> SelectSystemMessages(IEnumerable<NetworkMail> mails) { }

	public override bool SetHoldEventLootOverflowToMail(bool isHold) { }

	public override void ShowPriorityLetters() { }

}

