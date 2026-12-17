//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayKitUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__23_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Boolean> <>9__33_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <ShowPopupOnMain>b__23_0() { }

		internal bool <WaitUntilDownloadVersionList>b__33_0() { }

	}

	[CompilerGenerated]
	private sealed class <ShowPopupOnMain>d__23 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18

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
		public <ShowPopupOnMain>d__23(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <WaitUntilDownloadVersionList>d__33 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18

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
		public <WaitUntilDownloadVersionList>d__33(int <>1__state) { }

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

	public static SayKitUI instance; //Field offset: 0x0
	private static Color colorAccepted; //Field offset: 0x8
	private static Color colorNotAccepted; //Field offset: 0x18
	private static string gdpr_popup_title; //Field offset: 0x28
	private static string gdpr_popup_text_top; //Field offset: 0x30
	private static string gdpr_popup_text_bottom; //Field offset: 0x38
	private static string gdpr_popup_button_accept; //Field offset: 0x40
	private static string gdpr_popup_button_ok; //Field offset: 0x48
	private static string gdpr_privacy_url; //Field offset: 0x50
	public bool IsPopupShowed; //Field offset: 0x20
	private bool _debugMenuShown; //Field offset: 0x21
	public Sprite checkedOn; //Field offset: 0x28
	public Sprite checkedOff; //Field offset: 0x30
	public Text textTitle; //Field offset: 0x38
	public Text textTop; //Field offset: 0x40
	public Text textBottom; //Field offset: 0x48
	public Button buttonAccept; //Field offset: 0x50
	public Button buttonOk; //Field offset: 0x58
	public GameObject gdprPanel; //Field offset: 0x60
	public GameObject debugMenuPanel; //Field offset: 0x68
	private bool wasAccepted; //Field offset: 0x70

	private static SayKitUI() { }

	public SayKitUI() { }

	public static void CallShowPopup() { }

	public void ClickAccept() { }

	public void ClickOk() { }

	public void ClickTerms() { }

	public static SayKitUI getInstance() { }

	public void HideDebugMenu() { }

	public void HideSayKitUI() { }

	private void Refresh() { }

	public void ShowDebugMenu() { }

	private static void ShowPopup() { }

	private void ShowPopupInternal() { }

	[IteratorStateMachine(typeof(<ShowPopupOnMain>d__23))]
	private static IEnumerator ShowPopupOnMain() { }

	public void ShowSayKitUI() { }

	[IteratorStateMachine(typeof(<WaitUntilDownloadVersionList>d__33))]
	private IEnumerator WaitUntilDownloadVersionList() { }

}

