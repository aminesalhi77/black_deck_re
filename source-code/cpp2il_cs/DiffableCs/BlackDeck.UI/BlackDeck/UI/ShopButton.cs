namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShopButton : BaseElement
{
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x30
	[SerializeField]
	private AlertPanel alertPanel; //Field offset: 0x38

	public ShopButton() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigShop configShop) { }

}

