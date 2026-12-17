namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BaseSwitcherPopUp : BasePopUp
{
	[Nullable(0)]
	internal class TabButton
	{
		public T type; //Field offset: 0x0
		public SwapStateButton button; //Field offset: 0x0

		public TabButton() { }

	}

	[CompilerGenerated]
	private Action<Int32> OnSelectedEvent; //Field offset: 0x0
	[SerializeField]
	private GameObject disableFilterState; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0})]
	[SerializeField]
	[Space]
	protected TabButton<T>[] tabButtons; //Field offset: 0x0
	[CompilerGenerated]
	private int <EnumValue>k__BackingField; //Field offset: 0x0

	public event Action<Int32> OnSelectedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public private int EnumValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BaseSwitcherPopUp`1() { }

	[CompilerGenerated]
	public void add_OnSelectedEvent(Action<Int32> value) { }

	public virtual void Close() { }

	[CompilerGenerated]
	public int get_EnumValue() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	public void OnSelected(int enumValue) { }

	[CompilerGenerated]
	public void remove_OnSelectedEvent(Action<Int32> value) { }

	private void Select(T enumType, bool isSelect) { }

	[CompilerGenerated]
	private void set_EnumValue(int value) { }

	public void Show(T enumType, bool isSelect = true) { }

}

