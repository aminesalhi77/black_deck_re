namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class GuildPanelDynamicGrid : DynamicGrid<GuildPanel, GuildPanelDynamic>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public GuildPanelDynamicGrid() { }

	protected virtual DynamicElement<GuildPanel, GuildPanelDynamic> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

