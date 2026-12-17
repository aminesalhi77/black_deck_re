namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PricePanel : BaseElement
{
	[CompilerGenerated]
	private static Action<PricePanel> OnPlus; //Field offset: 0x0
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x38
	[SerializeField]
	private string countGoodString; //Field offset: 0x40
	[SerializeField]
	private string countBadString; //Field offset: 0x48
	private IResourcePrice _resourcePrice; //Field offset: 0x50

	public static event Action<PricePanel> OnPlus
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public IResourcePrice ResourcePrice
	{
		 get { } //Length: 8
	}

	public PricePanel() { }

	[CompilerGenerated]
	public static void add_OnPlus(Action<PricePanel> value) { }

	public IResourcePrice get_ResourcePrice() { }

	public void OnPlusTap() { }

	[CompilerGenerated]
	public static void remove_OnPlus(Action<PricePanel> value) { }

	public virtual void ResetElement() { }

	public void Setup(IResourcePrice resourcePrice) { }

}

