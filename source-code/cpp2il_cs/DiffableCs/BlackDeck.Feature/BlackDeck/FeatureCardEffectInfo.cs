namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardEffectInfo : FeatureBase, IFeatureCardEffectInfo, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBattleCardAbilityBase, Boolean> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetBattleCardEffects>b__7_0(IBattleCardAbilityBase ability) { }

	}

	[CompilerGenerated]
	private sealed class <GetAllBattleCardEffects>d__9 : IEnumerable<BattleCardEffectUIData>, IEnumerable, IEnumerator<BattleCardEffectUIData>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private BattleCardEffectUIData <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public FeatureCardEffectInfo <>4__this; //Field offset: 0x28
		[Nullable(0)]
		private IBattleCard battleCard; //Field offset: 0x30
		[Nullable(0)]
		public IBattleCard <>3__battleCard; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IConfigSetEquipment> <setEquipments>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IBattleCardEffect> <>7__wrap2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IConfigSetEquipment> <>7__wrap3; //Field offset: 0x50
		[Nullable(0)]
		private IConfigSetEquipment <setEquipment>5__5; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IConfigEquipmentEffect> <>7__wrap5; //Field offset: 0x60
		private Color <effectColor>5__7; //Field offset: 0x68
		[Nullable(0)]
		private Enumerator<CardPropertyType, Single> <>7__wrap7; //Field offset: 0x78

		private override BattleCardEffectUIData System.Collections.Generic.IEnumerator<BlackDeck.BattleCardEffectUIData>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetAllBattleCardEffects>d__9(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private void <>m__Finally5() { }

		private void <>m__Finally6() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<BattleCardEffectUIData> System.Collections.Generic.IEnumerable<BlackDeck.BattleCardEffectUIData>.GetEnumerator() { }

		[DebuggerHidden]
		private override BattleCardEffectUIData System.Collections.Generic.IEnumerator<BlackDeck.BattleCardEffectUIData>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private bool <IsCardEffectDebug>k__BackingField; //Field offset: 0x10
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x18
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0x20

	public override bool IsCardEffectDebug
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public FeatureCardEffectInfo() { }

	[CompilerGenerated]
	public override bool get_IsCardEffectDebug() { }

	[IteratorStateMachine(typeof(<GetAllBattleCardEffects>d__9))]
	private IEnumerable<BattleCardEffectUIData> GetAllBattleCardEffects(IBattleCard battleCard) { }

	public override IReadOnlyList<IBattleCardEffectUIData> GetBattleCardEffects(IBattleCard battleCard) { }

	private Color GetEffectColor(AbilityEffectQualityType abilityEffectQualityType) { }

	private IConfigSetEquipment GetSetEquipment(IReadOnlyList<IConfigSetEquipment> equipments, IConfigAbilityBase configAbilityBase) { }

	private bool IsShowEffect(IBattleCardEffect effect) { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public void set_IsCardEffectDebug(bool value) { }

	private bool TryCreateEffectUIData(IBattleCard battleCard, IBattleCardEffect effect, IReadOnlyList<IConfigSetEquipment> setEquipments, BattleCardEffectStatus effectStatus, out BattleCardEffectUIData effectUIData) { }

	private bool TryMerge(IEnumerable<BattleCardEffectUIData> existingEffects, BattleCardEffectUIData newEffect) { }

}

