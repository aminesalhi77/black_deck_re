namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardFragmentItem : PoolElement
{
	[CompilerGenerated]
	private static Action<CardFragmentItem> SelectCardFragmentAction; //Field offset: 0x0
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x50
	[SerializeField]
	private Image borderImage; //Field offset: 0x58
	[SerializeField]
	private Image selectedImage; //Field offset: 0x60
	[SerializeField]
	private GameObject infoButton; //Field offset: 0x68
	[SerializeField]
	[Space]
	private TMP_Text countText; //Field offset: 0x70
	private IConfigCard _configCard; //Field offset: 0x78

	public static event Action<CardFragmentItem> SelectCardFragmentAction
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public IConfigCard ConfigCard
	{
		 get { } //Length: 8
	}

	public CardFragmentItem() { }

	[CompilerGenerated]
	public static void add_SelectCardFragmentAction(Action<CardFragmentItem> value) { }

	public void CardFragmentOnClick() { }

	public void EnableSelectedState(bool isEnable) { }

	public IConfigCard get_ConfigCard() { }

	public void OnInfoTap() { }

	[CompilerGenerated]
	public static void remove_SelectCardFragmentAction(Action<CardFragmentItem> value) { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard configCard, Color borderColor, string cardSpriteName, string countString) { }

}

