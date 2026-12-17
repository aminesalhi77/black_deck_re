namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class GameExtensions
{
	[CompilerGenerated]
	private sealed class <SelectEquipments>d__4 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IDataModelItem <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<IDataModelItem> items; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelItem> <>3__items; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDataModelItem> <>7__wrap1; //Field offset: 0x38

		private override IDataModelItem System.Collections.Generic.IEnumerator<BlackDeck.IDataModelItem>.Current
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
		public <SelectEquipments>d__4(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IDataModelItem> System.Collections.Generic.IEnumerable<BlackDeck.IDataModelItem>.GetEnumerator() { }

		[DebuggerHidden]
		private override IDataModelItem System.Collections.Generic.IEnumerator<BlackDeck.IDataModelItem>.get_Current() { }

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
	private sealed class <SelectEquipmentsByRarity>d__5 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IDataModelItem <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<IDataModelItem> items; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelItem> <>3__items; //Field offset: 0x30
		private EquipmentRarity rarity; //Field offset: 0x38
		public EquipmentRarity <>3__rarity; //Field offset: 0x3C
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDataModelItem> <>7__wrap1; //Field offset: 0x40

		private override IDataModelItem System.Collections.Generic.IEnumerator<BlackDeck.IDataModelItem>.Current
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
		public <SelectEquipmentsByRarity>d__5(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IDataModelItem> System.Collections.Generic.IEnumerable<BlackDeck.IDataModelItem>.GetEnumerator() { }

		[DebuggerHidden]
		private override IDataModelItem System.Collections.Generic.IEnumerator<BlackDeck.IDataModelItem>.get_Current() { }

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
	public static int GetItemsAmount(IEnumerable<IDataModelItem> items, GameItemType type) { }

	[Extension]
	public static bool IsContain(IDataModelItem item, GameItemType type) { }

	[Extension]
	public static List<String> NormalizeTags(IEnumerable<String> tags, IBattleCard owner, IBattleCard source) { }

	[Extension]
	public static IReadOnlyList<IAbilitiesTargetTags> NormalizeTags(IReadOnlyList<IAbilitiesTargetTags> abilitiesTargetTags, IBattleCard owner, IBattleCard source) { }

	[Extension]
	[IteratorStateMachine(typeof(<SelectEquipments>d__4))]
	public static IEnumerable<IDataModelItem> SelectEquipments(IEnumerable<IDataModelItem> items) { }

	[Extension]
	[IteratorStateMachine(typeof(<SelectEquipmentsByRarity>d__5))]
	public static IEnumerable<IDataModelItem> SelectEquipmentsByRarity(IEnumerable<IDataModelItem> items, EquipmentRarity rarity) { }

}

