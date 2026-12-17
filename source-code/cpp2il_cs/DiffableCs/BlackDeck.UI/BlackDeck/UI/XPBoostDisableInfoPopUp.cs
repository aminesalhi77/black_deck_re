namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class XPBoostDisableInfoPopUp : InfoPopUp
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <ShopButtonClickHandler>b__5_0() { }

	}

	[SerializeField]
	private TextMeshProUGUI _descriptionText; //Field offset: 0x1B8
	[SerializeField]
	private DefaultButton _shopButton; //Field offset: 0x1C0

	public XPBoostDisableInfoPopUp() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void OnOpen() { }

	private void ShopButtonClickHandler() { }

}

