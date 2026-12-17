namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardConverter : BaseFeatureCardUpgrade, IFeatureCardConverter, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigConverterItem, Boolean> <>9__15_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigConverterItem, Int32> <>9__15_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigConverterItem, Boolean> <>9__16_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetFoodConverterAlert>b__15_0(IConfigConverterItem i) { }

		[NullableContext(0)]
		internal int <GetFoodConverterAlert>b__15_1(IConfigConverterItem i) { }

		[NullableContext(0)]
		internal bool <GetFoodConverterItems>b__16_0(IConfigConverterItem i) { }

	}

	[CompilerGenerated]
	private struct <Convert>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<ICardBase> sacrifices; //Field offset: 0x18
		[Nullable(0)]
		public FeatureCardConverter <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CardConverterRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<IDataEventCardConvert> OnCardConvert; //Field offset: 0x20
	private DataFeatureCardConverter _dataFeatureCardConverter; //Field offset: 0x28

	public override event Action<IDataEventCardConvert> OnCardConvert
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public FeatureCardConverter() { }

	[CompilerGenerated]
	public override void add_OnCardConvert(Action<IDataEventCardConvert> value) { }

	public override bool CheckConvertPrice(IReadOnlyList<ICardBase> sacrificeCards) { }

	[AsyncStateMachine(typeof(<Convert>d__14))]
	public override UniTask Convert(IReadOnlyList<ICardBase> sacrifices) { }

	public override List<ICardBase> GetAllSacrificeCards() { }

	public override int GetConvertAmount(IReadOnlyList<ICardBase> sacrificeCards) { }

	public override int GetConvertAmount(ICardBase card) { }

	public override IExpCard GetConverterResourceCard(int amount) { }

	public override ResourceType GetConverterResourceType() { }

	public override int GetConvertPrice(IReadOnlyList<ICardBase> sacrificeCards) { }

	public override int GetFoodConverterAlert() { }

	public override IReadOnlyList<IConfigConverterItem> GetFoodConverterItems() { }

	private void InvokeOnCardConvert(IEventBase eventBase) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnCardConvert(Action<IDataEventCardConvert> value) { }

}

