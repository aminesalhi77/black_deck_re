using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Features;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[UsedImplicitly]
public sealed class FeatureCheats : FeatureBase, IFeatureCheats, IFeature, INotifyPropertyChanged
{
	[CompilerGenerated]
	private PropertyChangedEventHandler m_PropertyChanged;

	public bool IsTestNotification => false;

	public bool IsClickObjectEnable => false;

	public bool IsUseFuseWithoutCards => false;

	public List<string> SelectedCards { get; set; }

	public string SelectedGod
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool ShowPowersInfoDebug => false;

	public bool OverrideNetworkMode { get; set; }

	public bool OverrideNakamaSettings { get; set; }

	public NetworkMode NetworkMode { get; set; }

	public string NakamaScheme { get; set; }

	public string NakamaServerAddress { get; set; }

	public string NakamaServerKey { get; set; }

	public int NakamaServerPort { get; set; }

	public string EnemyGuildId { get; set; }

	public string WarId { get; set; }

	public bool IsCopyDeckButtonsActive { get; }

	public bool ShowPower => false;

	public int GuildShard => 0;

	public event PropertyChangedEventHandler PropertyChanged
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

	public void AddOffers(List<string> ids)
	{
	}

	public void ShowDebugPanel()
	{
	}

	public void x5()
	{
	}

	public void SkipTutorial()
	{
	}

	public void SetRank(int rank)
	{
	}

	public void SetCups(int cups)
	{
	}

	public void AddResource(ConfigEnums.ResourceType resourceType, int resourceCount)
	{
	}

	public IDataModelArenaPlayer ChangeArenaPlayerCardsDefend(IDataModelArenaPlayer dataPlayer, IReadOnlyList<IDeckCard> cards)
	{
		return null;
	}

	public IArenaPlayerCheatConverter GetArenaPlayerCheatConverter()
	{
		return null;
	}
}
