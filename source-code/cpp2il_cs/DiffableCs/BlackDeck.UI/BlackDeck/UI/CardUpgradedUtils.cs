namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public static class CardUpgradedUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public KeyValuePair<CardPropertyType, List`1<IConfigAbilityBase>> dic; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <GetSkillUpdateData>b__0(IPropertyLocalizationKey x) { }

		[NullableContext(0)]
		internal bool <GetSkillUpdateData>b__1(IPropertyLocalizationKey x) { }

	}

	[CompilerGenerated]
	private sealed class <GetSkillUpdateData>d__1 : IEnumerable<SkillUpdateData>, IEnumerable, IEnumerator<SkillUpdateData>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private SkillUpdateData <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x40
		[Nullable(0)]
		private IDeckCard deckCard; //Field offset: 0x48
		[Nullable(0)]
		public IDeckCard <>3__deckCard; //Field offset: 0x50
		private AbilitySlot abilitySlot; //Field offset: 0x58
		public AbilitySlot <>3__abilitySlot; //Field offset: 0x5C
		private int oldLevel; //Field offset: 0x60
		public int <>3__oldLevel; //Field offset: 0x64
		private int level; //Field offset: 0x68
		public int <>3__level; //Field offset: 0x6C
		private bool <isOpenState>5__2; //Field offset: 0x70
		[Nullable(0)]
		private IConfigAbilityBase <firstAbility>5__3; //Field offset: 0x78
		[Nullable(0)]
		private IConfigAbilityBase <secondAbility>5__4; //Field offset: 0x80
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<CardPropertyType, List<IConfigAbilityBase>> <>7__wrap4; //Field offset: 0x88

		private override SkillUpdateData System.Collections.Generic.IEnumerator<BlackDeck.UI.CardUpgradedUtils.SkillUpdateData>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 24
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 104
		}

		[DebuggerHidden]
		public <GetSkillUpdateData>d__1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<SkillUpdateData> System.Collections.Generic.IEnumerable<BlackDeck.UI.CardUpgradedUtils.SkillUpdateData>.GetEnumerator() { }

		[DebuggerHidden]
		private override SkillUpdateData System.Collections.Generic.IEnumerator<BlackDeck.UI.CardUpgradedUtils.SkillUpdateData>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Nullable(0)]
	internal struct SkillUpdateData
	{
		public IConfigAbilityBase firstAbility; //Field offset: 0x0
		public IConfigAbilityBase abilityLocalization; //Field offset: 0x8
		public string title; //Field offset: 0x10
		public string left; //Field offset: 0x18
		public string right; //Field offset: 0x20

	}


	private static string GetAbilityValueLocalization(string value) { }

	[IteratorStateMachine(typeof(<GetSkillUpdateData>d__1))]
	public static IEnumerable<SkillUpdateData> GetSkillUpdateData(IDeckCard deckCard, AbilitySlot abilitySlot, int level, int oldLevel) { }

}

