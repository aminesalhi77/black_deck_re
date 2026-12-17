//Type is in global namespace

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ConfirmPurchasePopUp : BaseWindowWithData<ConfirmPurchasePopUpData>
{
	[CompilerGenerated]
	private sealed class <SetupCoroutine>d__27 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ConfirmPurchasePopUp <>4__this; //Field offset: 0x20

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
		public <SetupCoroutine>d__27(int <>1__state) { }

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
		Green = 0,
		Blue = 2,
		Red = 4,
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
	internal enum Сurrency
	{
		Gem = 0,
		Coin = 2,
		None = 4,
	}

	private const string LockTextColor = "<color=#FF2A00>{0}</color>"; //Field offset: 0x0
	[Header("Unique")]
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x120
	[SerializeField]
	[Space]
	private Sprite[] buttonSprites; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TextMeshProUGUI labelText; //Field offset: 0x130
	[SerializeField]
	[Space]
	private RectTransform backgroundRect; //Field offset: 0x138
	[SerializeField]
	private RectTransform blockRect; //Field offset: 0x140
	[SerializeField]
	[Space]
	private GameObject rightBox; //Field offset: 0x148
	[SerializeField]
	[Space]
	private DownloadImage productImage; //Field offset: 0x150
	[SerializeField]
	private GameObject productTextData; //Field offset: 0x158
	[SerializeField]
	private TextMeshProUGUI productTextInfo; //Field offset: 0x160
	[SerializeField]
	[Space]
	private Transform buttons; //Field offset: 0x168
	[SerializeField]
	private GameObject button; //Field offset: 0x170
	private int buttonCount; //Field offset: 0x178
	private float saveInfoSize; //Field offset: 0x17C
	private int textCount; //Field offset: 0x180
	private bool closeEverywhere; //Field offset: 0x184
	private Action _closeCallback; //Field offset: 0x188
	public List<Message> messages; //Field offset: 0x190

	public virtual bool IsDataCanBeNull
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ConfirmPurchasePopUp() { }

	protected virtual void AfterClose() { }

	public virtual bool get_IsDataCanBeNull() { }

	public virtual WindowType get_WindowType() { }

	public void OnBackgroundClick() { }

	public void OnButtonClick(GameObject btn) { }

	public void OnCloseButtonClick() { }

	protected virtual void OnOpen() { }

	public void ResetField() { }

	public void SetAddText(string text) { }

	public void SetButton(ButtonColor buttonColor, Сurrency сurrency, string text, Message message = null, bool isLock = false) { }

	public void SetCloseEverywhere(bool close = false) { }

	public void SetImage(string spriteName, float size = 250) { }

	private void SetSize() { }

	public void SetText(string label, string info, bool localize) { }

	[IteratorStateMachine(typeof(<SetupCoroutine>d__27))]
	private IEnumerator SetupCoroutine() { }

}

