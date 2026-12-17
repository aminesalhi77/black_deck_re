namespace BlackDeck.Config;

public class DungeonDurationCycle : IDungeonDurationCycle
{
	[FromCsv("Start date")]
	[Nullable(1)]
	[SerializeField]
	internal SerializableDateTimeUtc startDate; //Field offset: 0x10
	[FromCsv("Cycle")]
	[SerializeField]
	internal int cycle; //Field offset: 0x18
	[FromCsv("Duration")]
	[SerializeField]
	internal int duration; //Field offset: 0x1C

	private override int BlackDeck.IDungeonDurationCycle.Cycle
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IDungeonDurationCycle.Duration
	{
		private get { } //Length: 8
	}

	private override DateTime BlackDeck.IDungeonDurationCycle.StartDate
	{
		private get { } //Length: 28
	}

	public DungeonDurationCycle() { }

	private override int BlackDeck.IDungeonDurationCycle.get_Cycle() { }

	private override int BlackDeck.IDungeonDurationCycle.get_Duration() { }

	private override DateTime BlackDeck.IDungeonDurationCycle.get_StartDate() { }

	public override DateTime CycleStart(DateTime now) { }

	public int GetCountCycles(DateTime now) { }

	public override ValueTuple<DateTime, DateTime> GetDataCycle(DateTime now) { }

}

