//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SeasonSmallPromoCardItem : MonoBehaviour
{
	[SerializeField]
	private CardFakeUI cardFakeUI; //Field offset: 0x20
	[Nullable(2)]
	private IConfigCard _configCard; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<IConfigCard> _onClick; //Field offset: 0x30

	public SeasonSmallPromoCardItem() { }

	public void OnInfoButtonClick() { }

	public void Setup(IConfigCard cardConfig, Action<IConfigCard> onClick) { }

}

