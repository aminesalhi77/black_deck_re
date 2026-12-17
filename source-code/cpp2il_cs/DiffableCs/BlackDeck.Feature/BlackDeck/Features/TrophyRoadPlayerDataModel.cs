namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadPlayerDataModel : ITrophyRoadPlayerDataModel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public string missionId; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal bool <GetMissionData>b__0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private struct <ClaimBonusRequestAsync>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<DataTrophyRoadClaimBonusRequest> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TrophyRoadPlayerDataModel <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public DataTrophyRoadClaimBonusRequest request; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataTrophyRoadClaimBonusRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateRequestAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<DataTrophyRoadUpdateRequest> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TrophyRoadPlayerDataModel <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public DataTrophyRoadUpdateRequest request; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataTrophyRoadUpdateRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IData _data; //Field offset: 0x10
	private ITrophyRoadConfigProvider _configProvider; //Field offset: 0x18
	private IFeatureMissions _featureMissions; //Field offset: 0x20

	public TrophyRoadPlayerDataModel(IData data, ITrophyRoadConfigProvider configProvider) { }

	[AsyncStateMachine(typeof(<ClaimBonusRequestAsync>d__8))]
	public override UniTask<DataTrophyRoadClaimBonusRequest> ClaimBonusRequestAsync(DataTrophyRoadClaimBonusRequest request) { }

	public override int GetBonusRewardsCount(string trophyRoadId) { }

	public override int GetEventPoints(string trophyRoadId) { }

	public override IDataModelMission GetMissionData(string missionId) { }

	[AsyncStateMachine(typeof(<UpdateRequestAsync>d__7))]
	public override UniTask<DataTrophyRoadUpdateRequest> UpdateRequestAsync(DataTrophyRoadUpdateRequest request) { }

}

