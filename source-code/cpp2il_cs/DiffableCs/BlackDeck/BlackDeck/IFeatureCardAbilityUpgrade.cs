namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardAbilityUpgrade : IFeature
{

	public event Action<IDataEventCardAbilityUpgraded> OnCardAbilityUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardAbilityUpgraded(Action<IDataEventCardAbilityUpgraded> value) { }

	public UniTask CardAbilityUpgrade(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards) { }

	public bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount) { }

	public int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount) { }

	public List<ICardBase> GetAllSacrificeCards(IDeckCard card) { }

	public int GetCardAbilityUpgradeCountAvailable(IDeckCard card) { }

	public int GetCardAbilityUpgradeCountAvailableForSlot(AbilitySlot slot, IDeckCard card) { }

	public bool IsNotification(IDeckCard card) { }

	[CompilerGenerated]
	public void remove_OnCardAbilityUpgraded(Action<IDataEventCardAbilityUpgraded> value) { }

}

