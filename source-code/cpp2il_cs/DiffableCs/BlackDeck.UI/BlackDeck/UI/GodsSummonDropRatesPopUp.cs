namespace BlackDeck.UI;

public class GodsSummonDropRatesPopUp : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IConfigGodsSummonDropType, Int32> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <OnOpen>b__3_0(IConfigGodsSummonDropType w) { }

	}

	[Nullable(1)]
	[SerializeField]
	private List<GodsSummonDropRateItem> dropRateItems; //Field offset: 0x118

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GodsSummonDropRatesPopUp() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

