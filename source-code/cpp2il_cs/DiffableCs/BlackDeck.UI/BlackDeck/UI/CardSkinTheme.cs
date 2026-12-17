namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardSkinTheme : ImageOfferTheme
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public IDataModelItem firstReward; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <SetRewards>b__0(IDataModelItem r) { }

	}

	[SerializeField]
	private OfferCardSkinState cardSkinState; //Field offset: 0xC0
	[SerializeField]
	private ColorLineReward lineReward; //Field offset: 0xC8
	[SerializeField]
	private Image colorImage; //Field offset: 0xD0
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0xD8

	public CardSkinTheme() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public virtual void SetRewards(IReadOnlyList<IDataModelItem> rewards) { }

	protected virtual void SetupConfig() { }

}

