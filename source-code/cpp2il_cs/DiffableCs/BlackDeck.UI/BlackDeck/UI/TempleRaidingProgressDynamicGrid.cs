namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class TempleRaidingProgressDynamicGrid : DynamicGrid<TempleRaidingProgressPoint, TempleRaidingProgressPointData>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public TempleRaidingProgressDynamicGrid() { }

	protected virtual DynamicElement<TempleRaidingProgressPoint, TempleRaidingProgressPointData> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

