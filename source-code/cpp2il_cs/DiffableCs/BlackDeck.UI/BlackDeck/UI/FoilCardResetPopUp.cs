namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class FoilCardResetPopUp : BaseWindowWithData<FoilWindowData>
{
	[CompilerGenerated]
	private struct <ResetFoilAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FoilCardResetPopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string FOIL_RESET_FORMAT = "{0} <sprite name=Arrow> 0"; //Field offset: 0x0
	private const string RETURN_AMOUNT_FORMAT = "+{0}"; //Field offset: 0x0
	private const string RESOURCE_TYPE_FORMAT = "Info.Inventory.Materials.{0}Label"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private TMP_Text foilResetText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text resourceTypeText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text returnAmountText; //Field offset: 0x138
	private IFeatureFoil _featureFoil; //Field offset: 0x140
	private UniTask _purchaseTask; //Field offset: 0x148

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public FoilCardResetPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void ResetCardFoilTap() { }

	[AsyncStateMachine(typeof(<ResetFoilAsync>d__16))]
	private UniTask ResetFoilAsync(CancellationToken token) { }

	protected virtual void ResetWindow() { }

}

