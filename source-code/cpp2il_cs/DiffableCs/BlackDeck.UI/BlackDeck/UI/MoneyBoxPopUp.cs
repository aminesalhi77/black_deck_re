namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class MoneyBoxPopUp : AnimationBaseWindow<MoneyBoxPopUpData>
{
	[CompilerGenerated]
	private struct <WaitUntilClosed>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MoneyBoxPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private RectTransform moneyBoxTarget; //Field offset: 0x130
	[SerializeField]
	private RectTransform moneyBoxTransform; //Field offset: 0x138
	[SerializeField]
	private MoneyBoxProgressBar progressBar; //Field offset: 0x140
	[SerializeField]
	private CanvasGroup progressBarCanvasGroup; //Field offset: 0x148
	[SerializeField]
	private CanvasGroup moneyBoxCanvasGroup; //Field offset: 0x150
	private Tween _tween; //Field offset: 0x158
	private bool _isOpen; //Field offset: 0x160

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public MoneyBoxPopUp() { }

	[CompilerGenerated]
	private void <AnimationHide>b__17_0() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	protected virtual void AnimationHide(bool animated = true) { }

	private Tween CreateProgressTween(float duration) { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	protected virtual void PlayAnimation() { }

	public void Skip() { }

	private void StartHide() { }

	private void Wait() { }

	[AsyncStateMachine(typeof(<WaitUntilClosed>d__9))]
	public UniTask WaitUntilClosed() { }

}

