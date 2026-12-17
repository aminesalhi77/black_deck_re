namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MinigameLogs : IMinigameLogs
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigCardMiniGame, Int32> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <AddStep>b__10_0(IConfigCardMiniGame e) { }

	}

	[NullableContext(0)]
	internal class StepLog
	{
		public Nullable<Int32> updatedAllyCardPower; //Field offset: 0x10
		[Nullable(1)]
		public List<Int32> enemiesPower; //Field offset: 0x18
		public Nullable<Int32> selectedCardPower; //Field offset: 0x20
		public LootFactorType factorType; //Field offset: 0x28
		public Nullable<Int32> factorValue; //Field offset: 0x2C

		public StepLog() { }

	}

	private readonly List<StepLog> _stepLogs; //Field offset: 0x10
	private int _startAllyPower; //Field offset: 0x18
	private int _stepIndex; //Field offset: 0x1C
	[CompilerGenerated]
	private MiniGameMode <GameMode>k__BackingField; //Field offset: 0x20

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

	public MinigameLogs() { }

	public void AddStep(IConfigStepMiniGame stepConfig, int startAllyCardPower) { }

	public override JObject CreateLogObject() { }

	[CompilerGenerated]
	public override MiniGameMode get_GameMode() { }

	public override int get_StepCounter() { }

	public void Reset(MiniGameMode gameMode) { }

	[CompilerGenerated]
	private void set_GameMode(MiniGameMode value) { }

	public void SetSelectedCardPower(int selectedCardPower) { }

	public void SetSelectedLoot(IConfigLootFactorMiniGame lootFactor, int updatedAllyCardPower) { }

}

