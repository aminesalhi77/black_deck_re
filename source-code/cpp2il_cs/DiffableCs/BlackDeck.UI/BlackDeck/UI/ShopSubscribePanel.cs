namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShopSubscribePanel : MonoBehaviour
{
	[CompilerGenerated]
	private struct <SubscribeButtonClick>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ShopSubscribePanel <>4__this; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private List<GameObject> selectOneButton; //Field offset: 0x20
	[SerializeField]
	private List<GameObject> selectTwoButton; //Field offset: 0x28
	[SerializeField]
	private TMP_Text firstPriceButton; //Field offset: 0x30
	[SerializeField]
	private TMP_Text twoPriceButton; //Field offset: 0x38
	[SerializeField]
	private TMP_Text labelText; //Field offset: 0x40
	[SerializeField]
	[Space]
	private GameObject selector; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsOne>k__BackingField; //Field offset: 0x50
	private IConfigSubscription _configSubscription; //Field offset: 0x58
	private IFeatureIAP _featureIAP; //Field offset: 0x60
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x68
	[CompilerGenerated]
	private bool <IsAvailable>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x71

	public private bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private bool IsAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private bool IsOne
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public ShopSubscribePanel() { }

	[CompilerGenerated]
	private void <ButtonStateChanged>b__28_0(GameObject x) { }

	[CompilerGenerated]
	private void <ButtonStateChanged>b__28_1(GameObject x) { }

	private void ButtonStateChanged() { }

	public void FirstButtonClick() { }

	[CompilerGenerated]
	public bool get_IsActive() { }

	[CompilerGenerated]
	public bool get_IsAvailable() { }

	[CompilerGenerated]
	public bool get_IsOne() { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	[CompilerGenerated]
	private void set_IsAvailable(bool value) { }

	[CompilerGenerated]
	private void set_IsOne(bool value) { }

	public void SetActive(bool value) { }

	public void SetAvailable(bool value) { }

	public void SetSelectOption(int value) { }

	public void Setup(IConfigSubscription configSubscription) { }

	[AsyncStateMachine(typeof(<SubscribeButtonClick>d__27))]
	public void SubscribeButtonClick() { }

	public void TwoButtonClick() { }

}

