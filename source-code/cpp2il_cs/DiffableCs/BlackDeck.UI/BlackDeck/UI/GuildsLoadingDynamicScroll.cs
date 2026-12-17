namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
[NullableContext(1)]
public class GuildsLoadingDynamicScroll : BaseLoadingDynamicScroll<GuildPanelDynamicGrid, GuildPanel, GuildPanelDynamic>
{

	public GuildsLoadingDynamicScroll() { }

	protected virtual GuildPanelDynamic CreateLoadingElement(bool isNext) { }

}

