namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class UpdateProfileRequestHandler : DataHandlerAsyncBase<UpdateProfileRequest, UpdateProfileResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataEventBase, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_0(IDataEventBase e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public IConfigMission missionConfig; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal bool <HandleRequest>b__1(DataModelMission x) { }

	}

	[CompilerGenerated]
	private struct <HandleRequest>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x20
		[Nullable(0)]
		public UpdateProfileRequest request; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		public UpdateProfileRequestHandler <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private DataPlayer <player>5__2; //Field offset: 0x40
		[Nullable(0)]
		private DungeonsCheckStateRequest <dungeonRequest>5__3; //Field offset: 0x48
		private Awaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public UpdateProfileRequestHandler() { }

	private void CheckFoilMigration(DataPlayer player, UpdateProfileRequest request) { }

	[AsyncStateMachine(typeof(<HandleRequest>d__0))]
	protected virtual UniTask<Boolean> HandleRequest(UpdateProfileRequest request, IDataRequestContext context, CancellationToken token) { }

}

