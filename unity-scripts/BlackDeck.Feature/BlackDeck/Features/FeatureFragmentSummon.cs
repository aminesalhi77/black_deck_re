using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackDeck.Data;

namespace BlackDeck.Features;

public class FeatureFragmentSummon : FeatureBase, IFeatureFragmentSummon, IFeature
{
	[CompilerGenerated]
	private Action<IConfigCard> m_OnFragmentSummon;

	private DataFeatureFragmentSummon _dataFeatureFragmentSummon;

	public event Action<IConfigCard> OnFragmentSummon
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void InvokeFragmentSummon(IEventBase eventBase)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public IReadOnlyList<IFragmentSummonCardConfig> GetAvailableIdsCardConfigs()
	{
		return null;
	}

	public bool IsCardLimit(string cardId)
	{
		return false;
	}

	public string GetCardId(string gameItemId)
	{
		return null;
	}

	public string GetShardId(string cardId)
	{
		return null;
	}

	public IConfigCard GetCardConfig(string gameItemId)
	{
		return null;
	}

	public int GetShardCount(string cardId)
	{
		return 0;
	}

	public int GetShardPrice(string cardId)
	{
		return 0;
	}

	public string GetPriceString(IConfigCard configCard, string format, bool highlightDeficit)
	{
		return null;
	}

	public void Summon(string cardId)
	{
	}

	public void Transition(string cardId)
	{
	}

	public int GetAlerts()
	{
		return 0;
	}
}
