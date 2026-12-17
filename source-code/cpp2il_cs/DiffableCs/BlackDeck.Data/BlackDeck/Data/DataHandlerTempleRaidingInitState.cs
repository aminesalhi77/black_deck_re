namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerTempleRaidingInitState : DataHandlerBase<DataRequestTempleRaidingInitState, DataResultTempleRaidingInitState>
{
	[CompilerGenerated]
	private sealed class <GetItems>d__3 : IEnumerable<RectInt>, IEnumerable, IEnumerator<RectInt>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private RectInt <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x24
		[Nullable(0)]
		private Vector2Int[] positions; //Field offset: 0x28
		[Nullable(0)]
		public Vector2Int[] <>3__positions; //Field offset: 0x30
		[Nullable(0)]
		private Vector2Int[] size; //Field offset: 0x38
		[Nullable(0)]
		public Vector2Int[] <>3__size; //Field offset: 0x40
		private int <length>5__2; //Field offset: 0x48
		private int <i>5__3; //Field offset: 0x4C

		private override RectInt System.Collections.Generic.IEnumerator<UnityEngine.RectInt>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 16
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetItems>d__3(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<RectInt> System.Collections.Generic.IEnumerable<UnityEngine.RectInt>.GetEnumerator() { }

		[DebuggerHidden]
		private override RectInt System.Collections.Generic.IEnumerator<UnityEngine.RectInt>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public DataHandlerTempleRaidingInitState() { }

	private void ApplyReward(DataRequestTempleRaidingInitState request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random, IGameTime time) { }

	private void GenerateNextStage(DataRequestTempleRaidingInitState request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random) { }

	[IteratorStateMachine(typeof(<GetItems>d__3))]
	private IEnumerable<RectInt> GetItems(Vector2Int[] positions, Vector2Int[] size) { }

	protected virtual bool HandleRequest(DataRequestTempleRaidingInitState request, IDataRequestContext context) { }

}

