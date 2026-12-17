namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigLiveOpsBotsTable : BaseConfig, IConfigLiveOpsBotsTable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, Int32> <>9__24_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String, Int32> <>9__24_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <UpdateData>b__24_0(string x) { }

		[NullableContext(0)]
		internal int <UpdateData>b__24_1(string x) { }

	}

	[SerializeField]
	private int startBotsPointsValue; //Field offset: 0x18
	[SerializeField]
	private Vector2 startValueCorrection; //Field offset: 0x1C
	[SerializeField]
	private Vector2 screenOpenCorrection; //Field offset: 0x24
	[SerializeField]
	private float groupFillingStartPercent; //Field offset: 0x2C
	[SerializeField]
	private int groupFillingTime; //Field offset: 0x30
	[SerializeField]
	private int leaderboardRefreshTime; //Field offset: 0x34
	[SerializeField]
	private List<Int32> pointsValues; //Field offset: 0x38
	[SerializeField]
	private List<Int32> pointsWeights; //Field offset: 0x40

	public override float GroupFillingStartPercent
	{
		 get { } //Length: 8
	}

	public override int GroupFillingTime
	{
		 get { } //Length: 8
	}

	public override int LeaderBoardRefreshTime
	{
		 get { } //Length: 8
	}

	public override List<Int32> PointsValues
	{
		 get { } //Length: 8
	}

	public override List<Int32> PointsWeights
	{
		 get { } //Length: 8
	}

	public override Vector2 ScreenOpenCorrection
	{
		 get { } //Length: 8
	}

	public override int StartBotsPointsValue
	{
		 get { } //Length: 8
	}

	public override Vector2 StartValueCorrection
	{
		 get { } //Length: 8
	}

	public ConfigLiveOpsBotsTable() { }

	public override float get_GroupFillingStartPercent() { }

	public override int get_GroupFillingTime() { }

	public override int get_LeaderBoardRefreshTime() { }

	public override List<Int32> get_PointsValues() { }

	public override List<Int32> get_PointsWeights() { }

	public override Vector2 get_ScreenOpenCorrection() { }

	public override int get_StartBotsPointsValue() { }

	public override Vector2 get_StartValueCorrection() { }

	public void UpdateData(LiveOpsBotsTableCommonData commonData) { }

}

