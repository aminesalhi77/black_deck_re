namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SummonConfig", menuName = "ScriptableObject/SummonConfig")]
[Nullable(0)]
[NullableContext(1)]
internal class SummonConfig : BaseConfig, IConfigSummon, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal bool <GetSummonEvent>b__0(DataSummonEvent item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public IModuleConfigCards configCards; //Field offset: 0x10
		[Nullable(0)]
		public Func<String, CardConfig> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal CardConfig <GetCards>b__0(string x) { }

	}

	[CompilerGenerated]
	private sealed class <GetCards>d__14 : IEnumerable<DataSummonCard>, IEnumerable, IEnumerator<DataSummonCard>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private DataSummonCard <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		private IModuleConfigCards configCards; //Field offset: 0x28
		[Nullable(0)]
		public IModuleConfigCards <>3__configCards; //Field offset: 0x30
		[Nullable(0)]
		private IDataSummonPanelConfig summonPanelConfig; //Field offset: 0x38
		[Nullable(0)]
		public IDataSummonPanelConfig <>3__summonPanelConfig; //Field offset: 0x40
		[Nullable(0)]
		private <>c__DisplayClass14_0 <>8__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDataSummonItem> <>7__wrap1; //Field offset: 0x50

		private override DataSummonCard System.Collections.Generic.IEnumerator<BlackDeck.Config.DataSummonCard>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetCards>d__14(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<DataSummonCard> System.Collections.Generic.IEnumerable<BlackDeck.Config.DataSummonCard>.GetEnumerator() { }

		[DebuggerHidden]
		private override DataSummonCard System.Collections.Generic.IEnumerator<BlackDeck.Config.DataSummonCard>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetGuaranteedSummonRarity>d__13 : IEnumerable<SummonRarityType>, IEnumerable, IEnumerator<SummonRarityType>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private SummonRarityType <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		[Nullable(0)]
		private string summonType; //Field offset: 0x20
		[Nullable(0)]
		public string <>3__summonType; //Field offset: 0x28

		private override SummonRarityType System.Collections.Generic.IEnumerator<BlackDeck.ConfigEnums.SummonRarityType>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetGuaranteedSummonRarity>d__13(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<SummonRarityType> System.Collections.Generic.IEnumerable<BlackDeck.ConfigEnums.SummonRarityType>.GetEnumerator() { }

		[DebuggerHidden]
		private override SummonRarityType System.Collections.Generic.IEnumerator<BlackDeck.ConfigEnums.SummonRarityType>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Header("Data")]
	[Header("Summon config")]
	[SerializeField]
	protected List<DataSummonPanelConfig> summonPanelConfigs; //Field offset: 0x18
	[Header("Panels")]
	[SerializeField]
	protected List<DataSummonPanels> summoningPanels; //Field offset: 0x20
	[Header("Events")]
	[SerializeField]
	private List<DataSummonEvent> summonEvents; //Field offset: 0x28
	private bool _is3DChip; //Field offset: 0x30
	private bool _canPurchaseChipsViaGems; //Field offset: 0x31

	public IReadOnlyList<IDataSummonEvent> SummonEvents
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataSummonPanelConfig> SummonPanelConfigs
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataSummonPanel> SummonPanels
	{
		 get { } //Length: 8
	}

	public SummonConfig() { }

	public IReadOnlyList<IDataSummonEvent> get_SummonEvents() { }

	public override IReadOnlyList<IDataSummonPanelConfig> get_SummonPanelConfigs() { }

	public override IReadOnlyList<IDataSummonPanel> get_SummonPanels() { }

	[IteratorStateMachine(typeof(<GetCards>d__14))]
	private IEnumerable<DataSummonCard> GetCards(IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards) { }

	[IteratorStateMachine(typeof(<GetGuaranteedSummonRarity>d__13))]
	public override IEnumerable<SummonRarityType> GetGuaranteedSummonRarity(string summonType) { }

	public override IDataSummonEvent GetSummonEvent(string id) { }

	public override void InitSummonPanelConfigs(IDataSummonPanel summonPanel, IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards) { }

	public override void UpdateConfig(bool strict) { }

}

