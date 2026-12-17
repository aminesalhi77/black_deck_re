namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class WelcomeOfferItem : BaseOfferPanel
{
	[CompilerGenerated]
	private static Action<WelcomeOfferItem> OnOfferClaim; //Field offset: 0x0
	[SerializeField]
	private OfferItem item; //Field offset: 0xB8
	[SerializeField]
	private GameObject titleNormalState; //Field offset: 0xC0
	[SerializeField]
	private GameObject titleSelectedState; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text titleNormalText; //Field offset: 0xD0
	[SerializeField]
	private TMP_Text titleSelectedText; //Field offset: 0xD8
	[SerializeField]
	private GameObject selectedState; //Field offset: 0xE0
	[SerializeField]
	private GameObject checkState; //Field offset: 0xE8
	[SerializeField]
	private GameObject activeFrameState; //Field offset: 0xF0
	[SerializeField]
	private GameObject disableState; //Field offset: 0xF8
	private bool _isSelectedState; //Field offset: 0x100

	public static event Action<WelcomeOfferItem> OnOfferClaim
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public bool IsClaim
	{
		 get { } //Length: 8
	}

	public WelcomeOfferItem() { }

	[CompilerGenerated]
	public static void add_OnOfferClaim(Action<WelcomeOfferItem> value) { }

	public bool get_IsClaim() { }

	public void OnClaimTap() { }

	[CompilerGenerated]
	public static void remove_OnOfferClaim(Action<WelcomeOfferItem> value) { }

	public virtual void ResetElement() { }

	public void SetActiveFrameState(bool isActiveFrameState) { }

	public void SetCheckState(bool isCheckState) { }

	public void SetDay(int day, bool isSelectedState, bool isCheckState, bool isActiveFrameState) { }

	public void SetSelectedState(bool isSelectedState) { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

}

