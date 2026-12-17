namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigLiveOpsSummon : BaseConfig, IConfigLiveOpsSummon, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		[NullableContext(0)]
		internal bool <HasCard>b__0(IDataSummonItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public IModuleConfigCards configCards; //Field offset: 0x10
		[Nullable(0)]
		public Func<String, CardConfig> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass36_0() { }

		[NullableContext(0)]
		internal CardConfig <GetCards>b__0(string x) { }

	}

	[CompilerGenerated]
	private sealed class <GetCards>d__36 : IEnumerable<DataSummonCard>, IEnumerable, IEnumerator<DataSummonCard>, IEnumerator, IDisposable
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
		private <>c__DisplayClass36_0 <>8__1; //Field offset: 0x48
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
		public <GetCards>d__36(int <>1__state) { }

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

	[SerializeField]
	private string spacialTileBackground; //Field offset: 0x18
	[SerializeField]
	private string spacialIcon; //Field offset: 0x20
	[SerializeField]
	private string spacialBackground; //Field offset: 0x28
	[SerializeField]
	protected ResourceType summonResource; //Field offset: 0x30
	[SerializeField]
	protected string featuredSoftCurrency; //Field offset: 0x38
	[SerializeField]
	private int featuredCurrencyPrice; //Field offset: 0x40
	[SerializeField]
	private string featuredCurrencyCategory; //Field offset: 0x48
	[SerializeField]
	private string goPlaces; //Field offset: 0x50
	[SerializeField]
	private string chip3DName; //Field offset: 0x58
	[SerializeField]
	protected DataSummonPanelConfig summonPanelsConfig; //Field offset: 0x60
	[SerializeField]
	protected DataSummonPanels summonPanels; //Field offset: 0x68
	private ObscuredInt _obscuredFeaturedCurrencyPrice; //Field offset: 0x70

	public override string Chip3DName
	{
		 get { } //Length: 8
	}

	public override string FeaturedCurrencyCategory
	{
		 get { } //Length: 8
	}

	public override int FeaturedCurrencyPrice
	{
		 get { } //Length: 48
	}

	public override string FeaturedSoftCurrency
	{
		 get { } //Length: 8
	}

	public override string GoPlaces
	{
		 get { } //Length: 8
	}

	public override string SpacialBackground
	{
		 get { } //Length: 8
	}

	public override string SpacialIcon
	{
		 get { } //Length: 8
	}

	public override string SpacialTileBackground
	{
		 get { } //Length: 8
	}

	public override IDataSummonPanelConfig SummonPanelConfig
	{
		 get { } //Length: 8
	}

	public override ResourceType SummonResource
	{
		 get { } //Length: 8
	}

	public ConfigLiveOpsSummon() { }

	public override string get_Chip3DName() { }

	public override string get_FeaturedCurrencyCategory() { }

	public override int get_FeaturedCurrencyPrice() { }

	public override string get_FeaturedSoftCurrency() { }

	public override string get_GoPlaces() { }

	public override string get_SpacialBackground() { }

	public override string get_SpacialIcon() { }

	public override string get_SpacialTileBackground() { }

	public override IDataSummonPanelConfig get_SummonPanelConfig() { }

	public override ResourceType get_SummonResource() { }

	[IteratorStateMachine(typeof(<GetCards>d__36))]
	private IEnumerable<DataSummonCard> GetCards(IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards) { }

	public override IDataSummonPanel GetSummonPanel(IModuleConfigCards configCards) { }

	public override bool HasCard(string cardId) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

