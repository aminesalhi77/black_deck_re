namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TransitionConverterTooltipItem : PoolElement
{
	[CompilerGenerated]
	private struct <SendRequest>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ResourceConverterRequest request; //Field offset: 0x18
		[Nullable(0)]
		public IConfigConverterItem converterItem; //Field offset: 0x20
		[Nullable(0)]
		public TransitionConverterTooltipItem <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<ResourceConverterRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x50
	[SerializeField]
	private DownloadImage resourceIamge; //Field offset: 0x58
	[SerializeField]
	private TMP_Text amountText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x68
	[SerializeField]
	private RectTransform buttonRect; //Field offset: 0x70
	private IConfigConverterItem _converterItem; //Field offset: 0x78
	private UniTask _convertTask; //Field offset: 0x80

	public TransitionConverterTooltipItem() { }

	public void OnButtonClick() { }

	public virtual void ResetElement() { }

	[AsyncStateMachine(typeof(<SendRequest>d__10))]
	private UniTask SendRequest(ResourceConverterRequest request, IConfigConverterItem converterItem) { }

	public void Setup(IConfigConverterItem converterItem) { }

}

