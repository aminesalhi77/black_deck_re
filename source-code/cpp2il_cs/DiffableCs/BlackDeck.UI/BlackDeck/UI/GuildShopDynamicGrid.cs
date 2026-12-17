namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class GuildShopDynamicGrid : DynamicGrid<GuildShopElement, GuildShopDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public GuildShopDynamicGrid() { }

	protected virtual DynamicElement<GuildShopElement, GuildShopDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

