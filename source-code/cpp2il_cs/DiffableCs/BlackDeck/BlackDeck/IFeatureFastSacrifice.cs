namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureFastSacrifice : IFeature
{

	public IReadOnlyDictionary<String, Int32> FastSelectedDictionary
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> get_FastSelectedDictionary() { }

	public void RemoveSelected(string key) { }

	public void ResetFastSelect() { }

	public IReadOnlyList<ICardBase> SelectCards(IDeckCard cardToUpgrade, IEnumerable<ICardBase> selected, IEnumerable<ICardBase> cards, IEnumerable<ICardBase> resources, bool isRealSelection = true) { }

}

