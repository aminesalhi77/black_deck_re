using System;
using System.Collections.Generic;

namespace BlackDeck.Features;

public abstract class BaseFeatureCardUpgrade : FeatureBase
{
	protected IFeatureCardCollection FeatureCardCollection;

	protected readonly Dictionary<ConfigEnums.ResourceType, List<ICardBase>> ResourceCards;

	public override void OnInitialized()
	{
	}

	protected void CheckResourceCards(ConfigEnums.ResourceType resourceType, int count, Func<ICardBase> onCreate)
	{
	}

	protected void RemoveResourceCards(IReadOnlyList<ICardBase> removeCards)
	{
	}
}
