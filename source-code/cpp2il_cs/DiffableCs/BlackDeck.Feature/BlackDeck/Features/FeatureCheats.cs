namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
[Obfuscation(Exclude = True, ApplyToMembers = True)]
[UsedImplicitly]
public sealed class FeatureCheats : FeatureBase, IFeatureCheats, IFeature, INotifyPropertyChanged
{
	[CompilerGenerated]
	private List<String> <SelectedCards>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <OverrideNetworkMode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <OverrideNakamaSettings>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private NetworkMode <NetworkMode>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private string <NakamaScheme>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <NakamaServerAddress>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <NakamaServerKey>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <NakamaServerPort>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <EnemyGuildId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <WarId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <IsCopyDeckButtonsActive>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x58

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override string EnemyGuildId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int GuildShard
	{
		 get { } //Length: 8
	}

	public override bool IsClickObjectEnable
	{
		 get { } //Length: 8
	}

	public override bool IsCopyDeckButtonsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsTestNotification
	{
		 get { } //Length: 8
	}

	public override bool IsUseFuseWithoutCards
	{
		 get { } //Length: 8
	}

	public override string NakamaScheme
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string NakamaServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string NakamaServerKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int NakamaServerPort
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override NetworkMode NetworkMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool OverrideNakamaSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override bool OverrideNetworkMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override List<String> SelectedCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string SelectedGod
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool ShowPower
	{
		 get { } //Length: 8
	}

	public override bool ShowPowersInfoDebug
	{
		 get { } //Length: 8
	}

	public override string WarId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public FeatureCheats() { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public override void AddOffers(List<String> ids) { }

	public override void AddResource(ResourceType resourceType, int resourceCount) { }

	public override IDataModelArenaPlayer ChangeArenaPlayerCardsDefend(IDataModelArenaPlayer dataPlayer, IReadOnlyList<IDeckCard> cards) { }

	[CompilerGenerated]
	public override string get_EnemyGuildId() { }

	public override int get_GuildShard() { }

	public override bool get_IsClickObjectEnable() { }

	[CompilerGenerated]
	public override bool get_IsCopyDeckButtonsActive() { }

	public override bool get_IsTestNotification() { }

	public override bool get_IsUseFuseWithoutCards() { }

	[CompilerGenerated]
	public override string get_NakamaScheme() { }

	[CompilerGenerated]
	public override string get_NakamaServerAddress() { }

	[CompilerGenerated]
	public override string get_NakamaServerKey() { }

	[CompilerGenerated]
	public override int get_NakamaServerPort() { }

	[CompilerGenerated]
	public override NetworkMode get_NetworkMode() { }

	[CompilerGenerated]
	public override bool get_OverrideNakamaSettings() { }

	[CompilerGenerated]
	public override bool get_OverrideNetworkMode() { }

	[CompilerGenerated]
	public override List<String> get_SelectedCards() { }

	public override string get_SelectedGod() { }

	public bool get_ShowPower() { }

	public override bool get_ShowPowersInfoDebug() { }

	[CompilerGenerated]
	public override string get_WarId() { }

	public override IArenaPlayerCheatConverter GetArenaPlayerCheatConverter() { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	[CompilerGenerated]
	public override void set_EnemyGuildId(string value) { }

	[CompilerGenerated]
	public override void set_NakamaScheme(string value) { }

	[CompilerGenerated]
	public override void set_NakamaServerAddress(string value) { }

	[CompilerGenerated]
	public override void set_NakamaServerKey(string value) { }

	[CompilerGenerated]
	public override void set_NakamaServerPort(int value) { }

	[CompilerGenerated]
	public override void set_NetworkMode(NetworkMode value) { }

	[CompilerGenerated]
	public override void set_OverrideNakamaSettings(bool value) { }

	[CompilerGenerated]
	public override void set_OverrideNetworkMode(bool value) { }

	[CompilerGenerated]
	public override void set_SelectedCards(List<String> value) { }

	public override void set_SelectedGod(string value) { }

	[CompilerGenerated]
	public override void set_WarId(string value) { }

	public override void SetCups(int cups) { }

	public override void SetRank(int rank) { }

	public override void ShowDebugPanel() { }

	public override void SkipTutorial() { }

	public override void x5() { }

}

