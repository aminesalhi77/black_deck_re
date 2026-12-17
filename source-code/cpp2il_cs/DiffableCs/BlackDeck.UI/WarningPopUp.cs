//Type is in global namespace

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WarningPopUp : BaseWindowWithData<WarningPopUpControllerWindowData>, ISubWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass66_0
	{
		[Nullable(0)]
		public WarningPopUp <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public DefaultButton btn; //Field offset: 0x18

		public <>c__DisplayClass66_0() { }

		internal void <SetButtonColor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <SetupCoroutine>d__61 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public WarningPopUp <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <SetupCoroutine>d__61(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	internal enum ButtonColor
	{
		Red = 0,
		Blue = 2,
		Green = 4,
		Violet = 6,
	}

	[NullableContext(0)]
	internal sealed class Message : MulticastDelegate
	{

		public Message(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	[NullableContext(0)]
	internal enum PopUpType
	{
		None = 0,
		AlreadyInGuild = 1,
	}

	[NullableContext(0)]
	internal enum WarningSprite
	{
		Default = 0,
		FLashOffer = 1,
		Update = 2,
		Wait = 3,
	}

	public static WarningPopUp instance; //Field offset: 0x0
	[Header("Unique")]
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x120
	[SerializeField]
	[Space]
	private Sprite[] buttonSprites; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TMP_Text labelText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x138
	[SerializeField]
	[Space]
	private RectTransform infoRect; //Field offset: 0x140
	[SerializeField]
	[Space]
	private ContentSizeFitter infoSizeFitter; //Field offset: 0x148
	[SerializeField]
	[Space]
	private Transform buttons; //Field offset: 0x150
	[SerializeField]
	[Space]
	private Transform space; //Field offset: 0x158
	[SerializeField]
	[Space]
	private Transform line; //Field offset: 0x160
	[SerializeField]
	private DefaultButton button; //Field offset: 0x168
	[SerializeField]
	private GameObject closeState; //Field offset: 0x170
	[SerializeField]
	private GameObject dontShowState; //Field offset: 0x178
	[SerializeField]
	private GameObject dontShowCheckState; //Field offset: 0x180
	[SerializeField]
	[Space]
	private GameObject itemsState; //Field offset: 0x188
	[SerializeField]
	private EffectScroll itemsScroll; //Field offset: 0x190
	[SerializeField]
	private Transform itemsRoot; //Field offset: 0x198
	[Header("Warning Icon Panel")]
	[SerializeField]
	private Sprite[] warningSprites; //Field offset: 0x1A0
	[SerializeField]
	private Image warningImage; //Field offset: 0x1A8
	[SerializeField]
	private GameObject warningIconPanelState; //Field offset: 0x1B0
	[Header("Resource Panel")]
	[SerializeField]
	private GameObject resourcePanel; //Field offset: 0x1B8
	[SerializeField]
	private DownloadImage resourceImage; //Field offset: 0x1C0
	[SerializeField]
	private TMP_Text resourceText; //Field offset: 0x1C8
	private readonly List<LootItem> _items; //Field offset: 0x1D0
	private float saveInfoSize; //Field offset: 0x1D8
	private PopUpType popUpType; //Field offset: 0x1DC
	private bool closeEverywhere; //Field offset: 0x1E0
	private bool _isNeedHide; //Field offset: 0x1E1
	private int _offset; //Field offset: 0x1E4
	private Func<Boolean> _dontShowGetValue; //Field offset: 0x1E8
	private Action<Boolean> _dontShowSetValue; //Field offset: 0x1F0
	public List<Message> messages; //Field offset: 0x1F8
	public Action OnClosed; //Field offset: 0x200
	[CompilerGenerated]
	private string <IdentityTag>k__BackingField; //Field offset: 0x208

	public bool CloseEverywhere
	{
		 set { } //Length: 40
	}

	public string IdentityTag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public virtual bool IsDataCanBeNull
	{
		 get { } //Length: 8
	}

	public static bool IsShowWarningIcon
	{
		 set { } //Length: 100
	}

	public bool IsWarningIcon
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	public PopUpType WarningPopUpType
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public WarningPopUp() { }

	protected virtual void AfterClose() { }

	public void CloseButtonOnClick() { }

	[CompilerGenerated]
	public string get_IdentityTag() { }

	public virtual bool get_IsDataCanBeNull() { }

	public bool get_IsWarningIcon() { }

	public PopUpType get_WarningPopUpType() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	private void OnButtonClick(GameObject btn) { }

	protected virtual void OnClose() { }

	public void OnCloseButtonClick() { }

	public void OnDontShowTap() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	public void set_CloseEverywhere(bool value) { }

	[CompilerGenerated]
	public void set_IdentityTag(string value) { }

	public static void set_IsShowWarningIcon(bool value) { }

	public void set_IsWarningIcon(bool value) { }

	public static void SetButton(ButtonColor buttonColor, string text, bool localize, Message message = null) { }

	public DefaultButton SetButtonColor(ButtonColor buttonColor, string text, bool localize, Message message = null) { }

	public static void SetCloseAction(Action onClose) { }

	public static void SetCloseEverywhere(bool close = true) { }

	public void SetDontShowState(bool isDontState, Func<Boolean> getValue = null, Action<Boolean> setValue = null) { }

	public static void SetItems(IReadOnlyList<IDataModelItem> items) { }

	public virtual void SetOrderCanvases(int order) { }

	public static void SetPopUpType(PopUpType popUpType) { }

	private void SetSize() { }

	public static void SetText(string label, string info, bool localize) { }

	public void SetTextMessage(string label, string info, bool localize) { }

	[IteratorStateMachine(typeof(<SetupCoroutine>d__61))]
	private IEnumerator SetupCoroutine() { }

	private void SetupItems(IReadOnlyList<IDataModelItem> items) { }

	public static void SetupResourcePanel(int resourceAmount, string resourceImg) { }

	public void SetWarningImageSprite(WarningSprite warningSprite) { }

	public void SetWarningPopUpType(PopUpType popUpType) { }

	public static void SetWarningSprite(WarningSprite warningSprite) { }

	private void UpdateDontShowValue() { }

}

