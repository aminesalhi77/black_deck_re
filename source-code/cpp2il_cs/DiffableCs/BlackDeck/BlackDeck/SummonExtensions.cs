namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SummonExtensions
{
	[CompilerGenerated]
	private sealed class <GetCards>d__0 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConfigCard <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<IDataSummonCard> summonCards; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataSummonCard> <>3__summonCards; //Field offset: 0x30
		private DateTime currentTime; //Field offset: 0x38
		public DateTime <>3__currentTime; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDataSummonCard> <>7__wrap1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IConfigCard> <>7__wrap2; //Field offset: 0x50

		private override IConfigCard System.Collections.Generic.IEnumerator<BlackDeck.IConfigCard>.Current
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
		public <GetCards>d__0(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IConfigCard> System.Collections.Generic.IEnumerable<BlackDeck.IConfigCard>.GetEnumerator() { }

		[DebuggerHidden]
		private override IConfigCard System.Collections.Generic.IEnumerator<BlackDeck.IConfigCard>.get_Current() { }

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
	private sealed class <GetCards>d__1 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConfigCard <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<IDataSummonCard> summonCards; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataSummonCard> <>3__summonCards; //Field offset: 0x30
		private SummonRarityType rarity; //Field offset: 0x38
		public SummonRarityType <>3__rarity; //Field offset: 0x3C
		private DateTime currentTime; //Field offset: 0x40
		public DateTime <>3__currentTime; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDataSummonCard> <>7__wrap1; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IConfigCard> <>7__wrap2; //Field offset: 0x58

		private override IConfigCard System.Collections.Generic.IEnumerator<BlackDeck.IConfigCard>.Current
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
		public <GetCards>d__1(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IConfigCard> System.Collections.Generic.IEnumerable<BlackDeck.IConfigCard>.GetEnumerator() { }

		[DebuggerHidden]
		private override IConfigCard System.Collections.Generic.IEnumerator<BlackDeck.IConfigCard>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[Extension]
	[IteratorStateMachine(typeof(<GetCards>d__0))]
	public static IEnumerable<IConfigCard> GetCards(IEnumerable<IDataSummonCard> summonCards, DateTime currentTime) { }

	[Extension]
	[IteratorStateMachine(typeof(<GetCards>d__1))]
	public static IEnumerable<IConfigCard> GetCards(IEnumerable<IDataSummonCard> summonCards, SummonRarityType rarity, DateTime currentTime) { }

}

