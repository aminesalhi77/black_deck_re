namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class Castle : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CastlePosition, Boolean> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__12_0(CastlePosition p) { }

	}

	[NullableContext(0)]
	internal class CastlePosition
	{
		public GuildWarPosition position; //Field offset: 0x10
		[Nullable(1)]
		public PositionButton button; //Field offset: 0x18

		public CastlePosition() { }

	}

	[SerializeField]
	private List<CastlePosition> positions; //Field offset: 0x30
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x38
	[SerializeField]
	private GameObject wallFullState; //Field offset: 0x40
	[SerializeField]
	private GameObject wallDestroyed1State; //Field offset: 0x48
	[SerializeField]
	private GameObject wallDestroyed2State; //Field offset: 0x50
	[SerializeField]
	private GameObject shipState; //Field offset: 0x58
	[SerializeField]
	private bool isWall; //Field offset: 0x60
	[SerializeField]
	private bool isShip; //Field offset: 0x61
	[SerializeField]
	private bool isNextWar; //Field offset: 0x62
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x68
	private readonly List<CastlePosition> _wallDestroyedPositions; //Field offset: 0x70

	public Castle() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(string attackerGuildId, IEnumerable<NetworkGuildWarChampion> champions, IEnumerable<NetworkGuildWarAction> actions, bool isCheckLock, string warId) { }

	public void SetupBackgroundImage() { }

}

