namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class FoilCardInfoPopUp : BaseWindowWithData<FoilWindowData>
{
	[CompilerGenerated]
	private struct <SetupAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public FoilCardInfoPopUp <>4__this; //Field offset: 0x20
		public int panelIndex; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private FoilCardInfoPopUpDynamicGrid foilCardInfoPopUpDynamicGrid; //Field offset: 0x120
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x128
	private readonly List<FoilCardInfoPopUpDynamicController> _controllers; //Field offset: 0x130
	private readonly int _extraGridVerticalPadding; //Field offset: 0x138

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public FoilCardInfoPopUp() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	private void PrepareDynamicControllers() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__9))]
	private UniTask SetupAsync(int panelIndex, CancellationToken token) { }

}

