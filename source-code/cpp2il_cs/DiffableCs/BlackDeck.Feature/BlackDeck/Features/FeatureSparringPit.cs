namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureSparringPit : FeatureBase, IFeatureSparringPit, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public int slotIndex; //Field offset: 0x10
		[Nullable(0)]
		public FeatureSparringPit <>4__this; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal void <UpgradeSlot>b__0(UpgradeSlotSparringPitRequest r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public Action callBack; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal void <EquipUnEquipCardInSlot>b__0(EquipUnEquipSlotSparringPitRequest _) { }

	}

	[CompilerGenerated]
	private struct <LevelUpCardInSlot>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureSparringPit <>4__this; //Field offset: 0x18
		public int slotIndex; //Field offset: 0x20
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<LevelUpCardInSparringPitRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpgradeSlot>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int slotIndex; //Field offset: 0x18
		[Nullable(0)]
		public FeatureSparringPit <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<UpgradeSlotSparringPitRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action OnUpgraded; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnCardsChanged; //Field offset: 0x18
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x20
	private IFeatureTimer _featureTimer; //Field offset: 0x28
	private DataFeatureSparringPit _dataFeatureSparringPit; //Field offset: 0x30

	public override event Action OnCardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public FeatureSparringPit() { }

	[CompilerGenerated]
	public override void add_OnCardsChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnUpgraded(Action value) { }

	public override bool CheckSlotUpgrade(int slotIndex) { }

	public override void EquipUnEquipCardInSlot(int slotIndex, IDeckCard card, Action callBack) { }

	public override int GetAlertCount() { }

	public override float GetCardProgress(IDeckCard card) { }

	public override IDataModelSparringPitSlot GetSlot(int slotIndex) { }

	public override IDeckCard GetSlotCard(int slotIndex) { }

	public override int GetSlotCount() { }

	private int GetSlotExp(int slotIndex, IDeckCard card) { }

	public override TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card) { }

	public override int GetSlotMaxLevel() { }

	public override float GetSlotProgress(int slotIndex, IDeckCard card, out bool isLevelUpState) { }

	public override int GetSlotSpeed(int slotIndex, IDeckCard card) { }

	public override int GetSlotSpeedAfterUpgrade(int slotIndex, IDeckCard card) { }

	public override int GetSlotUpgradePrice(int slotIndex) { }

	private void InvokeOnCardsChanged() { }

	private void InvokeOneUpgraded() { }

	public override bool IsEquipCardAnySlot(IDeckCard card) { }

	public override bool IsSlotUpgradeLocked(int slotIndex) { }

	[AsyncStateMachine(typeof(<LevelUpCardInSlot>d__27))]
	public override UniTask LevelUpCardInSlot(int slotIndex, IDeckCard card) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnCardsChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnUpgraded(Action value) { }

	public override void SendStartAnalytics() { }

	[AsyncStateMachine(typeof(<UpgradeSlot>d__26))]
	public override UniTask UpgradeSlot(int slotIndex) { }

}

