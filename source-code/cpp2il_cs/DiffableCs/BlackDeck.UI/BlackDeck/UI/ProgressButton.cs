namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ProgressButton : PoolElement
{
	[CompilerGenerated]
	private static Action<ProgressButton> OnTapEvent; //Field offset: 0x0
	[SerializeField]
	private TMP_Text numberText; //Field offset: 0x50
	[SerializeField]
	private GameObject disableState; //Field offset: 0x58
	[SerializeField]
	private GameObject normalState; //Field offset: 0x60
	[SerializeField]
	private GameObject activeState; //Field offset: 0x68
	[SerializeField]
	private DefaultButton button; //Field offset: 0x70
	private int _index; //Field offset: 0x78
	private bool _isDisable; //Field offset: 0x7C

	public static event Action<ProgressButton> OnTapEvent
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public int Index
	{
		 get { } //Length: 8
	}

	public ProgressButton() { }

	[CompilerGenerated]
	public static void add_OnTapEvent(Action<ProgressButton> value) { }

	public int get_Index() { }

	public void OnTap() { }

	[CompilerGenerated]
	public static void remove_OnTapEvent(Action<ProgressButton> value) { }

	public void SetActive(bool isActive) { }

	public void Setup(IDataOfferActive progress, int index) { }

}

