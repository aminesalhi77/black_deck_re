namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ConverterPanel : BaseElement
{
	[CompilerGenerated]
	private struct <AnimateTextTask>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ConverterPanel <>4__this; //Field offset: 0x18
		public int startValue; //Field offset: 0x20
		public int endValue; //Field offset: 0x24
		private float <elapsedTime>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x2C

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string formatSymbol = "{0}"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text resourceText; //Field offset: 0x30
	[SerializeField]
	private DownloadImage image; //Field offset: 0x38
	[SerializeField]
	private TMP_Text amountText; //Field offset: 0x40
	[SerializeField]
	private RectTransform rect; //Field offset: 0x48
	[SerializeField]
	private float animationDuration; //Field offset: 0x50
	private ResourceType _resourceType; //Field offset: 0x54
	private string _stringFormat; //Field offset: 0x58
	private int _amount; //Field offset: 0x60

	public int Amount
	{
		 get { } //Length: 8
	}

	public ConverterPanel() { }

	[AsyncStateMachine(typeof(<AnimateTextTask>d__15))]
	private UniTask AnimateTextTask(int startValue, int endValue) { }

	public int get_Amount() { }

	public void OnResourceClick() { }

	public void Reset() { }

	private void SetAmountText(int amount) { }

	public void Setup(ResourceType resourceType, int resourceAmount, string format = "{0}") { }

	public void UpdateAmount(int amount) { }

}

