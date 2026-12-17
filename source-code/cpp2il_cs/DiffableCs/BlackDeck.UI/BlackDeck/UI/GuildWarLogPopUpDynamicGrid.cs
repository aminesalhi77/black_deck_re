namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class GuildWarLogPopUpDynamicGrid : DynamicGrid<GuildWarLogPanel, GuildWarLogPopUpDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public GuildWarLogPopUpDynamicGrid() { }

	protected virtual DynamicElement<GuildWarLogPanel, GuildWarLogPopUpDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

