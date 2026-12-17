using System;
using System.Runtime.CompilerServices;

namespace BlackDeck.Features;

public class FeatureSettings : FeatureBase, IFeatureSettings, IFeature
{
	[CompilerGenerated]
	private Action m_OnFastSacrificeSettingsChanged;

	private int _battleSpeed;

	private int _autoBattleSpeed;

	public int BattleSpeed
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int AutoBattleSpeed
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsBattleAutoplayEnable { get; set; }

	public bool DontShowSacrificeCard3Stars
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool DontShowSacrificeCardWithEquipments
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool DontShowPossibleUseCardInFuse
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool DontShowSacrificeCardWithFoil
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsUsingFastSacrificeRareCards
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsUsingFastSacrificeEpicCards
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsPriorityFastSacrificeBrews
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool DontShowSacrificeCardTrait
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool DontShowSacrificeCardSkins
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int EquipmentUpgradeOption
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public event Action OnFastSacrificeSettingsChanged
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
}
