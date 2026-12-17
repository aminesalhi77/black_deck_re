namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class MissionCompletedWindowData : WindowData
{
	public IReadOnlyList<IDataModelItem> Loots; //Field offset: 0x10
	public string MissionName; //Field offset: 0x18

	public MissionCompletedWindowData(IReadOnlyList<IDataModelItem> loots, string missionName) { }

}

