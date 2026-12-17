namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SetTitle : PoolElement
{
	[CompilerGenerated]
	private static Action<SetTitle> OnOpenChanged; //Field offset: 0x0
	[SerializeField]
	private SetPanel setPanel; //Field offset: 0x50
	[SerializeField]
	private GameObject badState; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup topArrowState; //Field offset: 0x60
	[SerializeField]
	private CanvasGroup bottomArrowState; //Field offset: 0x68
	private IConfigSetEquipment _configSetEquipment; //Field offset: 0x70
	private SetContent _setContent; //Field offset: 0x78
	private bool _isOpenInit; //Field offset: 0x80
	private bool _isOpen; //Field offset: 0x81

	public static event Action<SetTitle> OnOpenChanged
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public IConfigSetEquipment ConfigSetEquipment
	{
		 get { } //Length: 8
	}

	public bool IsOpen
	{
		 get { } //Length: 8
	}

	public string SetId
	{
		 get { } //Length: 160
	}

	public SetTitle() { }

	[CompilerGenerated]
	public static void add_OnOpenChanged(Action<SetTitle> value) { }

	public IConfigSetEquipment get_ConfigSetEquipment() { }

	public bool get_IsOpen() { }

	public string get_SetId() { }

	public void OnSetIsOpen(bool isOpen) { }

	[CompilerGenerated]
	public static void remove_OnOpenChanged(Action<SetTitle> value) { }

	public virtual void ResetElement() { }

	public void SetBadState(bool isBadState) { }

	public void Setup(IConfigSetEquipment configSetEquipment, SetContent setContent) { }

}

