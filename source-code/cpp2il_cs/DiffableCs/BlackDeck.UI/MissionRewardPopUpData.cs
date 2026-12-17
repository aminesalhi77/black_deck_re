//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class MissionRewardPopUpData : WindowData
{
	public string Title; //Field offset: 0x10
	public IReadOnlyList<IDataModelItem> Loot; //Field offset: 0x18
	public Action OnHide; //Field offset: 0x20

	public MissionRewardPopUpData() { }

}

