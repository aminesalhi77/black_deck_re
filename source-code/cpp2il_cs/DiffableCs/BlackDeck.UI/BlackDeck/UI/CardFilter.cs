namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public struct CardFilter
{
	[CompilerGenerated]
	private sealed class <Apply>d__9 : IEnumerable<IDeckCard>, IEnumerable, IEnumerator<IDeckCard>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IDeckCard <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<IDeckCard> cards; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDeckCard> <>3__cards; //Field offset: 0x30
		public CardFilter <>4__this; //Field offset: 0x38
		public CardFilter <>3__<>4__this; //Field offset: 0x4C
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDeckCard> <>7__wrap1; //Field offset: 0x60

		private override IDeckCard System.Collections.Generic.IEnumerator<BlackDeck.IDeckCard>.Current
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
		public <Apply>d__9(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IDeckCard> System.Collections.Generic.IEnumerable<BlackDeck.IDeckCard>.GetEnumerator() { }

		[DebuggerHidden]
		private override IDeckCard System.Collections.Generic.IEnumerator<BlackDeck.IDeckCard>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public static CardFilter Empty; //Field offset: 0x0
	public CardTypes CardType; //Field offset: 0x0
	public FilterAttackType AttackType; //Field offset: 0x4
	public FractionType Fraction; //Field offset: 0x8
	public int Rank; //Field offset: 0xC
	public int TribeId; //Field offset: 0x10

	private static CardFilter() { }

	public CardFilter(FilterAttackType attackType, FractionType fraction, int rank, int tribeId) { }

	[IteratorStateMachine(typeof(<Apply>d__9))]
	public IEnumerable<IDeckCard> Apply(IEnumerable<IDeckCard> cards) { }

	public bool IsMatch(IDeckCard deckCard) { }

	public bool IsMatch(IConfigCard configCard) { }

	public static bool op_Equality(CardFilter left, CardFilter right) { }

	public static bool op_Inequality(CardFilter left, CardFilter right) { }

}

