using System;
using System.Runtime.CompilerServices;

namespace BlackDeck.Features;

public class FeatureGemMine : FeatureBase, IFeatureGemMine, IFeature
{
	[CompilerGenerated]
	private Action m_OnUpgraded;

	private IFeatureTimer _featureTimer;

	public event Action OnUpgraded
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

	private void InvokeOnUpgraded()
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public int GetLevel()
	{
		return 0;
	}

	public int GetMaxLevel()
	{
		return 0;
	}

	public TimeSpan GetRegenTime()
	{
		return default;
	}

	public TimeSpan GetRegenTimeAfterUpgrade()
	{
		return default;
	}

	public TimeSpan GetLeftTimeForGem()
	{
		return default;
	}

	public int GetGemMineCount()
	{
		return 0;
	}

	public int GetCapacity()
	{
		return 0;
	}

	public int GetCapacityAfterUpgrade()
	{
		return 0;
	}

	public bool CheckUpgrade()
	{
		return false;
	}

	public int GetUpgradePrice()
	{
		return 0;
	}

	public void Upgrade()
	{
	}

	public void Collect()
	{
	}
}
