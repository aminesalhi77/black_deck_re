namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class CheatSimulationLootGenerateHandler : DataHandlerBase<CheatSimulationLootGenerateRequest, CheatSimulationLootGenerateResult>
{
	[CompilerGenerated]
	private sealed class <GetLoot>d__2 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IDataModelItem <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<IDataModelItem> loot; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelItem> <>3__loot; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDataModelItem> <>7__wrap1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IDataModelItem> <>7__wrap2; //Field offset: 0x40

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
		public <GetLoot>d__2(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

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


	public CheatSimulationLootGenerateHandler() { }

	private string DataModelItemToString(IDataModelItem item) { }

	private Dictionary<String, Int32> GenerateLoot(IGameItemGroup group, int amount, int rank, IGameRandom random) { }

	[IteratorStateMachine(typeof(<GetLoot>d__2))]
	private IEnumerable<IDataModelItem> GetLoot(IEnumerable<IDataModelItem> loot) { }

	protected virtual bool HandleRequest(CheatSimulationLootGenerateRequest request, IDataRequestContext context) { }

}

