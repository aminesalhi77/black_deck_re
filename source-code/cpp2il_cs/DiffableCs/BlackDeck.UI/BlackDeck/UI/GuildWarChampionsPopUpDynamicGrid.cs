namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class GuildWarChampionsPopUpDynamicGrid : DynamicGrid<GuildWarChampionUserPanel, GuildWarChampionsPopUpDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public GuildWarChampionsPopUpDynamicGrid() { }

	protected virtual DynamicElement<GuildWarChampionUserPanel, GuildWarChampionsPopUpDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

