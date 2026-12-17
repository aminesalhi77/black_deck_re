namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MahjongLogs : IMinigameLogs
{
	[Nullable(0)]
	internal class MahjongLogCard
	{
		public readonly string type; //Field offset: 0x10
		public readonly int value; //Field offset: 0x18
		public readonly int slot; //Field offset: 0x1C

		public MahjongLogCard(IConfigCardMiniGame configCardMiniGame, int id) { }

	}

	[Nullable(0)]
	private struct Step
	{
		public int startPlayerCardPower; //Field offset: 0x0
		public int endPlayerCardPower; //Field offset: 0x4
		public List<MahjongLogCard> availableCards; //Field offset: 0x8
		public MahjongLogCard selectCard; //Field offset: 0x10

	}

	private List<Step> _steps; //Field offset: 0x10
	[CompilerGenerated]
	private MiniGameMode <GameMode>k__BackingField; //Field offset: 0x18

	public private override MiniGameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override int StepCounter
	{
		 get { } //Length: 72
	}

	public MahjongLogs() { }

	public void AddStep(IEnumerable<MahjongLogCard> availableCards, MahjongLogCard selectCard, int startPlayerCardPower, int endPlayerCardPower) { }

	public override JObject CreateLogObject() { }

	[CompilerGenerated]
	public override MiniGameMode get_GameMode() { }

	public override int get_StepCounter() { }

	public void Reset(MiniGameMode gameMode) { }

	[CompilerGenerated]
	private void set_GameMode(MiniGameMode value) { }

}

