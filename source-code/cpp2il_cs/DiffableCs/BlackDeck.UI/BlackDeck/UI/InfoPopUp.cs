namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class InfoPopUp : BaseWindow, ISubWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <SetupCoroutine>d__28 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public InfoPopUp <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public <SetupCoroutine>d__28(int <>1__state) { }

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
	internal sealed class TimeSpanMessage : MulticastDelegate
	{

		public TimeSpanMessage(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override TimeSpan EndInvoke(IAsyncResult result) { }

		public override TimeSpan Invoke() { }

	}

	private const float Padding = 28; //Field offset: 0x0
	private TimeSpanMessage _timeSpanMessage; //Field offset: 0x118
	[Header("Unique")]
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x120
	[SerializeField]
	[Space]
	private ContentSizeFitter infoSizeFitter; //Field offset: 0x128
	[SerializeField]
	[Space]
	protected TextMeshProUGUI labelText; //Field offset: 0x130
	[SerializeField]
	protected TextMeshProUGUI infoText; //Field offset: 0x138
	[SerializeField]
	[Space]
	private GameObject backgroundObject; //Field offset: 0x140
	[SerializeField]
	private GameObject goButton; //Field offset: 0x148
	[SerializeField]
	[Space]
	private GameObject timerContainer; //Field offset: 0x150
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x158
	private IFeatureRank _featureRank; //Field offset: 0x160
	private bool _isSaveRect; //Field offset: 0x168
	private RectTransform _saveRect; //Field offset: 0x170
	private Vector2 _savePosition; //Field offset: 0x178
	protected string Label; //Field offset: 0x180
	protected string Info; //Field offset: 0x188
	private string _add; //Field offset: 0x190
	private TimeSpan _time; //Field offset: 0x198
	private string _button; //Field offset: 0x1A0
	private readonly Vector3[] _fourCornersArray; //Field offset: 0x1A8
	private bool _isGoButtonNotNull; //Field offset: 0x1B0
	private bool _isInfoTextNotNull; //Field offset: 0x1B1

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public InfoPopUp() { }

	private void ApplyPosition() { }

	public virtual WindowType get_WindowType() { }

	protected override List<GameObject> GetTapGameObjects() { }

	private void OnApplicationPause(bool pause) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void OnPressButton() { }

	protected virtual void ResetWindow() { }

	private void SetInfoText(string infoString) { }

	public void SetPosition(RectTransform rect) { }

	public void SetPosition(Vector2 position) { }

	public void SetText(string label, string info) { }

	public void SetText(string label, string info, string add, TimeSpanMessage timeSpanMessage) { }

	public void SetTimer(string label, TimeSpan timeSpan) { }

	public override void SetTimer(string label, string info, string icon, Color timerColor, TimeSpanMessage timeSpanMessage) { }

	[IteratorStateMachine(typeof(<SetupCoroutine>d__28))]
	private IEnumerator SetupCoroutine() { }

	private void Update() { }

	private void UpdateSize() { }

}

