namespace BlackDeck.UI;

public class SubscribeDisableInfoPopUp : InfoPopUp
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <ShopButtonClick>b__4_0() { }

	}

	[Nullable(1)]
	[SerializeField]
	private TextMeshProUGUI subInfoText; //Field offset: 0x1B8

	public SubscribeDisableInfoPopUp() { }

	protected virtual void OnOpen() { }

	private void SetupDescription() { }

	private void SetupHeader() { }

	public void ShopButtonClick() { }

}

