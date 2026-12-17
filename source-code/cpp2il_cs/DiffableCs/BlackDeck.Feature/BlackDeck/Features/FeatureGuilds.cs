namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public class FeatureGuilds : FeatureBase, IFeatureGuilds, IFeature, IFeatureUpdate
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__132_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__132_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Boolean> <>9__172_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GuildRequestFragmentSendHelp>b__132_1(IDataModelItem l) { }

		[NullableContext(0)]
		internal int <GuildRequestFragmentSendHelp>b__132_2(IDataModelItem i) { }

		internal bool <SetGuildInfoAsync>b__172_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_0
	{
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Action callBack; //Field offset: 0x18
		public bool isLoadPanel; //Field offset: 0x20
		public bool isOpenPopUps; //Field offset: 0x21
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<Boolean, IBaseWindow> actionNotGuild; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<Boolean, IBaseWindow> <>9__1; //Field offset: 0x30

		public <>c__DisplayClass112_0() { }

		internal IBaseWindow <OpenGuildsAsync>b__0(bool isLoadProcess) { }

		internal IBaseWindow <OpenGuildsAsync>b__1(bool isChange) { }

		internal IBaseWindow <OpenGuildsAsync>b__3(bool isChange) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<Boolean, IBaseWindow> openGuildList; //Field offset: 0x10

		public <>c__DisplayClass112_1() { }

		[NullableContext(2)]
		internal IBaseWindow <OpenGuildsAsync>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_2
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<Boolean, IBaseWindow> openGuildLobby; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass112_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass112_2() { }

		[NullableContext(2)]
		internal IBaseWindow <OpenGuildsAsync>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass132_0
	{
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string helpId; //Field offset: 0x18

		public <>c__DisplayClass132_0() { }

		internal bool <GuildRequestFragmentSendHelp>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass139_0
	{
		[Nullable(0)]
		public string userId; //Field offset: 0x10

		public <>c__DisplayClass139_0() { }

		[NullableContext(0)]
		internal bool <IsUserGuild>b__0(NetworkUserInfo u) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass141_0
	{
		[Nullable(0)]
		public string userId; //Field offset: 0x10

		public <>c__DisplayClass141_0() { }

		[NullableContext(0)]
		internal bool <GetUserInfo>b__0(NetworkUserInfo u) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass163_0
	{
		public GuildBossType bossType; //Field offset: 0x10
		public GuildBossDifficulty difficulty; //Field offset: 0x14

		public <>c__DisplayClass163_0() { }

		[NullableContext(0)]
		internal bool <UpdateUserDamage>b__0(NetworkGuildBossInfo b) { }

		[NullableContext(0)]
		internal bool <UpdateUserDamage>b__1(NetworkGuildBossDifficulty b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass165_0
	{
		[Nullable(0)]
		public NetworkGuildBossInfo guildBoss; //Field offset: 0x10

		public <>c__DisplayClass165_0() { }

		[NullableContext(0)]
		internal bool <UpdateInfoGuildBosses>b__0(NetworkGuildBossInfo b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass165_1
	{
		[Nullable(0)]
		public NetworkGuildBossDifficulty updateDifficulty; //Field offset: 0x10

		public <>c__DisplayClass165_1() { }

		[NullableContext(0)]
		internal bool <UpdateInfoGuildBosses>b__1(NetworkGuildBossDifficulty d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass166_0
	{
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x10

		public <>c__DisplayClass166_0() { }

		[NullableContext(0)]
		internal bool <UpdateChampionStatusInvoke>b__0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass167_0
	{
		[Nullable(0)]
		public NetworkGuildWarInfo warInfo; //Field offset: 0x10

		public <>c__DisplayClass167_0() { }

		[NullableContext(0)]
		internal bool <UpdateGuildWarInfos>b__0(NetworkGuildWarInfo w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass168_0
	{
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x10

		public <>c__DisplayClass168_0() { }

		[NullableContext(0)]
		internal bool <UpdateGuildWarGuildsInfo>b__0(NetworkGuildInfo g) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass169_0
	{
		[Nullable(0)]
		public NetworkGuildWarAction action; //Field offset: 0x10

		public <>c__DisplayClass169_0() { }

		[NullableContext(0)]
		internal bool <UpdateGuildWarActions>b__0(NetworkGuildWarAction a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass170_0
	{
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x10

		public <>c__DisplayClass170_0() { }

		[NullableContext(0)]
		internal bool <UpdateGuildWarChampions>b__0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass171_0
	{
		[Nullable(0)]
		public string guildId; //Field offset: 0x10

		public <>c__DisplayClass171_0() { }

		[NullableContext(0)]
		internal bool <RemoveInvalidGuildFromSearch>b__0(NetworkGuildInfo g) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass175_0
	{
		[Nullable(0)]
		public IDataModelArenaPlayer arenaPlayer; //Field offset: 0x10

		public <>c__DisplayClass175_0() { }

		[NullableContext(0)]
		internal bool <LoadArenaPlayerInfo>b__0(IDataModelArenaPlayer e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass176_0
	{
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x10

		public <>c__DisplayClass176_0() { }

		[NullableContext(0)]
		internal bool <LoadArenaPlayerInfo>b__0(IDataModelArenaPlayer e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass180_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public KeyValuePair<GuildBossType, IDataModelGuildBoss> bossPair; //Field offset: 0x10

		public <>c__DisplayClass180_0() { }

		[NullableContext(0)]
		internal bool <GuildBossesValidateDamages>b__0(NetworkGuildBossInfo b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass180_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public KeyValuePair<GuildBossDifficulty, IDataModelGuildBossDifficulty> difficultyPair; //Field offset: 0x10

		public <>c__DisplayClass180_1() { }

		[NullableContext(0)]
		internal bool <GuildBossesValidateDamages>b__1(NetworkGuildBossDifficulty d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass189_0
	{
		[Nullable(0)]
		public string userId; //Field offset: 0x10

		public <>c__DisplayClass189_0() { }

		[NullableContext(0)]
		internal bool <GetUserGuildRole>b__0(NetworkUserInfo u) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass191_0
	{
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x10

		public <>c__DisplayClass191_0() { }

		[NullableContext(0)]
		internal bool <UpdateGuild>b__0(NetworkGuildInfo g) { }

	}

	[CompilerGenerated]
	private struct <AutoJoin>d__110 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<NetworkGuildInfo> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClearGuildData>d__173 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildLeave> <>u__1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildChatClear> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetGuildInfo>d__120 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<NetworkGuildInfo> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildInfo>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildAnnouncementUpdate>d__126 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string message; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildAutoJoin>d__121 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<NetworkGuildInfo> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string language; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		public bool guildPopup; //Field offset: 0x38
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultGuildAutoJoin> <requestGuildJoinRequest>5__2; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildAutoJoin>> <>u__1; //Field offset: 0x48
		private Awaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildJoinAccept>d__123 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string userId; //Field offset: 0x20
		[Nullable(0)]
		public string messageId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildJoinReject>d__124 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string userId; //Field offset: 0x20
		[Nullable(0)]
		public string messageId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildJoinRequest>d__122 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string guildId; //Field offset: 0x20
		[Nullable(0)]
		public string requestMessage; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultGuildJoin> <requestGuildJoinRequest>5__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildJoin>> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildLeave>d__129 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private string <guildId>5__2; //Field offset: 0x30
		private GuildRole <role>5__3; //Field offset: 0x38
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultGuildInfo> <requestGuildLeave>5__4; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildInfo>> <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildLeave> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildNextLeaderInfo>d__130 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<NetworkUserInfo> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultUserInfo>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildRequestFragmentSendHelp>d__132 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IChatMessageFragmentsRequest message; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public int count; //Field offset: 0x30
		public int chapterIndex; //Field offset: 0x34
		[Nullable(0)]
		private <>c__DisplayClass132_0 <>8__1; //Field offset: 0x38
		[Nullable(0)]
		private string <cardId>5__2; //Field offset: 0x40
		[Nullable(0)]
		private string <targetUserId>5__3; //Field offset: 0x48
		[Nullable(0)]
		private string <messageId>5__4; //Field offset: 0x50
		private int <leftCount>5__5; //Field offset: 0x58
		private SourceData <source>5__6; //Field offset: 0x60
		private Awaiter <>u__1; //Field offset: 0x70
		private int <addExp>5__7; //Field offset: 0x80
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultFragmentsSendHelp> <requestGuildFragmentSendHelp>5__8; //Field offset: 0x88
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultFragmentsSendHelp>> <>u__2; //Field offset: 0x90
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildFragmentsSend> <>u__3; //Field offset: 0xA8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildRequestFragmentsHelp>d__131 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		public int maxFragmentsCount; //Field offset: 0x20
		[Nullable(0)]
		public string cardId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultFragmentsHelp> <requestGuildFragmentHelp>5__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultFragmentsHelp>> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildFragmentsHelp> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildRequestFragmentsHelpSpeedUp>d__134 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string messageId; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultRemoveFragmentsHelp>> <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildFragmentsHelpSpeedUp> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildSearch>d__118 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"resetOpen", "resetLangTag"})]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<Boolean, Boolean>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string nameFilter; //Field offset: 0x28
		public Nullable<Boolean> isOpen; //Field offset: 0x30
		[Nullable(0)]
		public string language; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultGuildSearch> <request>5__2; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildSearch>> <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildSearchNext>d__119 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildSearch>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildUserDemote>d__128 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string userId; //Field offset: 0x28
		public bool clearMessages; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		private GuildRole <roleOld>5__2; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildUserPromote>d__127 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string userId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private GuildRole <roleOld>5__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <JoinGuildInfoAsync>d__190 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildJoin> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <KickedAsync>d__174 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadArenaPlayerInfo>d__175 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataModelArenaPlayer arenaPlayer; //Field offset: 0x28
		public bool isShowPreloader; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass175_0 <>8__1; //Field offset: 0x40
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x48
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x50
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultArenaInfo>> <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadArenaPlayerInfo>d__176 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x28
		public bool isShowPreloader; //Field offset: 0x30
		public bool attackDeck; //Field offset: 0x31
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass176_0 <>8__1; //Field offset: 0x40
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x48
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<String> <decks>5__2; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultArenaInfo>> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadGuildInfo>d__177 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		public bool isShowPreloader; //Field offset: 0x20
		[Nullable(0)]
		public string guildId; //Field offset: 0x28
		public bool isDisableSendWars; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildInfo>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenChampionInfoAsync>d__117 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool attackDeck; //Field offset: 0x18
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x28
		public int deckIndex; //Field offset: 0x30
		public bool forceSelectButtonsState; //Field offset: 0x34
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private ChampionInfoPopUp <championInfoPopUp>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 1, 1})]
		private Dictionary<String, ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>> <cache>5__3; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private ValueTuple<IDataModelArenaPlayer, NetworkGuildInfo> <playerPair>5__4; //Field offset: 0x50
		[Nullable(0)]
		private Awaiter<ValueTuple<IDataModelArenaPlayer, NetworkGuildInfo>> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenGuildsAsync>d__112 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public Action callBack; //Field offset: 0x20
		public bool isLoadPanel; //Field offset: 0x28
		public bool isOpenPopUps; //Field offset: 0x29
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass112_0 <>8__1; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenPlayerInfoAsync>d__115 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataModelArenaPlayer arenaPlayer; //Field offset: 0x18
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		public bool isPlayerInfoUpdated; //Field offset: 0x38
		public bool attackDeck; //Field offset: 0x39
		[Nullable(0)]
		public IDataModelArenaLog log; //Field offset: 0x40
		[Nullable(0)]
		private IDataModelArenaPlayer <arenaPlayerOrigin>5__2; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<ValueTuple<IDataModelArenaPlayer, NetworkGuildInfo>> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestGuildAddExpAsync>d__162 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		public int addExp; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		public SourceData source; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestGuildBuyShopItem>d__156 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IConfigGuildShopSlot configGuildShopSlot; //Field offset: 0x20
		public int buyCount; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private DataRequestGuildBuyShopItem <request>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildBuyShopItem> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestGuildCreate>d__135 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<NetworkGuildInfo, GuildJoinType>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string name; //Field offset: 0x30
		[Nullable(0)]
		public string description; //Field offset: 0x38
		[Nullable(0)]
		public string avatarUrl; //Field offset: 0x40
		public bool isOpen; //Field offset: 0x48
		public int minRank; //Field offset: 0x4C
		[Nullable(0)]
		public string language; //Field offset: 0x50
		public CancellationToken token; //Field offset: 0x58
		private GuildJoinType <guildJoinType>5__2; //Field offset: 0x60
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultGuildCreate> <requestGuildCreate>5__3; //Field offset: 0x68
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildCreate>> <>u__1; //Field offset: 0x70
		private Awaiter <>u__2; //Field offset: 0x88
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildCreate> <>u__3; //Field offset: 0x98

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestGuildEdit>d__125 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string name; //Field offset: 0x28
		[Nullable(0)]
		public string description; //Field offset: 0x30
		[Nullable(0)]
		public string avatarUrl; //Field offset: 0x38
		public bool isOpen; //Field offset: 0x40
		public int minRank; //Field offset: 0x44
		[Nullable(0)]
		public string language; //Field offset: 0x48
		public int maxCount; //Field offset: 0x50
		public CancellationToken token; //Field offset: 0x58
		[Nullable(0)]
		private string <oldName>5__2; //Field offset: 0x60
		[Nullable(0)]
		private string <oldDescription>5__3; //Field offset: 0x68
		[Nullable(0)]
		private string <oldAvatarUrl>5__4; //Field offset: 0x70
		private bool <oldIntroType>5__5; //Field offset: 0x78
		[Nullable(0)]
		private string <oldLanguage>5__6; //Field offset: 0x80
		private int <oldMinRank>5__7; //Field offset: 0x88
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x90

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetGuildInfoAsync>d__172 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TimeOutRemoveFragmentsHelp>d__187 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuilds <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultRemoveFragmentsHelp>> <>u__1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildFragmentsHelpClear> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<NetworkGuildInfo> OnGuildChanged; //Field offset: 0x10
	[CompilerGenerated]
	private Action<IDataModelArenaPlayer> OnArenaPlayerChanged; //Field offset: 0x18
	[CompilerGenerated]
	private Action OnJoinLeaveGuild; //Field offset: 0x20
	[CompilerGenerated]
	private Action<String> OnGuildRemoved; //Field offset: 0x28
	[CompilerGenerated]
	private Action<NetworkGuildInfo> OnGuildJoin; //Field offset: 0x30
	[CompilerGenerated]
	private Action OnGuildLeave; //Field offset: 0x38
	[CompilerGenerated]
	private Action OnSearchGuildsChanged; //Field offset: 0x40
	[CompilerGenerated]
	private Action<Boolean> OnRoleChanged; //Field offset: 0x48
	[CompilerGenerated]
	private Action OnGuildChatOpened; //Field offset: 0x50
	[CompilerGenerated]
	private Action OnGuildChatClosed; //Field offset: 0x58
	[CompilerGenerated]
	private Action<String> OnAnnouncementChanged; //Field offset: 0x60
	[CompilerGenerated]
	private Action<String> OnGuildArenaPlayerLeave; //Field offset: 0x68
	[CompilerGenerated]
	private Action OnGuildBossesChanged; //Field offset: 0x70
	[CompilerGenerated]
	private Action OnGuildInfoUpdated; //Field offset: 0x78
	[CompilerGenerated]
	private Action OnGuildWarsChanged; //Field offset: 0x80
	[CompilerGenerated]
	private Action OnFragmentRequestQueueChanged; //Field offset: 0x88
	private NetworkGuildBosses _guildBosses; //Field offset: 0x90
	private NetworkGuildWars _guildWars; //Field offset: 0x98
	private bool _isAnySetGuildInfo; //Field offset: 0xA0
	private INetworkBackendGuildsApi _backendGuildsApi; //Field offset: 0xA8
	private FeatureGuildChat _featureGuildChat; //Field offset: 0xB0
	private IFeatureArena _featureArena; //Field offset: 0xB8
	private IFeatureTimer _featureTimer; //Field offset: 0xC0
	private IFeatureMissions _featureMissions; //Field offset: 0xC8
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0xD0
	private IFeatureGods _featureGods; //Field offset: 0xD8
	private IFeatureBattle _featureBattle; //Field offset: 0xE0
	private IFeaturePlayer _featurePlayer; //Field offset: 0xE8
	private IFeatureTutorial _featureTutorial; //Field offset: 0xF0
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xF8
	private DataFeatureGuilds _dataFeatureGuilds; //Field offset: 0x100
	private DataFeatureGuildShop _dataFeatureGuildShop; //Field offset: 0x108
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x110
	private readonly List<NetworkGuildInfo> _searchGuilds; //Field offset: 0x118
	private string _searchGuildsNextCursor; //Field offset: 0x120
	private string _searchGuildsNameFilter; //Field offset: 0x128
	private Nullable<Boolean> _searchGuildsIsOpen; //Field offset: 0x130
	private string _searchGuildsLanguage; //Field offset: 0x138
	private bool _isDirtySearchGuilds; //Field offset: 0x140
	private string _currentWarId; //Field offset: 0x148
	private readonly Queue<INetworkEventReceivedChannelMessage> _eventReceivedChannelMessages; //Field offset: 0x150
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1})]
	private readonly Dictionary<String, ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>> _dataPlayersCache; //Field offset: 0x158
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 1, 0, 1, 1})]
	private readonly Dictionary<String, Dictionary`2<String, ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>>> _championsAttackCache; //Field offset: 0x160
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 1, 0, 1, 1})]
	private readonly Dictionary<String, Dictionary`2<String, ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>>> _championsDefendCache; //Field offset: 0x168
	private readonly Queue<String> _fragmentRequestQueue; //Field offset: 0x170
	[CompilerGenerated]
	private int <ActiveGuildJoinRequestCount>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private int <ActiveGuildBansCount>k__BackingField; //Field offset: 0x17C

	public override event Action<String> OnAnnouncementChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<IDataModelArenaPlayer> OnArenaPlayerChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnFragmentRequestQueueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<String> OnGuildArenaPlayerLeave
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnGuildBossesChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<NetworkGuildInfo> OnGuildChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnGuildChatClosed
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnGuildChatOpened
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnGuildInfoUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<NetworkGuildInfo> OnGuildJoin
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnGuildLeave
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<String> OnGuildRemoved
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnGuildWarsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnJoinLeaveGuild
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<Boolean> OnRoleChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnSearchGuildsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public private override int ActiveGuildBansCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override int ActiveGuildJoinRequestCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override NetworkGuildBosses GuildBosses
	{
		 get { } //Length: 8
	}

	public override string GuildId
	{
		 get { } //Length: 44
	}

	[Nullable(2)]
	public override NetworkGuildInfo GuildInfo
	{
		[NullableContext(2)]
		 get { } //Length: 28
	}

	public override GuildRole GuildRole
	{
		 get { } //Length: 268
	}

	public override string GuildShard
	{
		 get { } //Length: 44
	}

	public override NetworkGuildWars GuildWars
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<NetworkGuildInfo> SearchGuilds
	{
		 get { } //Length: 8
	}

	public FeatureGuilds() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <get_GuildRole>b__88_0(NetworkUserInfo u) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GuildJoinRequest>b__122_0(NetworkUserInfo u) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnUpdateGuildInfo>b__178_0(NetworkUserInfo u) { }

	[CompilerGenerated]
	public override void add_OnAnnouncementChanged(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnArenaPlayerChanged(Action<IDataModelArenaPlayer> value) { }

	[CompilerGenerated]
	public override void add_OnFragmentRequestQueueChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnGuildArenaPlayerLeave(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnGuildBossesChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnGuildChanged(Action<NetworkGuildInfo> value) { }

	[CompilerGenerated]
	public override void add_OnGuildChatClosed(Action value) { }

	[CompilerGenerated]
	public override void add_OnGuildChatOpened(Action value) { }

	[CompilerGenerated]
	public override void add_OnGuildInfoUpdated(Action value) { }

	[CompilerGenerated]
	public override void add_OnGuildJoin(Action<NetworkGuildInfo> value) { }

	[CompilerGenerated]
	public override void add_OnGuildLeave(Action value) { }

	[CompilerGenerated]
	public override void add_OnGuildRemoved(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnGuildWarsChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnJoinLeaveGuild(Action value) { }

	[CompilerGenerated]
	public override void add_OnRoleChanged(Action<Boolean> value) { }

	[CompilerGenerated]
	public override void add_OnSearchGuildsChanged(Action value) { }

	private void ArenaPlayerChangedInvoke(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo) { }

	[AsyncStateMachine(typeof(<AutoJoin>d__110))]
	public override UniTask AutoJoin() { }

	public override bool CanSendAnnouncement(out TimeSpan leftTime) { }

	public override bool CanSendFragmentsHelpRequest() { }

	public override bool CheckCreateGuild() { }

	public override bool CheckRoleAction(GuildRoleAction roleAction) { }

	private void CheckTutorialAutoChampions() { }

	[AsyncStateMachine(typeof(<ClearGuildData>d__173))]
	private UniTask ClearGuildData(CancellationToken token) { }

	private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase) { }

	[CompilerGenerated]
	public override int get_ActiveGuildBansCount() { }

	[CompilerGenerated]
	public override int get_ActiveGuildJoinRequestCount() { }

	public override NetworkGuildBosses get_GuildBosses() { }

	public override string get_GuildId() { }

	[NullableContext(2)]
	public override NetworkGuildInfo get_GuildInfo() { }

	public override GuildRole get_GuildRole() { }

	public override string get_GuildShard() { }

	public override NetworkGuildWars get_GuildWars() { }

	public override IReadOnlyList<NetworkGuildInfo> get_SearchGuilds() { }

	public override int GetAlerts() { }

	public override Nullable<Int32> GetCurrentGuildExp() { }

	public override TimeSpan GetFragmentsHelpRequestCooldownTime() { }

	public override int GetGuildChatAlerts() { }

	[AsyncStateMachine(typeof(<GetGuildInfo>d__120))]
	public override UniTask<NetworkGuildInfo> GetGuildInfo(CancellationToken token) { }

	public override Nullable<Int32> GetGuildLevel() { }

	public override string GetGuildQuestsResetTimeString() { }

	public override string GetGuildShopResetTimeString() { }

	public override string GetGuildShopSlotTimerString(IConfigGuildShopSlot slotConfig) { }

	public override string GetLegendarySundayLeftTime() { }

	public override string GetSearchGuildsNextCursor() { }

	public override IReadOnlyList<IDataModelItem> GetShopSlotLootById(string slotId, IGameRandom random = null) { }

	private GuildRole GetUserGuildRole(string userId) { }

	public override NetworkUserInfo GetUserInfo(string userId) { }

	[AsyncStateMachine(typeof(<GuildAnnouncementUpdate>d__126))]
	[NullableContext(0)]
	public override UniTask<Boolean> GuildAnnouncementUpdate(string message, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildAutoJoin>d__121))]
	public override UniTask<NetworkGuildInfo> GuildAutoJoin(string language, bool guildPopup, CancellationToken token) { }

	private void GuildBossesChangedInvoke() { }

	private void GuildBossesValidateDamages() { }

	private void GuildChangedInvoke(NetworkGuildInfo guildInfo, GuildChangeStatsType type = 0) { }

	[AsyncStateMachine(typeof(<GuildJoinAccept>d__123))]
	public override UniTask GuildJoinAccept(string userId, string messageId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildJoinReject>d__124))]
	public override UniTask GuildJoinReject(string userId, string messageId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildJoinRequest>d__122))]
	public override UniTask GuildJoinRequest(string guildId, string requestMessage, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildLeave>d__129))]
	[NullableContext(0)]
	public override UniTask<Boolean> GuildLeave(CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildNextLeaderInfo>d__130))]
	public override UniTask<NetworkUserInfo> GuildNextLeaderInfo(CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildRequestFragmentSendHelp>d__132))]
	public override UniTask GuildRequestFragmentSendHelp(IChatMessageFragmentsRequest message, int count, int chapterIndex, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildRequestFragmentsHelp>d__131))]
	public override UniTask GuildRequestFragmentsHelp(int maxFragmentsCount, string cardId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildRequestFragmentsHelpSpeedUp>d__134))]
	public override UniTask GuildRequestFragmentsHelpSpeedUp(string messageId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildSearch>d__118))]
	public override UniTask<ValueTuple`2<Boolean, Boolean>> GuildSearch(string nameFilter, Nullable<Boolean> isOpen, string language, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildSearchNext>d__119))]
	public override UniTask GuildSearchNext(CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildUserDemote>d__128))]
	[NullableContext(0)]
	public override UniTask<Boolean> GuildUserDemote(string userId, bool clearMessages, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildUserPromote>d__127))]
	[NullableContext(0)]
	public override UniTask<Boolean> GuildUserPromote(string userId, CancellationToken token) { }

	private void GuildWarsChangedInvoke() { }

	private void GuildWarsValidate() { }

	public override void InvokeOnGuildChatClosed() { }

	public override bool IsGuildShopTimerSlotLocked(IConfigGuildShopSlot slotConfig) { }

	public override bool IsHaveGuild() { }

	public override bool IsMyGuild(string guildId) { }

	public override bool IsNeedShowJoinedPopUp() { }

	public override bool IsNeedShowKickedPopUp() { }

	public override bool IsNextLeader() { }

	public override bool IsQueueGuildRequestFragmentSendHelp(string helpId) { }

	public override bool IsRoleChanged(out bool isPromoted) { }

	public override bool IsSupportGuilds() { }

	public override bool IsUserGuild(NetworkGuildInfo guildInfo, string userId) { }

	public override void JoinedPopUpShowed() { }

	public override void JoinGuildInfo(NetworkGuildInfo guildInfo) { }

	[AsyncStateMachine(typeof(<JoinGuildInfoAsync>d__190))]
	private UniTask JoinGuildInfoAsync(NetworkGuildInfo guildInfo, CancellationToken token) { }

	[AsyncStateMachine(typeof(<KickedAsync>d__174))]
	private UniTask KickedAsync(CancellationToken token) { }

	public override void KickedPopUpShowed() { }

	[AsyncStateMachine(typeof(<LoadArenaPlayerInfo>d__176))]
	private UniTask<ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>> LoadArenaPlayerInfo(NetworkGuildWarChampion champion, NetworkGuildInfo guildInfo, bool attackDeck, bool isShowPreloader, CancellationToken token) { }

	[AsyncStateMachine(typeof(<LoadArenaPlayerInfo>d__175))]
	private UniTask<ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>> LoadArenaPlayerInfo(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool isShowPreloader, CancellationToken token) { }

	[AsyncStateMachine(typeof(<LoadGuildInfo>d__177))]
	private UniTask LoadGuildInfo(string guildId, bool isShowPreloader, bool isDisableSendWars, CancellationToken token) { }

	private void OmArenaPlayerLeave(IEventBase eventBase) { }

	public virtual void OnDispose() { }

	private void OnGuildInfoUpdatedInvoke() { }

	public virtual void OnInitialized() { }

	private void OnPlayerIsBannedChanged() { }

	private void OnReceivedChannelMessage(IEventBase eventBase) { }

	private void OnTimerUpdated() { }

	public override void OnUpdate(float deltaTime) { }

	private void OnUpdateGuildInfo(IEventBase eventBase) { }

	public override void OpenChampionInfo(NetworkGuildWarChampion champion, bool attackDeck = false, int deckIndex = -1, bool forceSelectButtonsState = false) { }

	[AsyncStateMachine(typeof(<OpenChampionInfoAsync>d__117))]
	private UniTask OpenChampionInfoAsync(NetworkGuildWarChampion champion, bool attackDeck, int deckIndex, bool forceSelectButtonsState, CancellationToken token) { }

	public override void OpenGuild(NetworkGuildInfo guildInfo, bool isShowPreloader = false, bool isDisableSendWars = false) { }

	public override void OpenGuilds(bool isLoadPanel = false, bool isOpenPopUps = true, Action callBack = null) { }

	[AsyncStateMachine(typeof(<OpenGuildsAsync>d__112))]
	private UniTask OpenGuildsAsync(bool isLoadPanel, bool isOpenPopUps, Action callBack, CancellationToken token) { }

	public override void OpenPlayerInfo(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, IDataModelArenaLog log = null) { }

	[AsyncStateMachine(typeof(<OpenPlayerInfoAsync>d__115))]
	private UniTask OpenPlayerInfoAsync(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool attackDeck, bool isPlayerInfoUpdated, IDataModelArenaLog log, CancellationToken token) { }

	[CompilerGenerated]
	public override void remove_OnAnnouncementChanged(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnArenaPlayerChanged(Action<IDataModelArenaPlayer> value) { }

	[CompilerGenerated]
	public override void remove_OnFragmentRequestQueueChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnGuildArenaPlayerLeave(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnGuildBossesChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnGuildChanged(Action<NetworkGuildInfo> value) { }

	[CompilerGenerated]
	public override void remove_OnGuildChatClosed(Action value) { }

	[CompilerGenerated]
	public override void remove_OnGuildChatOpened(Action value) { }

	[CompilerGenerated]
	public override void remove_OnGuildInfoUpdated(Action value) { }

	[CompilerGenerated]
	public override void remove_OnGuildJoin(Action<NetworkGuildInfo> value) { }

	[CompilerGenerated]
	public override void remove_OnGuildLeave(Action value) { }

	[CompilerGenerated]
	public override void remove_OnGuildRemoved(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnGuildWarsChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnJoinLeaveGuild(Action value) { }

	[CompilerGenerated]
	public override void remove_OnRoleChanged(Action<Boolean> value) { }

	[CompilerGenerated]
	public override void remove_OnSearchGuildsChanged(Action value) { }

	private void RemoveInvalidGuildFromSearch(string guildId) { }

	[AsyncStateMachine(typeof(<RequestGuildAddExpAsync>d__162))]
	[NullableContext(0)]
	public override UniTask<Boolean> RequestGuildAddExpAsync(int addExp, SourceData source, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RequestGuildBuyShopItem>d__156))]
	public override UniTask<IReadOnlyList`1<IDataModelItem>> RequestGuildBuyShopItem(IConfigGuildShopSlot configGuildShopSlot, int buyCount, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RequestGuildCreate>d__135))]
	public override UniTask<ValueTuple`2<NetworkGuildInfo, GuildJoinType>> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RequestGuildEdit>d__125))]
	public override UniTask<Boolean> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, CancellationToken token) { }

	public override void SaveRoleInPlayer() { }

	[CompilerGenerated]
	private void set_ActiveGuildBansCount(int value) { }

	[CompilerGenerated]
	private void set_ActiveGuildJoinRequestCount(int value) { }

	public override void SetActiveGuildBansCount(int activeGuildBansCount) { }

	public override void SetActiveGuildJoinRequestCount(int activeGuildApplicationsCount) { }

	public override void SetGuildInfo(NetworkGuildInfo guildInfo, GuildChangeStatsType type = 0) { }

	[AsyncStateMachine(typeof(<SetGuildInfoAsync>d__172))]
	private UniTask SetGuildInfoAsync(CancellationToken token) { }

	[AsyncStateMachine(typeof(<TimeOutRemoveFragmentsHelp>d__187))]
	private UniTask TimeOutRemoveFragmentsHelp(CancellationToken token) { }

	private void UpdateArenaPlayer(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo) { }

	private void UpdateChampionStatusInvoke(IEnumerable<NetworkGuildWarChampion> guildWarChampions) { }

	private void UpdateGuild(NetworkGuildInfo guildInfo) { }

	private void UpdateGuildWarActions(IReadOnlyList<NetworkGuildWarAction> guildWarActions) { }

	private void UpdateGuildWarChampions(IReadOnlyList<NetworkGuildWarChampion> guildWarChampions, bool isRemove) { }

	private void UpdateGuildWarGuildsInfo(IReadOnlyList<NetworkGuildInfo> guildsInfo, bool isRemove) { }

	private void UpdateGuildWarInfos(IReadOnlyList<NetworkGuildWarInfo> guildWarInfos, bool isRemove) { }

	private void UpdateInfoGuildBosses(NetworkGuildBosses guildBosses) { }

	private void UpdatePlayersCache(Dictionary<String, ValueTuple`2<IDataModelArenaPlayer, NetworkGuildInfo>> playersCache, NetworkGuildInfo guildInfo) { }

	public override void UpdateShopSlotLoot(string slotId, IGameRandom random = null) { }

	public override void UpdateUserDamage(GuildBossType bossType, GuildBossDifficulty difficulty, long userDamage, int revision) { }

}

