namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardLevelCap : IFeature
{

	public event Action OnCardLevelCapUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int AlertsCount
	{
		 get { } //Length: 0
	}

	public int CurrentMaxCardLevelCap
	{
		 get { } //Length: 0
	}

	public bool IsUnlock
	{
		 get { } //Length: 0
	}

	public IConfigTownHallCardLevelCap NextCardLevelCapConfig
	{
		 get { } //Length: 0
	}

	public int NextMaxCardLevelCap
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardLevelCapUpgraded(Action value) { }

	[NullableContext(0)]
	public ValueTuple<Boolean, Boolean> CanUpgradeLevelCap() { }

	public void FindLevelUpPoints() { }

	public int get_AlertsCount() { }

	public int get_CurrentMaxCardLevelCap() { }

	public bool get_IsUnlock() { }

	public IConfigTownHallCardLevelCap get_NextCardLevelCapConfig() { }

	public int get_NextMaxCardLevelCap() { }

	public int GetCurrentMaxCardLevel(IDeckCard deckCard) { }

	[CompilerGenerated]
	public void remove_OnCardLevelCapUpgraded(Action value) { }

	public UniTask UpgradeLevelCap(SourceData source, CancellationToken token) { }

}

