namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class GuildWarLeaderboardWindowDynamicGrid : DynamicGrid<GuildWarLeaderboardItem, GuildWarLeaderboardWindowDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public GuildWarLeaderboardWindowDynamicGrid() { }

	protected virtual DynamicElement<GuildWarLeaderboardItem, GuildWarLeaderboardWindowDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

