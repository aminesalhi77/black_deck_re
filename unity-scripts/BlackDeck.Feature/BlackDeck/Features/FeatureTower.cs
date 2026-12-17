using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

internal sealed class FeatureTower : FeatureBase, IFeatureTower, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitializeFields_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTower _003C_003E4__this;

		public CancellationToken token;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowConnectedLootPopUp_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTower _003C_003E4__this;

		public CancellationToken token;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitAllRewards_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTower _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	private IFeatureBattle _featureBattle;

	private IFeatureRewards _featureRewards;

	private IFeatureTutorial _featureTutorial;

	private IFeatureCardCollection _featureCardCollection;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private List<IDataModelItem> _cachedLootForUI;

	private List<ITowerCardID> _currentTowerIds;

	private List<IBattleCard> _startEnemiesDeck;

	private List<IDeckCard> _lootCards;

	private List<IDeckCard> _cards;

	private ITowerCheckpointProgress _checkpointProgress;

	private IDataModelTowerLoot _generatedReward;

	private int _towerMaxProgress;

	private int _towerCurrentFloor;

	private List<IDataModelItem> _chestRewards;

	private const string Mimic = "Mimic";

	private const string GoldReward = "GoldReward";

	private const string GoldChest = "GoldChest";

	private const string MonolithBuff = "Monolith_Buff";

	private const string MonolithFire = "Monolith_Fire";

	private const string MonolithHeal = "Monolith_Heal";

	private const string MonolithPoison = "Monolith_Poison";

	private IReadOnlyList<string> _monolithKeys;

	private IReadOnlyList<string> _rewardKeys;

	public int TowerMaxProgress
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int CurrentTowerProgress
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public bool IsCanPlay => false;

	public int TowerStartProgress { get; private set; }

	public int LastTowerProgress { get; private set; }

	public int StartTowerFloor { get; set; }

	public int StartTowerKills { get; private set; }

	public int StartTowerMax { get; private set; }

	public int CurrentTowerFloor { get; private set; }

	public int TowerMaxFloor { get; private set; }

	public int StartCheckPoint { get; private set; }

	public int LastKills { get; private set; }

	private bool IsMimicRandom => false;

	private bool IsUseChestOrGoldFirstPosition => false;

	private bool CageAndTwoMonoliths => false;

	public bool RewardWindowShown { get; private set; }

	public override void OnInitialized()
	{
	}

	[AsyncStateMachine(typeof(_003CInitializeFields_003Ed__6))]
	public UniTask InitializeFields(CancellationToken token)
	{
		return default;
	}

	public int ProgressToTowerFloor(int inProgress)
	{
		return 0;
	}

	public int TowerFloorToProgress(int floor)
	{
		return 0;
	}

	public void OnTowerLevelWillStart(int towerFloor)
	{
	}

	private int CalculateLastTowerProgress()
	{
		return 0;
	}

	public void AddTowerEnemyKill()
	{
	}

	public List<ITowerCardID> CardIdsOnCheckpoint(int checkPointID, bool canGenerateBoss = true)
	{
		return null;
	}

	public IEventTowerCheckPoint GetCheckPoint(int num)
	{
		return null;
	}

	public int GetCardCategory(string inId)
	{
		return 0;
	}

	public IEventTowerFloor GetEventTowerFloor(int num)
	{
		return null;
	}

	public int GetCardTowerLevel(int checkPointId, int floorNum, string cardId)
	{
		return 0;
	}

	public void SetGeneratedReward(IDataModelTowerLoot inRewards)
	{
	}

	public void SetupNewTowerEvent()
	{
	}

	public void SetStartEnemyDeck(IEnumerable<IBattleCard> inDeck)
	{
	}

	public List<IDeckCard> GetTowerDeckCards(bool generateNew)
	{
		return null;
	}

	public void OnEnemyCardAddedOnField(ref IBattleCard card)
	{
	}

	public void OnCardDestroyed(IBattleCard card, CancellationToken token)
	{
	}

	public TowerFinishBattleRequest CreateFinishRequest(int checkPoint)
	{
		return null;
	}

	public TowerCheckpointClearedRequest CreateCheckpointClearedRequest(int checkPoint)
	{
		return null;
	}

	public List<IDataModelItem> GetChestFinalReward()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CShowConnectedLootPopUp_003Ed__85))]
	public UniTask ShowConnectedLootPopUp(CancellationToken token)
	{
		return default;
	}

	public IReadOnlyList<IDataModelItem> GetAllLoot()
	{
		return null;
	}

	private bool GenerateFirstPosition(ref List<int> pos)
	{
		return false;
	}

	private void GenerateSecondPosition(ref List<int> pos, bool useChestOrGold)
	{
	}

	public void OnCloseRewardWindow()
	{
	}

	private void GoldRewardOrChestDestroyed(ref IBattleCard card, CancellationToken token)
	{
	}

	[AsyncStateMachine(typeof(_003CWaitAllRewards_003Ed__96))]
	private UniTask WaitAllRewards()
	{
		return default;
	}

	private void GenerateCheckPointLoot()
	{
	}

	private int GetNumberOfUnitsOnFloor(int floor)
	{
		return 0;
	}

	private IEnumerable<string> GetIdsWithBucketShift(int bucketShift, ConfigEnums.CardTypes cardType)
	{
		return null;
	}

	private IDeckCard GetCageEnemy()
	{
		return null;
	}

	private List<IDeckCard> GetCageEnemies(int count)
	{
		return null;
	}

	private IDeckCard GetRewardOrEnemy(bool isReward)
	{
		return null;
	}

	private int RandomZeroToInt(int maxCount)
	{
		return 0;
	}

	private bool IsGoldReward(string cardId)
	{
		return false;
	}

	private bool IsGoldChest(string cardId)
	{
		return false;
	}
}
