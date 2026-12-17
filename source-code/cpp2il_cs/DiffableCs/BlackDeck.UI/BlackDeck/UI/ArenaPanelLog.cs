namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaPanelLog : ArenaPanel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelArenaLog, Boolean> <>9__8_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelArenaLog, Boolean> <>9__8_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <OnRefresh>b__8_0(IDataModelArenaLog log) { }

		internal bool <OnRefresh>b__8_1(IDataModelArenaLog log) { }

	}

	[SerializeField]
	private Transform contentAttack; //Field offset: 0x30
	[SerializeField]
	private Transform contextDefence; //Field offset: 0x38
	[SerializeField]
	private TabsPanel panel; //Field offset: 0x40
	[SerializeField]
	[Space]
	private GameObject emptyLogAttack; //Field offset: 0x48
	[SerializeField]
	private GameObject emptyLogDefence; //Field offset: 0x50
	private readonly List<ArenaEnemyLogElement> _logsAttack; //Field offset: 0x58
	private readonly List<ArenaEnemyLogElement> _logsDefence; //Field offset: 0x60

	public ArenaPanelLog() { }

	public virtual void OnOpen(ITabInfoPayload payload) { }

	public virtual void OnRefresh() { }

	public virtual void ResetElement() { }

}

