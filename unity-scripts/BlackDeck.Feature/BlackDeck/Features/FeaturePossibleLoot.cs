using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeaturePossibleLoot : FeatureBase, IFeaturePossibleLoot, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitializeLoot_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeaturePossibleLoot _003C_003E4__this;

		public CancellationToken token;

		private IReadOnlyList<IConfigCampaignChapter> _003Cchapters_003E5__2;

		private IReadOnlyList<IDungeonConfig> _003Cdungeons_003E5__3;

		private int _003CchapterIndex_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private IFeatureDecks _featureDecks;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureRewards _featureRewards;

	private DataFeaturePossibleLoot _dataFeaturePossibleLoot;

	private Dictionary<string, List<IDataModelItem>> _cachedLoot => null;

	public override void OnInitialized()
	{
	}

	[AsyncStateMachine(typeof(_003CInitializeLoot_003Ed__7))]
	public UniTask InitializeLoot(CancellationToken token)
	{
		return default;
	}

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int currentEpisode, int currentLevel, int campaignDifficulty)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty, ConfigEnums.GameItemType itemType)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleLimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty, int lootReceivedCount)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleUnlimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty)
	{
		return null;
	}

	private IReadOnlyList<IDataLootConfig> GetCampaignLevelLootConfig(int levelAbsoluteNumber, int campaignDifficulty)
	{
		return null;
	}

	public void GetCampaignPossibleLoot(out List<IReadOnlyList<IDataModelItem>> loots, int currentEpisode, int campaignDifficulty)
	{
		loots = null;
	}

	public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level, ConfigEnums.ResourceType resourceFilter)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLimitedLoot(string dungeonId, int level, int limit)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetDungeonsPossibleUnlimitedLoot(string dungeonId, int level)
	{
		return null;
	}

	private IDungeonConfig GetDungeonConfig(string id)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetPackagePossibleLoot(ILootPackage lootPackage)
	{
		return null;
	}

	public void GetItemMinMaxRank(IReadOnlyList<IDataModelItem> items, out int equipmentMinRank, out int equipmentMaxRank)
	{
		equipmentMinRank = default;
		equipmentMaxRank = default;
	}

	public List<IDataModelEquipment> GetOneItemByRank(IReadOnlyList<IDataModelItem> items)
	{
		return null;
	}

	public void CombineLoot(List<IReadOnlyList<IDataModelItem>> loots, out IReadOnlyList<IDataModelItem> equipments, out int equipmentMinRank, out int equipmentMaxRank, out IReadOnlyList<IDataModelItem> resources)
	{
		equipments = null;
		equipmentMinRank = default;
		equipmentMaxRank = default;
		resources = null;
	}

	public void CombineLoot(IReadOnlyList<IDataModelItem> loot, out List<IDataModelItem> ring, out List<IDataModelItem> necklace, out List<IDataModelItem> banner, out List<IDataModelItem> others)
	{
		ring = null;
		necklace = null;
		banner = null;
		others = null;
	}

	private List<IDataModelItem> ClearLootFromEmptyPackages(IEnumerable<IDataModelItem> items)
	{
		return null;
	}

	private IReadOnlyList<IDataModelItem> GetAllItems(IEnumerable<IDataModelItem> items, ConfigEnums.GameItemType type)
	{
		return null;
	}
}
