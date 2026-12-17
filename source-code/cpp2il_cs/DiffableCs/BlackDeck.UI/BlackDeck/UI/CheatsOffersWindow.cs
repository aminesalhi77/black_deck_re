namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CheatsOffersWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IOfferConfig, String> <>9__7_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IOfferConfig, String> <>9__8_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <OnEndEdit>b__7_0(IOfferConfig o) { }

		[NullableContext(0)]
		internal string <SetupOffers>b__8_0(IOfferConfig x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string input; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <OnEndEdit>b__1(IOfferConfig o) { }

	}

	[SerializeField]
	private CheatAddOfferItemDynamicGrid grid; //Field offset: 0x118
	[SerializeField]
	private TMP_InputField inputField; //Field offset: 0x120
	[SerializeField]
	protected ScrollRect scroll; //Field offset: 0x128

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CheatsOffersWindow() { }

	private void ClearOffers() { }

	public void CloseButtonClick() { }

	public virtual WindowType get_WindowType() { }

	public void OnEndEdit(string value) { }

	public void OnRequest() { }

	private void Open() { }

	protected virtual void ResetWindow() { }

	public void SetupOffers() { }

}

