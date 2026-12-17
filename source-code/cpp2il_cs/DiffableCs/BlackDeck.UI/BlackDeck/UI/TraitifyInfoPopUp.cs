namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TraitifyInfoPopUp : BaseWindowWithData<TraitifyInfoPopUpData>
{
	[CompilerGenerated]
	private struct <SetupAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public TraitifyInfoPopUp <>4__this; //Field offset: 0x20
		public int panelIndex; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int EXTRA_GRID_VERTICAL_PADDING = 25; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text labelText; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TraitifyInfoPopUpDynamicGrid traitifyInfoPopUpDynamicGrid; //Field offset: 0x128
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x130
	private readonly List<TraitifyInfoPopUpDynamicController> _controllers; //Field offset: 0x138

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TraitifyInfoPopUp() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__10))]
	private UniTask SetupAsync(int panelIndex, CancellationToken token) { }

	private void SetupDynamicControllers() { }

}

