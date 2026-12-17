using BlackDeck.UI;

namespace BlackDeck;

public class OfferPopUpWindowData : WindowData
{
	public IDataOfferActive Progress { get; }

	public DataTypes.SourceType Source { get; }

	public bool IsAutoOpen { get; }

	public bool IsCheat { get; }

	public OfferPopUpWindowData(IDataOfferActive progress, DataTypes.SourceType source, bool isAutoOpen, bool isCheat = false)
	{
	}
}
