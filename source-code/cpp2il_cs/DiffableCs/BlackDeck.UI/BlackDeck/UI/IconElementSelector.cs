namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class IconElementSelector : BaseElement
{
	[CompilerGenerated]
	private struct <SetupAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public IconElementSelector <>4__this; //Field offset: 0x20
		public int page; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private HorizontalScrollSnap scrollSnap; //Field offset: 0x30
	[SerializeField]
	private SwapStateButton prevButton; //Field offset: 0x38
	[SerializeField]
	private SwapStateButton nextButton; //Field offset: 0x40
	private readonly List<IconElement> _elementIcons; //Field offset: 0x48
	public Action OnNumberChanged; //Field offset: 0x50

	public int CurrentNumber
	{
		 get { } //Length: 32
	}

	public IconElementSelector() { }

	public int get_CurrentNumber() { }

	public void OnNextTap() { }

	public void OnPrevTap() { }

	public void OnScrollChanged() { }

	public virtual void ResetElement() { }

	public void Setup(bool isBack, int icon) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__9))]
	private UniTask SetupAsync(int page, CancellationToken token) { }

}

