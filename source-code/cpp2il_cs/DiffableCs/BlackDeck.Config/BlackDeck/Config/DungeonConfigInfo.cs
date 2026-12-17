namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DungeonConfigInfo
{
	[FromCsv("Id")]
	[SerializeField]
	internal string id; //Field offset: 0x10
	[FromCsv("Rank unlock")]
	[SerializeField]
	internal int rankUnlock; //Field offset: 0x18
	[FromCsv("Initial unlock")]
	[SerializeField]
	internal int initialUnlock; //Field offset: 0x1C
	[FromCsv("Unlock gems")]
	[SerializeField]
	internal int unlockGems; //Field offset: 0x20
	[FromCsv("Unlock period")]
	[SerializeField]
	internal int unlockPeriod; //Field offset: 0x24
	[FromCsv("Icon")]
	[SerializeField]
	internal string icon; //Field offset: 0x28
	[FromCsv("Image")]
	[SerializeField]
	internal string image; //Field offset: 0x30
	[SerializeField]
	internal List<DungeonDurationCycle> durationCycles; //Field offset: 0x38

	public DungeonConfigInfo() { }

}

