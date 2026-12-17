namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureMoneyBox : FeatureBase, IFeatureMoneyBox, IFeature
{
	[CompilerGenerated]
	private struct <ShowIncrementMoneyBoxPopUp>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool isIncrease; //Field offset: 0x18
		[Nullable(0)]
		public FeatureMoneyBox <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IWidget widget; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeatureOffers _featureOffers; //Field offset: 0x10
	private int _increment; //Field offset: 0x18

	public override int Amount
	{
		 get { } //Length: 400
	}

	public FeatureMoneyBox() { }

	public override int get_Amount() { }

	public override IEventTime GetEventTimer() { }

	private ValueTuple<IOfferConfig, IDataOfferActive> GetMoneyBoxOfferData() { }

	public override MoneyBoxProgressData GetProgressData() { }

	private MoneyBoxProgressData GetProgressData(IOfferConfig offerConfig) { }

	public override bool IsActive() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnMoneyBoxChanged(IEventBase e) { }

	[AsyncStateMachine(typeof(<ShowIncrementMoneyBoxPopUp>d__8))]
	public override UniTask ShowIncrementMoneyBoxPopUp(bool isIncrease, IWidget widget) { }

	public override void ShowMoneyBoxOffer() { }

}

