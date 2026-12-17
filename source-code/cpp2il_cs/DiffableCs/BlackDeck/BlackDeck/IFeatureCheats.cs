namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCheats : IFeature
{

	public string EnemyGuildId
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int GuildShard
	{
		 get { } //Length: 0
	}

	public bool IsClickObjectEnable
	{
		 get { } //Length: 0
	}

	public bool IsCopyDeckButtonsActive
	{
		 get { } //Length: 0
	}

	public bool IsTestNotification
	{
		 get { } //Length: 0
	}

	public bool IsUseFuseWithoutCards
	{
		 get { } //Length: 0
	}

	public string NakamaScheme
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string NakamaServerAddress
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string NakamaServerKey
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int NakamaServerPort
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public NetworkMode NetworkMode
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool OverrideNakamaSettings
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool OverrideNetworkMode
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public List<String> SelectedCards
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string SelectedGod
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool ShowPowersInfoDebug
	{
		 get { } //Length: 0
	}

	public string WarId
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void AddOffers(List<String> ids) { }

	public void AddResource(ResourceType resourceType, int resourceCount) { }

	public IDataModelArenaPlayer ChangeArenaPlayerCardsDefend(IDataModelArenaPlayer dataPlayer, IReadOnlyList<IDeckCard> cards) { }

	public string get_EnemyGuildId() { }

	public int get_GuildShard() { }

	public bool get_IsClickObjectEnable() { }

	public bool get_IsCopyDeckButtonsActive() { }

	public bool get_IsTestNotification() { }

	public bool get_IsUseFuseWithoutCards() { }

	public string get_NakamaScheme() { }

	public string get_NakamaServerAddress() { }

	public string get_NakamaServerKey() { }

	public int get_NakamaServerPort() { }

	public NetworkMode get_NetworkMode() { }

	public bool get_OverrideNakamaSettings() { }

	public bool get_OverrideNetworkMode() { }

	public List<String> get_SelectedCards() { }

	public string get_SelectedGod() { }

	public bool get_ShowPowersInfoDebug() { }

	public string get_WarId() { }

	public IArenaPlayerCheatConverter GetArenaPlayerCheatConverter() { }

	public void set_EnemyGuildId(string value) { }

	public void set_NakamaScheme(string value) { }

	public void set_NakamaServerAddress(string value) { }

	public void set_NakamaServerKey(string value) { }

	public void set_NakamaServerPort(int value) { }

	public void set_NetworkMode(NetworkMode value) { }

	public void set_OverrideNakamaSettings(bool value) { }

	public void set_OverrideNetworkMode(bool value) { }

	public void set_SelectedCards(List<String> value) { }

	public void set_SelectedGod(string value) { }

	public void set_WarId(string value) { }

	public void SetCups(int cups) { }

	public void SetRank(int rank) { }

	public void ShowDebugPanel() { }

	public void SkipTutorial() { }

	public void x5() { }

}

