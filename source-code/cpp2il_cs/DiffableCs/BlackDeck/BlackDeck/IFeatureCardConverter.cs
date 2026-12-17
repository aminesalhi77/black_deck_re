namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardConverter : IFeature
{

	public event Action<IDataEventCardConvert> OnCardConvert
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardConvert(Action<IDataEventCardConvert> value) { }

	public bool CheckConvertPrice(IReadOnlyList<ICardBase> sacrificeCards) { }

	public UniTask Convert(IReadOnlyList<ICardBase> sacrifices) { }

	public List<ICardBase> GetAllSacrificeCards() { }

	public int GetConvertAmount(IReadOnlyList<ICardBase> sacrificeCards) { }

	public int GetConvertAmount(ICardBase card) { }

	public IExpCard GetConverterResourceCard(int amount) { }

	public ResourceType GetConverterResourceType() { }

	public int GetConvertPrice(IReadOnlyList<ICardBase> sacrificeCards) { }

	public int GetFoodConverterAlert() { }

	public IReadOnlyList<IConfigConverterItem> GetFoodConverterItems() { }

	[CompilerGenerated]
	public void remove_OnCardConvert(Action<IDataEventCardConvert> value) { }

}

