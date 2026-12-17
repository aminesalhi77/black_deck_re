//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SummonDropRateCardUI : CardFakeUI
{
	private IConfigCard _cardConfig; //Field offset: 0xB8
	private Action<IConfigCard> _onCardClicked; //Field offset: 0xC0

	public SummonDropRateCardUI() { }

	public void OnClick() { }

	protected virtual bool RarityFrameVisible() { }

	[NullableContext(2)]
	public void Setup(IConfigCard cardConfig, Action<IConfigCard> onCardClicked) { }

}

