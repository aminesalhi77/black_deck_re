namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class UnEquipCardAllHandler : DataHandlerAsyncBase<UnEquipCardAllRequest, UnEquipCardAllResult>
{
	[CompilerGenerated]
	private struct <HandleRequest>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x20
		[Nullable(0)]
		public UnEquipCardAllRequest request; //Field offset: 0x28
		[Nullable(0)]
		public UnEquipCardAllHandler <>4__this; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private DataPlayer <player>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<String, DataModelDeck> <>7__wrap2; //Field offset: 0x48
		private Awaiter <>u__1; //Field offset: 0x70
		[Nullable(0)]
		private EquipUnEquipSlotSparringPitRequest <updateRequest>5__4; //Field offset: 0x80
		private int <i>5__5; //Field offset: 0x88

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnEquipInDeck>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataModelDeck deck; //Field offset: 0x18
		[Nullable(0)]
		public UnEquipCardAllRequest request; //Field offset: 0x20
		[Nullable(0)]
		public string deckSId; //Field offset: 0x28
		public bool isFrozenDeck; //Field offset: 0x30
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<String> <>7__wrap1; //Field offset: 0x48
		[Nullable(0)]
		private DeckEquipUnEquipRequest <updateRequest>5__3; //Field offset: 0x60
		private Awaiter <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnEquipInDeckGods>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataModelDeck deck; //Field offset: 0x18
		[Nullable(0)]
		public UnEquipCardAllRequest request; //Field offset: 0x20
		[Nullable(0)]
		public string deckSId; //Field offset: 0x28
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private GodsDeckEquipUnEquipRequest <updateRequest>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public UnEquipCardAllHandler() { }

	[AsyncStateMachine(typeof(<HandleRequest>d__0))]
	protected virtual UniTask<Boolean> HandleRequest(UnEquipCardAllRequest request, IDataRequestContext context, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UnEquipInDeck>d__1))]
	private UniTask UnEquipInDeck(string deckSId, DataModelDeck deck, UnEquipCardAllRequest request, bool isFrozenDeck, IDataRequestContext context, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UnEquipInDeckGods>d__2))]
	private UniTask UnEquipInDeckGods(string deckSId, DataModelDeck deck, UnEquipCardAllRequest request, IDataRequestContext context, CancellationToken token) { }

}

