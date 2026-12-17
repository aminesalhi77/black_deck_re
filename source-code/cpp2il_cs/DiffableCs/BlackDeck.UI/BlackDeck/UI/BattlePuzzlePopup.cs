namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattlePuzzlePopup : BaseWindow
{
	[CompilerGenerated]
	private struct <CompletePuzzleHandlerAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool isVictory; //Field offset: 0x18
		[Nullable(0)]
		public BattlePuzzlePopup <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestCompleteBattlePuzzle> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string DISABLE_BUTTON_FORMAT = "<size=70><sprite name=Lock></size> <sprite name=Star> {0}/{1}"; //Field offset: 0x0
	[SerializeField]
	private LootPanel _lootPanel; //Field offset: 0x118
	[SerializeField]
	[Space]
	private DefaultButton _enablePlayButton; //Field offset: 0x120
	[SerializeField]
	private TextMeshProUGUI _enableButtonText; //Field offset: 0x128
	[SerializeField]
	[Space]
	private GameObject _disableButton; //Field offset: 0x130
	[SerializeField]
	private TextMeshProUGUI _disableButtonText; //Field offset: 0x138
	private IFeatureMiniGames _featureMiniGames; //Field offset: 0x140
	private IFeatureCampaign _featureCampaign; //Field offset: 0x148
	[CompilerGenerated]
	private Action OnStateChanged; //Field offset: 0x150

	public event Action OnStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public BattlePuzzlePopup() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private IBaseWindow <PlayClickHandler>b__18_0() { }

	[CompilerGenerated]
	public void add_OnStateChanged(Action value) { }

	private void CompletePuzzleHandler(bool isVictory) { }

	[AsyncStateMachine(typeof(<CompletePuzzleHandlerAsync>d__20))]
	private UniTask CompletePuzzleHandlerAsync(bool isVictory, CancellationToken token) { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void PlayClickHandler() { }

	[CompilerGenerated]
	public void remove_OnStateChanged(Action value) { }

	public virtual void ResetElement() { }

	private void UpdateState() { }

}

