using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarBastionBaseCard : PoolElement
{
	[SerializeField]
	private DownloadImage cardImage;

	private IFeatureGods _featureGods;

	public override void OnCreate()
	{
	}

	public virtual void Setup(IDeckCard deckCard)
	{
	}

	public override void ResetElement()
	{
	}
}
