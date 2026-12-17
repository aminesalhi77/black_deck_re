namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "RankLocksConfig", menuName = "ScriptableObject/Configs/RankLocksConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class RankLocksConfig : BaseConfig, IConfigRankLocks
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public LockFeature feature; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[NullableContext(0)]
		internal bool <Get>b__0(RankLock x) { }

	}

	[Header("Rank Locks")]
	[SerializeField]
	private RankLock[] locks; //Field offset: 0x18
	[Header("Newbie Feature")]
	[SerializeField]
	private SerializableDateTimeUtc newbieUnclockDate; //Field offset: 0x20
	[Header("Feature Deep Linking")]
	[SerializeField]
	private bool isDeepLinkingEnabled; //Field offset: 0x28

	public override bool IsDeepLinkingEnabled
	{
		 get { } //Length: 8
	}

	public override IRankLock[] Locks
	{
		 get { } //Length: 8
	}

	public override DateTime NewbieUnlockDate
	{
		 get { } //Length: 28
	}

	public RankLocksConfig() { }

	public override IRankLock Get(LockFeature feature) { }

	public override bool get_IsDeepLinkingEnabled() { }

	public override IRankLock[] get_Locks() { }

	public override DateTime get_NewbieUnlockDate() { }

}

