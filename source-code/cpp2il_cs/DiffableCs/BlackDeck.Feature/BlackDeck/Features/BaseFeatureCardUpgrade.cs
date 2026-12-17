namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseFeatureCardUpgrade : FeatureBase
{
	protected IFeatureCardCollection FeatureCardCollection; //Field offset: 0x10
	protected readonly Dictionary<ResourceType, List`1<ICardBase>> ResourceCards; //Field offset: 0x18

	protected BaseFeatureCardUpgrade() { }

	protected void CheckResourceCards(ResourceType resourceType, int count, Func<ICardBase> onCreate) { }

	public virtual void OnInitialized() { }

	protected void RemoveResourceCards(IReadOnlyList<ICardBase> removeCards) { }

}

