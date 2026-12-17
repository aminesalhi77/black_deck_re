using System.Collections.Generic;
using BlackDeck.Data;
using BlackDeck.Features;

namespace BlackDeck.Feature;

public class FeatureFastSacrifice : FeatureBase, IFeatureFastSacrifice, IFeature
{
	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardLevelUp _featureCardLevelUp;

	private IFeatureSparringPit _featureSparringPit;

	private IFeatureSettings _featureSettings;

	private DataFeatureCardCollection _dataFeatureCardCollection;

	private Dictionary<string, int> _fastSelectedDictionary;

	public IReadOnlyDictionary<string, int> FastSelectedDictionary => null;

	public void ResetFastSelect()
	{
	}

	public void RemoveSelected(string key)
	{
	}

	public override void OnInitialized()
	{
	}

	public IReadOnlyList<ICardBase> SelectCards(IDeckCard cardToUpgrade, IEnumerable<ICardBase> selected, IEnumerable<ICardBase> cards, IEnumerable<ICardBase> resources, bool isRealSelection = true)
	{
		return null;
	}

	private bool IsMaxLevel(IDeckCard cardToUpgrade, List<ICardBase> selectedCards)
	{
		return false;
	}

	private void RemoveExcess(IDeckCard cardToUpgrade, bool isRealSelection, List<ICardBase> selectedCards)
	{
	}

	private void AddCard(IDeckCard cardToUpgrade, IDeckCard deckCard, bool isRealSelection, ref List<ICardBase> sacrifice)
	{
	}

	private void AddCardToSacrifice(IDeckCard cardToUpgrade, IDeckCard deckCard, bool isRealSelection, ref List<ICardBase> sacrifice)
	{
	}

	private void RemoveCard(IDeckCard deckCard, bool isRealSelection, ref List<ICardBase> sacrifice)
	{
	}

	private void AddResource(IDeckCard cardToUpgrade, IExpCard resource, bool isRealSelection, ref List<ICardBase> sacrifice)
	{
	}

	private bool CanBeSacrificed(IDeckCard targetCard)
	{
		return false;
	}
}
