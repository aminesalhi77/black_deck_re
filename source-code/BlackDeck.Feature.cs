using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using BlackDeck.Config;
using BlackDeck.Data;
using BlackDeck.Features;
using BlackDeck.Network;
using BlackDeck.UI;
using CodeStage.AntiCheat.Detectors;
using CodeStage.AntiCheat.Genuine.CodeHash;
using Core5;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Play.Common;
using Google.Play.Review;
using Helpshift;
using Nakama;
using Sentry;
using Sentry.Unity;
using TMPro;
using TapjoyUnity;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.U2D;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck
{
	public enum BattleCardEffectStatus
	{
		Active,
		Transformative,
		Suppressed
	}
	internal class BattleCardEffectUIData : IBattleCardEffectUIData
	{
		private readonly CardPropertyType _statEffectType;

		public IBattleCard BattleCard
		{
			get
			{
				throw null;
			}
		}

		public IBattleCardEffect BattleCardEffect
		{
			get
			{
				throw null;
			}
		}

		public IConfigEquipmentEffect EquipmentEffect
		{
			get
			{
				throw null;
			}
		}

		public BattleCardEffectStatus BattleCardEffectStatus
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityType SuppressedType
		{
			get
			{
				throw null;
			}
		}

		public IConfigSetEquipment ConfigSetEquipment
		{
			get
			{
				throw null;
			}
		}

		public int CurrentDuration
		{
			get
			{
				throw null;
			}
		}

		public int Duration
		{
			get
			{
				throw null;
			}
		}

		public Color Color
		{
			get
			{
				throw null;
			}
		}

		public bool IsDebug
		{
			get
			{
				throw null;
			}
		}

		public float DistributedAbilityValue
		{
			get
			{
				throw null;
			}
		}

		public int DistributedAbilityCurrentValue
		{
			get
			{
				throw null;
			}
		}

		public float Value
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CustomValue
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CurrentValue
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int CurrentLimit
		{
			get
			{
				throw null;
			}
		}

		public int Limit
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityEffectQualityType EffectQuality
		{
			get
			{
				throw null;
			}
		}

		public bool IsFoilEffect
		{
			get
			{
				throw null;
			}
		}

		public BattleCardEffectUIData(IBattleCard battleCard, IBattleCardEffect cardEffect, IConfigSetEquipment configSetEquipment, Color color, BattleCardEffectStatus status, bool isDebug)
		{
			throw null;
		}

		public BattleCardEffectUIData(IConfigEquipmentEffect effect, IConfigSetEquipment configSetEquipment, Color color, BattleCardEffectStatus status, bool isDebug)
		{
			throw null;
		}

		public BattleCardEffectUIData(float statValue, CardPropertyType statEffectType, Color color, BattleCardEffectStatus status, bool isDebug)
		{
			throw null;
		}

		public string GetEffectIcon()
		{
			throw null;
		}

		public bool IsShowCard()
		{
			throw null;
		}

		public bool IsSquare()
		{
			throw null;
		}

		public string GetCardIconName()
		{
			throw null;
		}

		public string GetLabel()
		{
			throw null;
		}

		public bool TryMerge(BattleCardEffectUIData other)
		{
			throw null;
		}

		public string GetEffectLocalizationKey()
		{
			throw null;
		}

		private int GetDuration()
		{
			throw null;
		}

		private int GetCurrentDuration()
		{
			throw null;
		}

		private bool CheckResurrectDuration(out int stateResurrectTurnUi)
		{
			throw null;
		}
	}
	public class FeatureCardEffectInfo : FeatureBase, IFeatureCardEffectInfo, IFeature
	{
		private sealed class <GetAllBattleCardEffects>d__9 : IEnumerable<BattleCardEffectUIData>, IEnumerable, IEnumerator<BattleCardEffectUIData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private BattleCardEffectUIData <>2__current;

			private int <>l__initialThreadId;

			public FeatureCardEffectInfo <>4__this;

			private IBattleCard battleCard;

			public IBattleCard <>3__battleCard;

			private IReadOnlyList<IConfigSetEquipment> <setEquipments>5__2;

			private IEnumerator<IBattleCardEffect> <>7__wrap2;

			private IEnumerator<IConfigSetEquipment> <>7__wrap3;

			private IConfigSetEquipment <setEquipment>5__5;

			private IEnumerator<IConfigEquipmentEffect> <>7__wrap5;

			private Color <effectColor>5__7;

			private Dictionary<CardPropertyType, float>.Enumerator <>7__wrap7;

			BattleCardEffectUIData IEnumerator<BattleCardEffectUIData>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetAllBattleCardEffects>d__9(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			private void <>m__Finally2()
			{
				throw null;
			}

			private void <>m__Finally3()
			{
				throw null;
			}

			private void <>m__Finally4()
			{
				throw null;
			}

			private void <>m__Finally5()
			{
				throw null;
			}

			private void <>m__Finally6()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<BattleCardEffectUIData> IEnumerable<BattleCardEffectUIData>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private IFeatureEquipmentCollection _featureEquipmentCollection;

		private IFeatureCardInfo _featureCardInfo;

		public bool IsCardEffectDebug
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public IReadOnlyList<IBattleCardEffectUIData> GetBattleCardEffects(IBattleCard battleCard)
		{
			throw null;
		}

		private bool TryMerge(IEnumerable<BattleCardEffectUIData> existingEffects, BattleCardEffectUIData newEffect)
		{
			throw null;
		}

		private IEnumerable<BattleCardEffectUIData> GetAllBattleCardEffects(IBattleCard battleCard)
		{
			throw null;
		}

		private bool TryCreateEffectUIData(IBattleCard battleCard, IBattleCardEffect effect, IReadOnlyList<IConfigSetEquipment> setEquipments, BattleCardEffectStatus effectStatus, out BattleCardEffectUIData effectUIData)
		{
			throw null;
		}

		private bool IsShowEffect(IBattleCardEffect effect)
		{
			throw null;
		}

		private IConfigSetEquipment GetSetEquipment(IReadOnlyList<IConfigSetEquipment> equipments, IConfigAbilityBase configAbilityBase)
		{
			throw null;
		}

		private Color GetEffectColor(ConfigEnums.AbilityEffectQualityType abilityEffectQualityType)
		{
			throw null;
		}

		public FeatureCardEffectInfo()
		{
			throw null;
		}
	}
	public class FeatureBattlePass : FeatureBase, IFeatureBattlePass, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <ClaimAllProcess>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattlePass <>4__this;

			public CancellationToken token;

			private int <lastLevel>5__2;

			private List<IDataModelItem> <rewards>5__3;

			private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter <>u__1;

			private int <i>5__4;

			private List<IDataModelMission>.Enumerator <>7__wrap4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClaimProcess>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattlePass <>4__this;

			public IDataModelMission mission;

			public CancellationToken token;

			public int level;

			private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClaimProcess>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public FeatureBattlePass <>4__this;

			public IReadOnlyCollection<IDataModelMission> missions;

			public CancellationToken token;

			private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private sealed class <GetUnclaimedMissions>d__78 : IEnumerable<IDataModelMission>, IEnumerable, IEnumerator<IDataModelMission>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IDataModelMission <>2__current;

			private int <>l__initialThreadId;

			private int startIndex;

			public int <>3__startIndex;

			public FeatureBattlePass <>4__this;

			private int endIndex;

			public int <>3__endIndex;

			private int <i>5__2;

			private List<IDataModelMission>.Enumerator <>7__wrap2;

			IDataModelMission IEnumerator<IDataModelMission>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetUnclaimedMissions>d__78(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IDataModelMission> IEnumerable<IDataModelMission>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SetupSeason>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattlePass <>4__this;

			public CancellationToken token;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask<AddOfferRequest>.Awaiter <>u__2;

			private UniTask<DataBattlePassInitRequest>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateTournamentData>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattlePass <>4__this;

			public int income;

			public SourceData source;

			public CancellationToken token;

			private UniTask<DataBattlePassTournamentUpdateRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<string> m_OnExpReceived;

		private Action<string> m_OnPassPurchased;

		private Action<string> m_OnSeasonStarted;

		private Action<string> m_OnSeasonFinished;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureIAP _featureIAP;

		private IFeatureOffers _featureOffers;

		private IFeatureMissions _featureMissions;

		private IFeatureRewards _featureRewards;

		private DataFeatureBattlePass _dataFeatureBattlePass;

		private IDataOfferActive _defaultOffer;

		private IDataOfferActive _premiumOffer;

		public IConfigLiveOpsEvent TournamentConfig
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private IDataModelLiveOps TournamentData
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IConfigLiveOpsEvent SeasonConfig
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private IDataModelLiveOps SeasonData
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CurrentLevel
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsDefaultPass
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsPremiumPass
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<int, List<IDataModelMission>> MissionsByLevel
		{
			get
			{
				throw null;
			}
		}

		public int FirstBonusLevel
		{
			get
			{
				throw null;
			}
		}

		public int RewardPanelLevel
		{
			get
			{
				throw null;
			}
		}

		public event Action<string> OnExpReceived
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnPassPurchased
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnSeasonStarted
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnSeasonFinished
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public void InvokeExpReceivedEvent(int count, SourceData source, IGameRandom random)
		{
			throw null;
		}

		public void Initialize()
		{
			throw null;
		}

		public void ShowPremiumOfferPopUp()
		{
			throw null;
		}

		public void ShowDefaultOfferPopUp()
		{
			throw null;
		}

		public float GetCurrentLevelProgress()
		{
			throw null;
		}

		public IEventTime GetEventTime()
		{
			throw null;
		}

		public bool IsDisplayMode()
		{
			throw null;
		}

		public bool IsActive()
		{
			throw null;
		}

		public bool IsOfferAvailable(string offerId)
		{
			throw null;
		}

		private bool IsCompleted()
		{
			throw null;
		}

		public int GetPoints()
		{
			throw null;
		}

		public int GetLevelPoints()
		{
			throw null;
		}

		public int GetMaxLevel()
		{
			throw null;
		}

		public int GetNextRewardIndex()
		{
			throw null;
		}

		public int GetLevelRewardIndex(int index)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelMission> GetUncollectedMissions()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void TournamentUpdateHandler(IEventBase eventBase)
		{
			throw null;
		}

		public string GetSeasonName()
		{
			throw null;
		}

		public UniTask ClaimProcess(IDataModelMission mission, int level, CancellationToken token)
		{
			throw null;
		}

		public UniTask ClaimAllProcess(CancellationToken token)
		{
			throw null;
		}

		public IEnumerable<IDataModelMission> GetUnclaimedMissions()
		{
			throw null;
		}

		public bool IsTournamentActive()
		{
			throw null;
		}

		public bool IsTournamentUnlocked()
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetSeasonByTournamentId(string tournamentId)
		{
			throw null;
		}

		public bool IsLootContainsCardSkin(string cardSkinId)
		{
			throw null;
		}

		public int GetAlertCount()
		{
			throw null;
		}

		public int GetTournamentAlertCount()
		{
			throw null;
		}

		private void SetSeasonConfig(IConfigLiveOpsEvent eventConfig = null)
		{
			throw null;
		}

		private UniTask<IReadOnlyList<IDataModelItem>> ClaimProcess(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token)
		{
			throw null;
		}

		private IEnumerable<IDataModelMission> GetUnclaimedMissions(int startIndex, int endIndex)
		{
			throw null;
		}

		private void OnProductPurchased(NetworkInventoryItem product)
		{
			throw null;
		}

		private void OnLiveOpsStatusChanged(string id)
		{
			throw null;
		}

		private void CreateMissionsDictionary()
		{
			throw null;
		}

		private void AddNotNullValue(List<IDataModelMission> rewards, IDataModelMission mission)
		{
			throw null;
		}

		private UniTask SetupSeason(CancellationToken token)
		{
			throw null;
		}

		private UniTask UpdateTournamentData(int income, SourceData source, CancellationToken token)
		{
			throw null;
		}

		public FeatureBattlePass()
		{
			throw null;
		}

		private bool <ShowPremiumOfferPopUp>b__45_0(IDataOfferActive o)
		{
			throw null;
		}

		private bool <ShowDefaultOfferPopUp>b__46_0(IDataOfferActive o)
		{
			throw null;
		}

		private bool <GetUncollectedMissions>b__62_0(IDataModelMission m)
		{
			throw null;
		}

		private bool <GetUncollectedMissions>b__62_1(IDataModelMission m)
		{
			throw null;
		}

		private bool <GetUncollectedMissions>b__62_2(IDataModelMission m)
		{
			throw null;
		}

		private bool <SetSeasonConfig>b__76_0(IDataOfferActive o)
		{
			throw null;
		}

		private bool <SetSeasonConfig>b__76_1(IDataOfferActive o)
		{
			throw null;
		}
	}
}
namespace BlackDeck.Config
{
	[Serializable]
	public class BlackLocaleSelector : IStartupLocaleSelector
	{
		public Locale GetStartupLocale(ILocalesProvider availableLocales)
		{
			throw null;
		}

		public BlackLocaleSelector()
		{
			throw null;
		}
	}
	public class LocalizationConfig : ScriptableObject
	{
		private DataSheet sheet;

		private List<DataSheet> dataSheets;

		public string LocalizationTableId
		{
			get
			{
				throw null;
			}
		}

		public string LocalizationContentsSheetID
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataSheet> DataSheets
		{
			get
			{
				throw null;
			}
		}

		public LocalizationConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class LocalizationData : ILocalizationData
	{
		private string id;

		private List<LocalizationLanguageData> languagesData;

		public string ID
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ILocalizationLanguageData> LanguagesData
		{
			get
			{
				throw null;
			}
		}

		public LocalizationData()
		{
			throw null;
		}
	}
	[Serializable]
	public class LocalizationLanguageData : ILocalizationLanguageData
	{
		private string language;

		private string translation;

		private bool isRichText;

		public string Language
		{
			get
			{
				throw null;
			}
		}

		public string Translation
		{
			get
			{
				throw null;
			}
		}

		public LocalizationLanguageData()
		{
			throw null;
		}
	}
	public class LocalizationSheet : ScriptableObject, ILocalizationSheet
	{
		private bool isBuiltIn;

		private List<LocalizationData> localizationData;

		public IReadOnlyList<ILocalizationData> LocalizationData
		{
			get
			{
				throw null;
			}
		}

		public bool IsBuiltIn
		{
			get
			{
				throw null;
			}
		}

		public LocalizationSheet()
		{
			throw null;
		}
	}
}
namespace BlackDeck.Feature
{
	public class FeatureCardLevelCap : FeatureBase, IFeatureCardLevelCap, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <UpgradeLevelCap>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public SourceData source;

			public CancellationToken token;

			private UniTask<DataRequestUpgradeCardLevelCap>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnCardLevelCapUpgraded;

		private IFeatureCardCollection _featureCardCollection;

		private DataFeatureCardLevelCap _dataFeatureCardLevelCap;

		public bool IsUnlock
		{
			get
			{
				throw null;
			}
		}

		public int AlertsCount
		{
			get
			{
				throw null;
			}
		}

		public int CurrentMaxCardLevelCap
		{
			get
			{
				throw null;
			}
		}

		public int NextMaxCardLevelCap
		{
			get
			{
				throw null;
			}
		}

		private IConfigTownHallCardLevelCap CurrentCardLevelCapConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigTownHallCardLevelCap NextCardLevelCapConfig
		{
			get
			{
				throw null;
			}
		}

		public event Action OnCardLevelCapUpgraded
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public int GetCurrentMaxCardLevel(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetCurrentMaxCardLevel(int rank, ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		private void CardLevelCapUpgradedHandler(IEventBase eventBase)
		{
			throw null;
		}

		public (bool, bool) CanUpgradeLevelCap()
		{
			throw null;
		}

		public UniTask UpgradeLevelCap(SourceData source, CancellationToken token)
		{
			throw null;
		}

		public void FindLevelUpPoints()
		{
			throw null;
		}

		public FeatureCardLevelCap()
		{
			throw null;
		}
	}
	public class FeatureCardConverter : BaseFeatureCardUpgrade, IFeatureCardConverter, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <Convert>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IReadOnlyList<ICardBase> sacrifices;

			public FeatureCardConverter <>4__this;

			private UniTask<CardConverterRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDataEventCardConvert> m_OnCardConvert;

		private DataFeatureCardConverter _dataFeatureCardConverter;

		public event Action<IDataEventCardConvert> OnCardConvert
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnCardConvert(IEventBase eventBase)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public IExpCard GetConverterResourceCard(int amount)
		{
			throw null;
		}

		public List<ICardBase> GetAllSacrificeCards()
		{
			throw null;
		}

		public ConfigEnums.ResourceType GetConverterResourceType()
		{
			throw null;
		}

		public int GetConvertPrice(IReadOnlyList<ICardBase> sacrificeCards)
		{
			throw null;
		}

		public int GetConvertAmount(IReadOnlyList<ICardBase> sacrificeCards)
		{
			throw null;
		}

		public int GetConvertAmount(ICardBase card)
		{
			throw null;
		}

		public bool CheckConvertPrice(IReadOnlyList<ICardBase> sacrificeCards)
		{
			throw null;
		}

		public UniTask Convert(IReadOnlyList<ICardBase> sacrifices)
		{
			throw null;
		}

		public int GetFoodConverterAlert()
		{
			throw null;
		}

		public IReadOnlyList<IConfigConverterItem> GetFoodConverterItems()
		{
			throw null;
		}

		public FeatureCardConverter()
		{
			throw null;
		}
	}
	public class FeatureConfigBundleLoader : FeatureBase, IFeatureConfigBundleLoader, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <DownloadOrLoadFromCacheBundles>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<AssetBundle> <>t__builder;

			public Bundle bundleInfo;

			public CancellationToken cancellationToken;

			private string <bundleName>5__2;

			private CachedAssetBundle <cachedAssetBundle>5__3;

			private int <count>5__4;

			private string <url>5__5;

			private Exception <exception>5__6;

			private float <time>5__7;

			private UniTask.Awaiter <>u__1;

			private object <>7__wrap7;

			private int <>7__wrap8;

			private UnityWebRequest <request>5__10;

			private UniTask<UnityWebRequest>.Awaiter <>u__2;

			private KeyValuePair<string, AssetBundle> <cachedBundlesByUrlPair>5__11;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnLoad>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BundlesConfig config;

			public int group;

			public FeatureConfigBundleLoader <>4__this;

			public CancellationToken cancellationToken;

			private UnityEngine.Object <globalConfig>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<AssetBundle>.Awaiter <>u__2;

			private UniTask<UnityEngine.Object>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnLoadFromCache>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureConfigBundleLoader <>4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private UnityEngine.Object <globalConfig>5__2;

			private UniTask<AssetBundle>.Awaiter <>u__2;

			private UniTask<UnityEngine.Object>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static ILogger _logger;

		private const string _KEY_PREVIOUS_BUNDLES = "previous_bundes";

		private const string _KEY_PREVIOUS_GROUP = "previous_group";

		private Bundle _loadBundleInfo;

		private Bundle _realBundleInfo;

		private AssetBundle _bundle;

		private bool _isLoad;

		private static readonly HashSet<string> CachedStarted;

		private static readonly Dictionary<string, AssetBundle> CachedBundlesByUrl;

		private static readonly Dictionary<string, AssetBundle> CachedBundlesByDistributor;

		public string StartBundleName
		{
			get
			{
				throw null;
			}
		}

		public string BundlePath
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string AddressableBundlesUrl
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsLoadFromCache
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public UniTask OnLoadFromCache(CancellationToken cancellationToken)
		{
			throw null;
		}

		public void ClearCache()
		{
			throw null;
		}

		public UniTask<bool> OnLoad(BundlesConfig config, int group, CancellationToken cancellationToken)
		{
			throw null;
		}

		private static UniTask<AssetBundle> DownloadOrLoadFromCacheBundles(Bundle bundleInfo, CancellationToken cancellationToken)
		{
			throw null;
		}

		private string GetAddressableUrl(string bundleName)
		{
			throw null;
		}

		private bool IsLoad()
		{
			throw null;
		}

		public FeatureConfigBundleLoader()
		{
			throw null;
		}

		static FeatureConfigBundleLoader()
		{
			throw null;
		}
	}
	public class FeatureFastSacrifice : FeatureBase, IFeatureFastSacrifice, IFeature
	{
		private IFeatureCardCollection _featureCardCollection;

		private IFeatureCardLevelUp _featureCardLevelUp;

		private IFeatureSparringPit _featureSparringPit;

		private IFeatureSettings _featureSettings;

		private DataFeatureCardCollection _dataFeatureCardCollection;

		private Dictionary<string, int> _fastSelectedDictionary;

		public IReadOnlyDictionary<string, int> FastSelectedDictionary
		{
			get
			{
				throw null;
			}
		}

		public void ResetFastSelect()
		{
			throw null;
		}

		public void RemoveSelected(string key)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public IReadOnlyList<ICardBase> SelectCards(IDeckCard cardToUpgrade, IEnumerable<ICardBase> selected, IEnumerable<ICardBase> cards, IEnumerable<ICardBase> resources, bool isRealSelection = true)
		{
			throw null;
		}

		private bool IsMaxLevel(IDeckCard cardToUpgrade, List<ICardBase> selectedCards)
		{
			throw null;
		}

		private void RemoveExcess(IDeckCard cardToUpgrade, bool isRealSelection, List<ICardBase> selectedCards)
		{
			throw null;
		}

		private void AddCard(IDeckCard cardToUpgrade, IDeckCard deckCard, bool isRealSelection, ref List<ICardBase> sacrifice)
		{
			throw null;
		}

		private void AddCardToSacrifice(IDeckCard cardToUpgrade, IDeckCard deckCard, bool isRealSelection, ref List<ICardBase> sacrifice)
		{
			throw null;
		}

		private void RemoveCard(IDeckCard deckCard, bool isRealSelection, ref List<ICardBase> sacrifice)
		{
			throw null;
		}

		private void AddResource(IDeckCard cardToUpgrade, IExpCard resource, bool isRealSelection, ref List<ICardBase> sacrifice)
		{
			throw null;
		}

		private bool CanBeSacrificed(IDeckCard targetCard)
		{
			throw null;
		}

		public FeatureFastSacrifice()
		{
			throw null;
		}
	}
	public sealed class FeatureOfferwall : FeatureBase, IFeatureOfferwall, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <Initialize>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public FeatureOfferwall <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Loop>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureOfferwall <>4__this;

			private UniTask.Awaiter <>u__1;

			private UniTask<List<Offerwall>>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Receive>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public List<Offerwall> offerwalls;

			public FeatureOfferwall <>4__this;

			public int delay;

			private float <rate>5__2;

			private UniTask.Awaiter <>u__1;

			private List<Offerwall>.Enumerator <>7__wrap2;

			private UniTask<bool>.Awaiter <>u__2;

			private UniTask<NetworkRequestBase2<NetworkResultOfferwallLoot>>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Request>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<List<Offerwall>> <>t__builder;

			private UniTask<NetworkRequestBase2<NetworkResultOfferwallGet>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Dictionary<string, TJPlacement> _placements;

		private IFeatureMail _featureMail;

		private IFeatureApplication _featureApplication;

		private IFeatureBattle _featureBattle;

		public bool IsConnected
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private List<string> PlacementsId
		{
			get
			{
				throw null;
			}
		}

		private string Key
		{
			get
			{
				throw null;
			}
		}

		private int Exchange
		{
			get
			{
				throw null;
			}
		}

		private string CurrencyId
		{
			get
			{
				throw null;
			}
		}

		public void Initialize()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void Connect()
		{
			throw null;
		}

		private void TapjoyOnOnGetCurrencyBalanceResponse(string currencyName, int balance)
		{
			throw null;
		}

		private void TapjoyOnOnSpendCurrencyResponse(string currencyName, int balance)
		{
			throw null;
		}

		private void TapjoyOnOnAwardCurrencyResponseFailure(string errorMessage)
		{
			throw null;
		}

		private void TapjoyOnOnAwardCurrencyResponse(string currencyName, int balance)
		{
			throw null;
		}

		private void TapjoyOnOnEarnedCurrency(string currencyName, int amount)
		{
			throw null;
		}

		public void Open(string source, string placementId)
		{
			throw null;
		}

		public void Resume()
		{
			throw null;
		}

		public void ShowRewardInfoPopUp()
		{
			throw null;
		}

		private UniTask Receive(List<Offerwall> offerwalls, int delay = 0)
		{
			throw null;
		}

		private void PlacementPurchaseRequest(TJPlacement placement, TJActionRequest request, string productId)
		{
			throw null;
		}

		private void PlacementContentDismiss(TJPlacement placement)
		{
			throw null;
		}

		private void PlacementContentShow(TJPlacement placement)
		{
			throw null;
		}

		private void PlacementContentReady(TJPlacement placement)
		{
			throw null;
		}

		private void PlacementRequestFailure(TJPlacement placement, string error)
		{
			throw null;
		}

		private void PlacementRequestSuccess(TJPlacement placement)
		{
			throw null;
		}

		private void PlacementOnRewardRequest(TJPlacement placement, TJActionRequest request, string itemId, int quantity)
		{
			throw null;
		}

		private void TapjoyOnOnConnectFailed(int code, string message)
		{
			throw null;
		}

		private void TapjoyOnOnConnectSuccess()
		{
			throw null;
		}

		private UniTask<List<Offerwall>> Request()
		{
			throw null;
		}

		private UniTask Loop()
		{
			throw null;
		}

		public FeatureOfferwall()
		{
			throw null;
		}

		private bool <Receive>b__27_0()
		{
			throw null;
		}

		private UniTask <PlacementContentReady>b__31_0(List<Offerwall> offerwalls)
		{
			throw null;
		}

		private UniTask <PlacementRequestSuccess>b__33_0(List<Offerwall> offerwalls)
		{
			throw null;
		}

		private UniTask <TapjoyOnOnConnectSuccess>b__36_0(List<Offerwall> offerwalls)
		{
			throw null;
		}

		private bool <Loop>b__38_0()
		{
			throw null;
		}
	}
	public class FeatureRank : FeatureBase, IFeatureRank, IFeature
	{
		private DataFeatureRank _dataFeatureRank;

		public override void OnInitialized()
		{
			throw null;
		}

		public IReadOnlyList<IRankLock> GetLocks(bool isVisible, int rank, int stage)
		{
			throw null;
		}

		public bool IsLock(ConfigEnums.LockFeature feature, bool isVisible, out IRankLock lockConfig)
		{
			throw null;
		}

		public FeatureRank()
		{
			throw null;
		}
	}
	public class FeatureGods : FeatureBase, IFeatureGods, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <LevelUp>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard dataDeckCard;

			public CancellationToken token;

			private UniTask<DataRequestGodsLevelUp>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDeckCard> m_OnCardChanged;

		private Action m_OnCardsChanged;

		private Action m_OnShardsChanged;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureArena _featureArena;

		private IFeatureDecks _featureDecks;

		private IFeatureGuildWar _featureGuildWar;

		private DataFeatureGods _dataFeatureGods;

		private readonly List<IDeckCard> _cards;

		private readonly List<IDeckCard> _altarsLevelUpReadyList;

		private readonly List<IDeckCard> _godsLevelUpReadyList;

		private const int AltarsTopLevelUpAlertsCount = 1;

		private const int GodsTopLevelUpAlertsCount = 5;

		private const int LevelUpDiffLevelAlert = 10;

		public IReadOnlyList<IDeckCard> Cards
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<IDeckCard> Gods
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<IDeckCard> Altars
		{
			get
			{
				throw null;
			}
		}

		public event Action<IDeckCard> OnCardChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnCardsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnShardsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public int GetUnlockPrice(string cardName)
		{
			throw null;
		}

		public int GetShardCount(string cardName)
		{
			throw null;
		}

		public string GetShardNameText(string cardImage, bool isGod)
		{
			throw null;
		}

		public string GetNotCollectedText(string cardName, string cardImage, bool isGod)
		{
			throw null;
		}

		public IConfigCard GetCardConfigFromShardId(string shardId, bool isGod)
		{
			throw null;
		}

		public UniTask LevelUp(IDeckCard dataDeckCard, CancellationToken token)
		{
			throw null;
		}

		public int GetPromoteStrength(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetPromoteAbilityLevel(IDeckCard deckCard, ConfigEnums.AbilitySlot slot)
		{
			throw null;
		}

		public int GetPromotePrice(ConfigEnums.CardTypes cardType, int rank)
		{
			throw null;
		}

		public int GetPromotePrice(IDeckCard deckCard)
		{
			throw null;
		}

		public bool CheckPromotePrice(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetPromoteReward(IDeckCard deckCard)
		{
			throw null;
		}

		public bool CheckLevelUpPrice(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetLevelUpPrice(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetLevelUpReward(IDeckCard deckCard)
		{
			throw null;
		}

		public void RequestFoundCardChange(ConfigEnums.CardTypes cardType = ConfigEnums.CardTypes.None)
		{
			throw null;
		}

		public void RequestFoundCardChange(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetGodsDeckBuilderAlerts()
		{
			throw null;
		}

		public bool IsLevelUpAlert(IDeckCard deckCard)
		{
			throw null;
		}

		public bool IsLevelUpNotification(IDeckCard deckCard)
		{
			throw null;
		}

		public bool IsPromoteNotification(IDeckCard deckCard)
		{
			throw null;
		}

		public void RefreshLevelUpAlerts()
		{
			throw null;
		}

		private void RefreshLevelUpAlertsList(List<IDeckCard> readyList, IEnumerable<IDeckCard> sourceList, int topAlertsCount)
		{
			throw null;
		}

		private void OnGodsCardChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void OnGodsCardsChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void OnGodsShardsChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void OnGodsGlobalStrengthMultiplyChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void OnResourcesChanged(IEventBase eventBase)
		{
			throw null;
		}

		private IDeckCard RefreshCard(IDataModelCard dataDeckCard)
		{
			throw null;
		}

		public bool CheckAlreadyAttacked()
		{
			throw null;
		}

		public string GetCardSpriteStatic(string cardImage)
		{
			throw null;
		}

		public FeatureGods()
		{
			throw null;
		}

		private bool <CheckAlreadyAttacked>b__57_0(IDeckCard c)
		{
			throw null;
		}
	}
	public class FeatureGodsDecks : FeatureBase, IFeatureGodsDecks, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <CopyDeck>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGodsDecks <>4__this;

			public string sourceDeckId;

			public string targetDeckId;

			public CancellationToken token;

			private UniTask<DataRequestCopyGodsDeck>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CopyGuildWarGodsAttackDeck>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGodsDecks <>4__this;

			public CancellationToken token;

			private int <deckCount>5__2;

			private int <i>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <EquipUnEquipCard>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string deckSid;

			public Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds;

			public List<string> allCardIds;

			public FeatureGodsDecks <>4__this;

			public CancellationToken token;

			private UniTask<GodsDeckEquipUnEquipRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureGods _featureGods;

		private IFeatureDecks _featureDecks;

		public override void OnInitialized()
		{
			throw null;
		}

		public UniTask EquipUnEquipCard(string deckSid, Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds, List<string> allCardIds, CancellationToken token)
		{
			throw null;
		}

		public IDeckCard GetDeckCard(string cardId)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deck)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> GetDeckCards(string deckId)
		{
			throw null;
		}

		public IDeckCard GetDeckAltarCard(string deckId)
		{
			throw null;
		}

		public List<IDeckCard> GetDeckGodsCards(string deckId)
		{
			throw null;
		}

		public BigNumber GetDeckPower(string deckId)
		{
			throw null;
		}

		public bool IsGodsDeck(ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public bool IsGodsDeck(string deckId)
		{
			throw null;
		}

		public bool IsDeckComplete(string deckId)
		{
			throw null;
		}

		public bool CanUnEquipDefendCard(string cardId)
		{
			throw null;
		}

		public UniTask CopyGuildWarGodsAttackDeck(CancellationToken token)
		{
			throw null;
		}

		private UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token)
		{
			throw null;
		}

		public FeatureGodsDecks()
		{
			throw null;
		}
	}
	public class ExternalPaymentService : FeatureBase
	{
		public bool IsAvailable
		{
			get
			{
				throw null;
			}
		}

		public SelectorPaymentServicePopUp ShowSelector(string productId, string offerId, string placement)
		{
			throw null;
		}

		public ExternalPaymentService()
		{
			throw null;
		}
	}
	public static class FeatureIAPUtils
	{
		[StructLayout((LayoutKind)3)]
		private struct <UpdatePaymentStatistics>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IReadOnlyList<NetworkInventoryItem> inventory;

			public IData data;

			public CancellationToken token;

			private UniTask<SetStatisticsValueRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static int GetSumDepoLastDays(IReadOnlyDictionary<int, long> activeDays, List<NetworkInventoryItem> items, int daysCount)
		{
			throw null;
		}

		private static DateTime ActiveDayStart(DateTime activeDate)
		{
			throw null;
		}

		private static DateTime ActiveDayEnd(DateTime activeDay)
		{
			throw null;
		}

		private static DateTime FromServerToLocal(long milliseconds)
		{
			throw null;
		}

		public static int GetActiveDaysFromSincePurchase(IReadOnlyDictionary<int, long> activeDays, List<NetworkInventoryItem> items)
		{
			throw null;
		}

		public static IFormatProvider GetNumberFormatInfoByIsoCurrencyCode(string isoCurrencyCode, SystemLanguage language)
		{
			throw null;
		}

		public static UniTask UpdatePaymentStatistics(IData data, IReadOnlyList<NetworkInventoryItem> inventory, CancellationToken token)
		{
			throw null;
		}

		public static IDataPurchase GetCurrentPurchase(string productId, IInAppProductsConfig inAppProductsConfig)
		{
			throw null;
		}

		public static string GetPlacement()
		{
			throw null;
		}

		private static IFormatProvider GetNumberFormatInfoByCultureInfo(CultureInfo cultureInfo, string isoCurrencyCode)
		{
			throw null;
		}
	}
	public class PriceFormat
	{
		public IFormatProvider FormatProvider
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public void InitCultureInfo(string isoCurrencyCode)
		{
			throw null;
		}

		public bool TryFormatPrice(float price, out string stringValue)
		{
			throw null;
		}

		public bool TryFormatPrice(decimal price, out string stringValue)
		{
			throw null;
		}

		public PriceFormat()
		{
			throw null;
		}
	}
	public sealed class FeatureSentry : FeatureBase, IFeatureSentry, IFeature
	{
		private const string SENTRY_DNS = "https://bb0c8ab88460693d928caa61bda177b2@o4509071602024448.ingest.us.sentry.io/4509072196894720";

		private IFeatureTutorial _featureTutorial;

		private IFeatureGuilds _featureGuild;

		private IFeatureGuildWar _featureGuildWar;

		private IFeatureTimer _featureTimer;

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void Init()
		{
			throw null;
		}

		public void AddShownPopup(string type)
		{
			throw null;
		}

		public void AddShownScreen(IReadOnlyList<ICleanNameProvider> openedWindows)
		{
			throw null;
		}

		public void AddClosedScreen(IReadOnlyList<ICleanNameProvider> openedWindows)
		{
			throw null;
		}

		public ITransactionTracer StartTrace(string stepName)
		{
			throw null;
		}

		public void TrySendError(string message)
		{
			throw null;
		}

		public void SendButtonClick(string buttonName)
		{
			throw null;
		}

		private void ConfigureOpenedWindowsContext(List<string> openedWindows)
		{
			throw null;
		}

		private void InvokeOnLogin(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeOnMissionsChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void ConfigGuildContext()
		{
			throw null;
		}

		private void InvokeOnTimerUpdated()
		{
			throw null;
		}

		private void InvokeOnResourceChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void ToggleSdk(bool enabled)
		{
			throw null;
		}

		private void InitSdk(string dsn)
		{
			throw null;
		}

		public FeatureSentry()
		{
			throw null;
		}

		private void <InvokeOnLogin>b__15_0(Scope scope)
		{
			throw null;
		}

		private void <ConfigGuildContext>b__17_0(Scope scope)
		{
			throw null;
		}
	}
	[Serializable]
	public class OpenedPopup
	{
		public string Type
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public OpenedPopup()
		{
			throw null;
		}
	}
	[Serializable]
	public class OpenedScreens
	{
		public List<string> Screens
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public OpenedScreens()
		{
			throw null;
		}
	}
	[Serializable]
	public class GuildContext
	{
		public string GuildId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public GuildRole Role
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int GuildLevel
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Shard
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public GuildContext()
		{
			throw null;
		}
	}
	[Serializable]
	public class TimersContext
	{
		public Dictionary<TimersType, long> Timers
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public TimersContext()
		{
			throw null;
		}
	}
	[Serializable]
	public class ResourcesContext
	{
		public Dictionary<ConfigEnums.ResourceType, int> Resources
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ResourcesContext()
		{
			throw null;
		}
	}
	[Serializable]
	public class SegmentsContext
	{
		public List<string> Segments
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public SegmentsContext()
		{
			throw null;
		}
	}
	public static class SentryConst
	{
		public const string OpenedPopups = "opened_popups";

		public const string OpenedScreens = "opened_screens";

		public const string Guild = "guild";

		public const string Timers = "timers";

		public const string TracingName = "tracing";

		public const string Segments = "segments";
	}
	public class FeatureTempleRaiding : FeatureBase
	{
		public FeatureTempleRaiding()
		{
			throw null;
		}
	}
	public class FeatureCardTraits : BaseFeatureCardUpgrade, IFeatureCardTraits, IFeature, IFeatureUpdate
	{
		[StructLayout((LayoutKind)3)]
		private struct <TraitLevelUp>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IReadOnlyList<ICardBase> sacrifices;

			public IDeckCard upgradeCard;

			public CancellationToken token;

			private UniTask<DataRequestTraitLevelUp>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDataEventCardTraitify> m_OnCardTraitify;

		private DataFeatureCardEvolve _dataFeatureCardEvolve;

		private DataFeatureCardTraits _dataFeatureCardTraits;

		public event Action<IDataEventCardTraitify> OnCardTraitify
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public bool IsSupportTraits(IConfigCard card)
		{
			throw null;
		}

		public bool IsCanTraits(IDeckCard card)
		{
			throw null;
		}

		public bool IsEnoughResourcesToTrait(IDeckCard card)
		{
			throw null;
		}

		public bool CheckTraitLevelUp(IDeckCard card, int sacrificeCount)
		{
			throw null;
		}

		public UniTask TraitLevelUp(IDeckCard upgradeCard, IReadOnlyList<ICardBase> sacrifices, CancellationToken token)
		{
			throw null;
		}

		public int PriceCoinTraitLevelUp(IDeckCard card)
		{
			throw null;
		}

		public int PriceStarDustTraitLevelUp(IDeckCard card)
		{
			throw null;
		}

		public List<ICardBase> GetAllSacrificeCards(IDeckCard card)
		{
			throw null;
		}

		public int GetSacrificeCountForTraitify(IDeckCard card)
		{
			throw null;
		}

		public int GetSacrificeCardRankForTraitify(IDeckCard card)
		{
			throw null;
		}

		private void InvokeOnCardTraitify(IEventBase eventBase)
		{
			throw null;
		}

		public void OnUpdate(float deltaTime)
		{
			throw null;
		}

		public FeatureCardTraits()
		{
			throw null;
		}
	}
}
namespace BlackDeck.Features
{
	public class FeatureAdInterstitial : FeatureBase, IFeatureAdInterstitial, IFeature
	{
		private static ILogger Logger;

		public const string AdInterstitialPrefix = "ad_interstitial_";

		private IFeatureTutorial _featureTutorial;

		private bool _isBattle;

		private bool _isBattleSkip;

		private string _battlePlace;

		private bool _isAdsSkipEnabled;

		private Action _interstitialCallBackAction;

		private string _currentPlacement;

		public override void OnInitialized()
		{
			throw null;
		}

		public void BattleStart(string partPlace, Action onCallBack)
		{
			throw null;
		}

		public void BattleEnd(string partPlace, bool isWin, Action onCallBack)
		{
			throw null;
		}

		public void BattleSkipStart(string partPlace, Action onCallBack)
		{
			throw null;
		}

		public void BattleSkipEnd(Action onCallBack)
		{
			throw null;
		}

		public void BattleEndClaimLoot(bool isWin, Action onCallBack)
		{
			throw null;
		}

		public void EnableAdsSkip(bool isEnable)
		{
			throw null;
		}

		private bool IsAvailableInterstitial(string place)
		{
			throw null;
		}

		private void ShowInterstitialPlace(string place, Action onCallBack)
		{
			throw null;
		}

		private void OnInterstitialVideoShowed()
		{
			throw null;
		}

		private void OnSkip(Action onCallBack)
		{
			throw null;
		}

		public FeatureAdInterstitial()
		{
			throw null;
		}

		static FeatureAdInterstitial()
		{
			throw null;
		}
	}
	public class FeatureAdRewards : FeatureBase, IFeatureAdRewards, IFeature
	{
		private sealed class <>c__DisplayClass102_0
		{
			public bool isSuccess;

			public bool isComplete;

			public <>c__DisplayClass102_0()
			{
				throw null;
			}

			internal void <ShowVideoAsync>b__0(SourceData _, string _, bool success)
			{
				throw null;
			}

			internal bool <ShowVideoAsync>b__1()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowActivityRewardsTimerVideo>d__95 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public RectTransform rectTransform;

			private bool <isSuccess>5__2;

			private UniTask<DataRequestAdReward>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowBattleCardResurrectVideo>d__97 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public ConfigEnums.GameMode gameMode;

			public RectTransform rectTransform;

			private string <place>5__2;

			private bool <isSuccess>5__3;

			private UniTask<DataRequestAdReward>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowBattlePassAdsVideo>d__114 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public string battlePassId;

			public RectTransform rectTransform;

			public int expCount;

			private bool <isSuccess>5__2;

			private UniTask<DataBattlePassExpPurchaseRequest>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private UniTask<DataRequestAdReward>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowBattleRewardVideo>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IConfigAdRewardsBattleRewardLoot loot;

			public FeatureAdRewards <>4__this;

			public SourceData source;

			public RectTransform rectTransform;

			private string <place>5__2;

			private bool <isSuccess>5__3;

			private UniTask<DataRequestAdRewardBattleRewardShowed>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowEliteFreeChipTimerVideo>d__92 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public RectTransform rectTransform;

			private bool <isSuccess>5__2;

			private UniTask<DataRequestAdReward>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowLuckyBoardVideo>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public RectTransform rectTransform;

			private bool <isSuccess>5__2;

			private UniTask<DataRequestAdReward>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowShopItemVideo>d__96 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public string packId;

			public RectTransform rectTransform;

			private bool <isSuccess>5__2;

			private UniTask<DataRequestAdReward>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowSparringPitTimerVideo>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public int slotIndex;

			public RectTransform rectTransform;

			private bool <isSuccess>5__2;

			private UniTask<DataRequestAdReward>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowTempleRaidingVideo>d__91 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public RectTransform rectTransform;

			private bool <isSuccess>5__2;

			private UniTask<DataRequestAdReward>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowTowerStaminaTimerVideo>d__94 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public RectTransform rectTransform;

			private bool <isSuccess>5__2;

			private UniTask<DataRequestAdReward>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowVideoAsync>d__101 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public string place;

			public FeatureAdRewards <>4__this;

			public RectTransform rectTransform;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowVideoAsync>d__102 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureAdRewards <>4__this;

			public string place;

			public RectTransform rectTransform;

			public SourceData source;

			private <>c__DisplayClass102_0 <>8__1;

			private DateTime <startTime>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static ILogger Logger;

		private bool _isStamina;

		private IFeatureTimer _featureTimer;

		private IFeatureTutorial _featureTutorial;

		private IFeaturePreBattleWindows _featurePreBattleWindows;

		private IFeatureSparringPit _featureSparringPit;

		private DataFeatureRank _dataFeatureRank;

		private Action<IReadOnlyList<IDataModelItem>, IReadOnlyList<IDataModelItem>> m_OnBattleRewardShowed;

		private Action<int> m_OnNotEnoughShowed;

		private Action m_OnSummonShowed;

		private Action<bool> m_OnAdVideoAfterShowed;

		private const string AdRewardedPrefix = "ad_rewarded_";

		private string PlaceResultSummon;

		private string PlaceStaminaRefill;

		private string PlaceArenaStaminaRefill;

		private string PlaceClaimQuestLoot;

		private string PlaceNotEnoughResources;

		private string PlaceRedeal;

		private string PlaceTempleRaiding;

		private string PlaceEliteFreeChipTimer;

		private string PlaceSparringPitTimer;

		private string PlaceTreasureTowerTimer;

		private string PlaceActivityRewardsTimer;

		private string PlaceBattleResurrectCard;

		private string PlaceLuckyBoard;

		private string PlaceBattlePass;

		private string PlaceCampaignReviveCard;

		private const string NotEnoughResourcesCategory = "NotEnoughResourcesDefault";

		private bool _isAdsSkipEnabled;

		private UniTask _adRewardSummonShowedTask;

		private string PlaceSummon
		{
			get
			{
				throw null;
			}
		}

		public event Action<IReadOnlyList<IDataModelItem>, IReadOnlyList<IDataModelItem>> OnBattleRewardShowed
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<int> OnNotEnoughShowed
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnSummonShowed
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<bool> OnAdVideoAfterShowed
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void InvokeOnStageWinShowed(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeOnNotEnoughShowed(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeOnSummonShowed()
		{
			throw null;
		}

		public string GetSummonPlace(bool isResultSummon)
		{
			throw null;
		}

		public string GetClaimQuestLootPlacement()
		{
			throw null;
		}

		public string GetBattleRewardPlace(string place, bool isWin)
		{
			throw null;
		}

		public string GetEliteFreeChipPlace()
		{
			throw null;
		}

		public string GetSparringPitPlace()
		{
			throw null;
		}

		public string GetTreasureTowerPlace()
		{
			throw null;
		}

		public string GetActivityRewardsPlace()
		{
			throw null;
		}

		public string GetBattleResurrectPlace()
		{
			throw null;
		}

		public string GetLuckyBoardPlace()
		{
			throw null;
		}

		public string GetBattlePassPlace()
		{
			throw null;
		}

		public string GetCampaignReviveCardPlace()
		{
			throw null;
		}

		public string GetPlaceNotEnoughResources()
		{
			throw null;
		}

		public bool IsBattleRewardVideo(string partPlace, bool isWin)
		{
			throw null;
		}

		private IReadOnlyList<IConfigAdRewardsBattleRewardLoot> FindBattleRewardPlaceCategory(string place)
		{
			throw null;
		}

		public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoot(string place, bool isWin)
		{
			throw null;
		}

		public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetNotEnoughResourcesReward()
		{
			throw null;
		}

		public IDataModelItem GetBattleReward(IConfigAdRewardsBattleRewardLoot loot, int seed)
		{
			throw null;
		}

		public bool IsNotEnoughVideo(bool isStamina)
		{
			throw null;
		}

		public bool IsQuestVideo()
		{
			throw null;
		}

		public bool IsLuckyBoardVideoAvailable()
		{
			throw null;
		}

		public bool IsEliteFreeChipTimerVideoAvailable()
		{
			throw null;
		}

		public bool IsSparringPitTimerVideoAvailable()
		{
			throw null;
		}

		public bool IsTowerStaminaTimerVideoAvailable()
		{
			throw null;
		}

		public bool IsActivityRewardsTimerVideoAvailable()
		{
			throw null;
		}

		public bool IsShopItemVideoAvailable(string packId)
		{
			throw null;
		}

		public bool IsTempleRaidingVideoAvailable()
		{
			throw null;
		}

		public int GetTempleRaidingVideoCount()
		{
			throw null;
		}

		public int GetEliteFreeChipTimerVideoCount()
		{
			throw null;
		}

		public int GetSparringPitTimerVideoCount()
		{
			throw null;
		}

		public int GetTowerStaminaTimerVideoCount()
		{
			throw null;
		}

		public int GetActivityRewardsTimerVideoCount()
		{
			throw null;
		}

		public int GetNotEnoughVideoCount(bool isStamina)
		{
			throw null;
		}

		public int GetShopItemVideoCount(string packId)
		{
			throw null;
		}

		public TimeSpan GetShopItemVideoNextIn(string packId)
		{
			throw null;
		}

		public int GetBattleCardResurrectVideoCount(ConfigEnums.GameMode gameMode)
		{
			throw null;
		}

		public TimeSpan GetEliteFreeChipTimerReward()
		{
			throw null;
		}

		public TimeSpan GetSparringPitTimerReward()
		{
			throw null;
		}

		public TimeSpan GetTowerStaminaTimerReward()
		{
			throw null;
		}

		public bool IsSummonVideo(out bool isAvailable, bool isResultSummon)
		{
			throw null;
		}

		public bool IsNotEnoughResourcesVideo(out bool isAvailable)
		{
			throw null;
		}

		public UniTask<bool> ShowBattleRewardVideo(RectTransform rectTransform, IConfigAdRewardsBattleRewardLoot loot, SourceData source)
		{
			throw null;
		}

		public void SkipBattleRewardVideo(SourceData source, IConfigAdRewardsBattleRewardLoot loot)
		{
			throw null;
		}

		public void ShowNotEnoughVideo(RectTransform rectTransform, bool isStamina)
		{
			throw null;
		}

		public int GetNotEnoughRefillAmount(bool isStamina)
		{
			throw null;
		}

		public void ShowQuestVideo(RectTransform rectTransform, string missionId)
		{
			throw null;
		}

		public UniTask<bool> ShowLuckyBoardVideo(RectTransform rectTransform)
		{
			throw null;
		}

		public UniTask<bool> ShowTempleRaidingVideo(RectTransform rectTransform)
		{
			throw null;
		}

		public UniTask<bool> ShowEliteFreeChipTimerVideo(RectTransform rectTransform)
		{
			throw null;
		}

		public UniTask<bool> ShowSparringPitTimerVideo(int slotIndex, RectTransform rectTransform)
		{
			throw null;
		}

		public UniTask<bool> ShowTowerStaminaTimerVideo(RectTransform rectTransform)
		{
			throw null;
		}

		public UniTask<bool> ShowActivityRewardsTimerVideo(RectTransform rectTransform)
		{
			throw null;
		}

		public UniTask<bool> ShowShopItemVideo(string packId, RectTransform rectTransform)
		{
			throw null;
		}

		public UniTask<bool> ShowBattleCardResurrectVideo(ConfigEnums.GameMode gameMode, RectTransform rectTransform)
		{
			throw null;
		}

		public void ShowSummonVideo(RectTransform rectTransform, bool isResultSummon)
		{
			throw null;
		}

		public void EnableAdsSkip(bool isEnable)
		{
			throw null;
		}

		private bool IsAvailableVideo(string place)
		{
			throw null;
		}

		private UniTask<bool> ShowVideoAsync(RectTransform rectTransform, string place)
		{
			throw null;
		}

		private UniTask<bool> ShowVideoAsync(RectTransform rectTransform, SourceData source, string place)
		{
			throw null;
		}

		private void ShowVideo(RectTransform rectTransform, SourceData source, string place, Action<SourceData, string, bool> onCloseCallback)
		{
			throw null;
		}

		private void OnNotEnoughVideoShowed(SourceData source, string place, bool isShowed)
		{
			throw null;
		}

		private void OnSummonVideoShowed(SourceData source, string place, bool isShowed)
		{
			throw null;
		}

		private void OnAdVideoShowed(SourceData source, string place, bool isShowed)
		{
			throw null;
		}

		public bool IsRedealBattleCardsVideo(ConfigEnums.GameMode gameMode)
		{
			throw null;
		}

		public void ShowRedealBattleCardsVideo(ConfigEnums.GameMode gameMode, RectTransform rectTransform)
		{
			throw null;
		}

		public string GetRedealPlace(ConfigEnums.GameMode gameMode)
		{
			throw null;
		}

		public bool IsAdTicketLock()
		{
			throw null;
		}

		public bool IsAdTicketAvailable()
		{
			throw null;
		}

		public bool IsBattlePassVideoAvailable(string eventId)
		{
			throw null;
		}

		public TimeSpan GetNextBattlePassVideo(string eventId)
		{
			throw null;
		}

		public UniTask<bool> ShowBattlePassAdsVideo(RectTransform rectTransform, string battlePassId, int expCount)
		{
			throw null;
		}

		private int GetAdTicketCount()
		{
			throw null;
		}

		private bool IsAdRewardAvailable(string place)
		{
			throw null;
		}

		private int GetAvailableVideoCount(string place)
		{
			throw null;
		}

		private TimeSpan GetTempleRaidingVideoCooldown()
		{
			throw null;
		}

		public TimeSpan GetTimerReward(string place)
		{
			throw null;
		}

		private bool IsAdBlockDataStatistic()
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendActivityRewardsTimerRequest(bool isSkipTicket)
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendTowerStaminaTimerRequest(bool isSkipTicket)
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendSparringPitTimerRequest(int slotIndex, bool isSkipTicket)
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendEliteFreeChipTimerRequest(bool isSkipTicket)
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendLuckyBoardRequest(bool isSkipTicket)
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendShopItemRequest(string packId, bool isSkipTicket)
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendBattleCardResurrectRequest(string place, bool isSkipTicket)
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendBattlePassRequest()
		{
			throw null;
		}

		private UniTask<DataRequestAdReward> SendTempleRaidingRequest(bool isSkipTicket)
		{
			throw null;
		}

		private string GetBattlePlace(ConfigEnums.GameMode gameMode, string place)
		{
			throw null;
		}

		public FeatureAdRewards()
		{
			throw null;
		}

		static FeatureAdRewards()
		{
			throw null;
		}
	}
	public class FeatureApplication : FeatureBase, IFeatureApplication, IFeature, IFeatureOnApplicationPause2, IFeatureOnApplicationResume
	{
		[StructLayout((LayoutKind)3)]
		private struct <ChangeServerAsync>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureApplication <>4__this;

			public CancellationToken token;

			private BackendType <newBackendType>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnApplicationResume>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureApplication <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryShowRateUs>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private CancellationToken <token>5__2;

			private ReviewManager <reviewManager>5__3;

			private PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> <requestFlowOperation>5__4;

			private UniTask.Awaiter <>u__1;

			private UniTask<DataRequestSetRateUsStatus>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnReady;

		private Action m_OnFocus;

		private Action m_OnIsBetaAvailableChanged;

		public static string BuildHash;

		private Coroutine _loadingProcess;

		public ConfigEnums.GameMode GameMode
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsFatalError
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsReady
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool OpenDefeatHelpDialog
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsBetaAvailable
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsPurchasesAvailable
		{
			get
			{
				throw null;
			}
		}

		string IFeatureApplication.BuildHash
		{
			get
			{
				throw null;
			}
		}

		public event Action OnReady
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnFocus
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnIsBetaAvailableChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void Reconnect()
		{
			throw null;
		}

		public UniTask TryShowRateUs()
		{
			throw null;
		}

		public void OpenLink(string link)
		{
			throw null;
		}

		public string GetBuildInfoString()
		{
			throw null;
		}

		public bool IsValidBundles()
		{
			throw null;
		}

		public void LoadingCompleted()
		{
			throw null;
		}

		public void SaveStatistics()
		{
			throw null;
		}

		public void ChangeServer()
		{
			throw null;
		}

		public void SetIsBetaAvailable(bool isBetaAvailable)
		{
			throw null;
		}

		private UniTask ChangeServerAsync(CancellationToken token)
		{
			throw null;
		}

		private static void OnTimeCheatChecked(TimeCheatingDetector.CheckResult checkResult, TimeCheatingDetector.ErrorKind errorKind, string log)
		{
			throw null;
		}

		private static void OnSpeedCheatDetected()
		{
			throw null;
		}

		private static void OnInjectionCheatDetected(string reason)
		{
			throw null;
		}

		private static void OnObscuredTypeCheatDetected()
		{
			throw null;
		}

		private static void OnHashGenerated(HashGeneratorResult result)
		{
			throw null;
		}

		private void OnTutorialStageStart(IFeatureTutorialStage stage)
		{
			throw null;
		}

		public void OnApplicationPause()
		{
			throw null;
		}

		public UniTask OnApplicationResume()
		{
			throw null;
		}

		private void OnNetworkEvent(NetworkEventType eventType, IError error)
		{
			throw null;
		}

		private void OnDataRequestError(IEventBase eventBase)
		{
			throw null;
		}

		public FeatureApplication()
		{
			throw null;
		}
	}
	public class FeatureDownloadManager : FeatureBase, IFeatureDownloadManager, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <DownloadCompleteGroup>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDownloadManager <>4__this;

			public string tag;

			public CancellationToken token;

			private (IReadOnlyList<AssetReferenceT<SpriteAtlas>>, AssetReferenceT<TMP_SpriteAsset>, AssetReferenceT<TMP_FontAsset>) <references>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ProcessQueue>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDownloadManager <>4__this;

			public CancellationToken token;

			private int <priority>5__2;

			private string <tag>5__3;

			private UniTask.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartDownload>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDownloadManager <>4__this;

			public CancellationToken token;

			private string <language>5__2;

			private IReadOnlyList<string> <dynamicTags>5__3;

			private HashSet<string>.Enumerator <>7__wrap3;

			private string <tag>5__5;

			private UniTask.Awaiter <>u__1;

			private IEnumerator<string> <>7__wrap5;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryDownloadWithRetries>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public string tag;

			public FeatureDownloadManager <>4__this;

			public CancellationToken token;

			private int <maxRetries>5__2;

			private int <attempt>5__3;

			private AsyncOperationHandle <handle>5__4;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WaitForDownloadGroup>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDownloadManager <>4__this;

			public string tag;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly SortedDictionary<int, Queue<string>> _queue;

		private readonly HashSet<string> _inProgress;

		private readonly List<AsyncOperationHandle> _asyncOperationHandles;

		private HashSet<string> _tags;

		private Dictionary<string, string> _addressToLabels;

		private IFeatureConfigBundleLoader _featureConfigBundleLoader;

		private IConfigDownloadManager _downloadManagerConfig;

		private IConfig _config;

		private ILocalization _localization;

		private bool _isDontWait;

		private const string LocalTag = "LocalGraphics";

		private const string SaveTimeKey = "SaveTime_";

		private Action<string> m_OnDownloadComplete;

		public event Action<string> OnDownloadComplete
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public UniTask StartDownload(CancellationToken token)
		{
			throw null;
		}

		public void BoostPriority(string tag)
		{
			throw null;
		}

		private void InitAddressToLabels()
		{
			throw null;
		}

		public string GetTag(string spriteName)
		{
			throw null;
		}

		public bool IsDownloadGroup(string tag)
		{
			throw null;
		}

		private bool IsNeedClear(string tag)
		{
			throw null;
		}

		private void Enqueue(string tag, int? priority = null)
		{
			throw null;
		}

		private UniTask ProcessQueue(CancellationToken token)
		{
			throw null;
		}

		private UniTask<bool> TryDownloadWithRetries(string tag, CancellationToken token)
		{
			throw null;
		}

		private UniTask DownloadCompleteGroup(string tag, CancellationToken token)
		{
			throw null;
		}

		private UniTask WaitForDownloadGroup(string tag, CancellationToken token)
		{
			throw null;
		}

		private void EditWebRequestURL(UnityWebRequest request)
		{
			throw null;
		}

		public FeatureDownloadManager()
		{
			throw null;
		}
	}
	public sealed class FeatureLoading : FeatureBase, IFeatureLoading, IFeature, ILoading
	{
		[StructLayout((LayoutKind)3)]
		private struct <CopyFromPlayFab>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkContext playFabContext;

			public NetworkContext nakamaContext;

			public CancellationToken cancellationToken;

			private NetworkRequestBase2<NetworkResultEmpty> <avatarSyncRequest>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultProfileGet>>.Awaiter <>u__1;

			private UniTask<NetworkRequestBase2<NetworkResultProfileSync>>.Awaiter <>u__2;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Loading>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading <>4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <PartialLoad>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading <>4__this;

			public Dictionary<string, string> remoteData;

			public CancellationToken token;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <PartialLoadProfile>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public Dictionary<string, string> partialRemoteData;

			public CancellationToken token;

			private UniTask<PartialLoadProfileRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const string KeyBundles = "Bundles";

		public const string KeyAbGroup = "ABGroup";

		public const string KeyData = "Data";

		public const string KeySettings = "Settings";

		public const string KeyGuids = "Guilds";

		public const string KeyDecks = "Decks";

		public const string KeyIsCreated = "LoginResult";

		public const string KeyIsMissionTrigger = "MissionTrigger";

		public const string InAppProductsConfig = "InAppProductsConfig";

		public const string LoadBalancerSession = "LoadBalancerSession";

		private static readonly ILogger Logger;

		private readonly Dictionary<string, object> _data;

		private readonly List<FeatureLoadingTask> _tasks;

		public static bool IsAlreadyStarted;

		private CancellationTokenSource _cancellationTokenSourceLoad;

		public bool IsProvideLocalData
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsLoadingComplete
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<ILoadingTask> Tasks
		{
			get
			{
				throw null;
			}
		}

		public bool TaskComplete(string id)
		{
			throw null;
		}

		public void SetData(string key, object data)
		{
			throw null;
		}

		public bool HasData(string key)
		{
			throw null;
		}

		public T GetData<T>(string key)
		{
			throw null;
		}

		public void Banned()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void Loading()
		{
			throw null;
		}

		public UniTask Loading(CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask PartialLoad(Dictionary<string, string> remoteData, CancellationToken token)
		{
			throw null;
		}

		private static (Dictionary<string, Collection>, string) ParseFromRemote(IEnumerable<string> collectionsIds, Dictionary<string, string> remoteData)
		{
			throw null;
		}

		public UniTask CopyFromPlayFab(NetworkContext playFabContext, NetworkContext nakamaContext, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<bool> PartialLoadProfile(Dictionary<string, string> partialRemoteData, CancellationToken token)
		{
			throw null;
		}

		public FeatureLoading()
		{
			throw null;
		}

		static FeatureLoading()
		{
			throw null;
		}

		private UniTask <Loading>b__33_0(FeatureLoadingTask task)
		{
			throw null;
		}
	}
	public abstract class FeatureLoadingTask : ILoadingTask
	{
		private sealed class <>c__DisplayClass31_0
		{
			public FeatureLoadingTask <>4__this;

			public FeatureLoading loading;

			public <>c__DisplayClass31_0()
			{
				throw null;
			}

			internal bool <TryExecute>b__0()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryExecute>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoadingTask <>4__this;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			private <>c__DisplayClass31_0 <>8__1;

			private float <time>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly ILogger Logger;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public float TimeStart
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool Executed
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool Complete
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Exception Exception
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float DurationWait
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float DurationExecute
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		protected FeatureLoadingTask(string id)
		{
			throw null;
		}

		protected virtual bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask TryExecute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}

		static FeatureLoadingTask()
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskArenaInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskArenaInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskBanned : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		public FeatureLoadingTaskBanned()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskBattlepassInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskBattlepassInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskCampaignInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskCampaignInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskConfigsInfo : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			public FeatureLoadingTaskConfigsInfo <>4__this;

			private NetworkRequestBase2<NetworkResultConfigsGetStartup> <syncRequest>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultConfigsGetStartup>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskConfigsInfo()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		private static bool HasCurrentVersion(Version version, IReadOnlyList<VersionConfig> versions)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskConfigsLoad : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskConfigsLoad()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskConfigsLoadCached : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskConfigsLoadCached()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskConfigsPostprocess : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskConfigsPostprocess()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskConfigsProtoLoad : FeatureLoadingTask
	{
		private sealed class <>c__DisplayClass6_0
		{
			public FeatureLoadingTaskConfigsProtoLoad <>4__this;

			public NetworkConfigInfo networkInfo;

			public EntityPack entityPack;

			public <>c__DisplayClass6_0()
			{
				throw null;
			}

			internal void <LoadFromServer>b__0()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			public FeatureLoadingTaskConfigsProtoLoad <>4__this;

			private NetworkRequestBase2<NetworkResultCdnConfig> <request>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultCdnConfig>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadConfig>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ICollection<NetworkConfigInfo> networkConfigInfos;

			public FeatureLoadingTaskConfigsProtoLoad <>4__this;

			public CancellationToken cancellationToken;

			private EntityPack <rootEntityPack>5__2;

			private IUniTaskAsyncEnumerator<Cysharp.Threading.Tasks.WhenEachResult<EntityPack>> <>7__wrap2;

			private object <>7__wrap3;

			private int <>7__wrap4;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadFromCache>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<EntityPack> <>t__builder;

			public FeatureLoadingTaskConfigsProtoLoad <>4__this;

			public NetworkConfigInfo networkInfo;

			private SwitchToMainThreadAwaitable.Awaiter <>u__1;

			private UniTask<EntityPack>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadFromServer>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<EntityPack> <>t__builder;

			public FeatureLoadingTaskConfigsProtoLoad <>4__this;

			public NetworkConfigInfo networkInfo;

			private <>c__DisplayClass6_0 <>8__1;

			private UnityWebRequest <request>5__2;

			private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter <>u__1;

			private MemoryStream <stream>5__3;

			private SwitchToThreadPoolAwaitable.Awaiter <>u__2;

			private SwitchToMainThreadAwaitable.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private ConfigCache _configCache;

		public FeatureLoadingTaskConfigsProtoLoad()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask LoadConfig(ICollection<NetworkConfigInfo> networkConfigInfos, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask<EntityPack> LoadFromCache(NetworkConfigInfo networkInfo)
		{
			throw null;
		}

		private UniTask<EntityPack> LoadFromServer(NetworkConfigInfo networkInfo)
		{
			throw null;
		}

		private void SavePackToCache(EntityPack entityPack, NetworkConfigInfo networkInfo)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskDataLoad : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskDataLoad()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskDataLoadCached : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskDataLoadCached()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskDataOnLogin : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask<DataRequestOnLogin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskDataOnLogin()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskDataRequest : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoadingTaskDataRequest <>4__this;

			public CancellationToken cancellationToken;

			public FeatureLoading loading;

			private bool <useCompression>5__2;

			private IReadOnlyDictionary<string, string> <local>5__3;

			private Dictionary<string, bool> <send>5__4;

			private IGameRandom <random>5__5;

			private IGameTime <time>5__6;

			private UniTask.Awaiter <>u__1;

			private UniTask<NetworkRequestBase2<NetworkResultProfileGet>>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private bool IsCopyToStage
		{
			get
			{
				throw null;
			}
		}

		public FeatureLoadingTaskDataRequest()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskDataUpdate : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			private UniTask<UpdateProfileRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private UniTask<bool>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskDataUpdate()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskDataValidate : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			private UniTask<ValidateProfileRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		public FeatureLoadingTaskDataValidate()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskDecksInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskDecksInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskGuildInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskGuildInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskIAPInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskIAPInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskInventoryCheck : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private IFeatureIAP <featureIAP>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskInventoryCheck()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskLoadBalancerSession : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			public FeatureLoading loading;

			private UniTask<LoadBalancerSession>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskLoadBalancerSession()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskLogin : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			private UniTask<NetworkResultLogin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		public FeatureLoadingTaskLogin()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskLoginInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskLoginInitialize()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskMailInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskMailInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskNetworkSetup : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskNetworkSetup()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskOfferwallInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskOfferwallInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskPlayerInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskPlayerInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskPoolInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskPoolInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskPoolInstantiate : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskPoolInstantiate()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskPossibleLootInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskPossibleLootInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskRemoteConfigs : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		public FeatureLoadingTaskRemoteConfigs()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskRemoteConfigsLetters : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <CheckSayKitMailConfigLoading>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoadingTaskRemoteConfigsLetters <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoadingTaskRemoteConfigsLetters <>4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskRemoteConfigsLetters()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask CheckSayKitMailConfigLoading(CancellationToken token)
		{
			throw null;
		}

		private DataModelLetter CreateSayKitDataModelLetter()
		{
			throw null;
		}

		private LetterPopUp ShowLetter(IDataModelLetter letter)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskRemoteConfigsMigrate : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLoading loading;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		public FeatureLoadingTaskRemoteConfigsMigrate()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskSentryInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		public FeatureLoadingTaskSentryInitialize()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskStartLoadingRemoteAssets : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskStartLoadingRemoteAssets()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskSubscribe : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskSubscribe()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskSupportInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskSupportInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskTMPInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskTMPInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskTowerInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskTowerInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskTowerSetup : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskTowerSetup()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskTutorialInitialize : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskTutorialInitialize()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public sealed class FeatureLoadingTaskUpdateRemoteNotifications : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		public FeatureLoadingTaskUpdateRemoteNotifications()
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class FeatureLoadingTaskXpBoost : FeatureLoadingTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public FeatureLoadingTaskXpBoost()
		{
			throw null;
		}

		protected override bool CanExecute(FeatureLoading loading)
		{
			throw null;
		}

		protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public class VersionException : Exception
	{
		public VersionException(string message)
		{
			throw null;
		}
	}
	public class FeatureArena : FeatureBase, IFeatureArena, IFeature
	{
		private class SendGroup
		{
			public List<string> Ids;

			public List<bool> ExсludeCardsAttack;

			public List<bool> ExсludeCardsDefend;

			public SendGroup()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClaimLeagueReward>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<LeagueReward> <>t__builder;

			public FeatureArena <>4__this;

			public DataTypes.Leagues league;

			public bool isAutoClaim;

			public CancellationToken token;

			private DataRequestArenaClaimReward <claimRewardRequest>5__2;

			private UniTask<DataRequestArenaClaimReward>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClaimMissionsRewards>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public FeatureArena <>4__this;

			public CancellationToken token;

			private DataRequestArenaMissionsRewardsClaim <request>5__2;

			private UniTask<DataRequestArenaMissionsRewardsClaim>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClearNewDefenseLogCount>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureArena <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestArenaClearNewDefense>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetPlayerInfo>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public (IEnumerable<IDataModelArenaPlayer>, bool, bool)[] players;

			public CancellationToken token;

			private List<SendGroup> <groups>5__2;

			private int <i>5__3;

			private SendGroup <sendGroup>5__4;

			private UniTask<NetworkRequestBase2<NetworkResultArenaInfo>>.Awaiter <>u__1;

			private UniTask<DataRequestArenaInfo>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Init>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureArena <>4__this;

			public CancellationToken token;

			private IDataModelTimers <timers>5__2;

			private IDataModelArena <arena>5__3;

			private IDataModelArenaInfo <arenaInfo>5__4;

			private DataRequestArenaBattleComplete <request>5__5;

			private DataRequestArenaGameLoaded <requestArenaGameLoaded>5__6;

			private UniTask<DataRequestArenaBattleComplete>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private UniTask<DataRequestArenaGameLoaded>.Awaiter <>u__3;

			private UniTask.Awaiter <>u__4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Initialize>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureArena <>4__this;

			public CancellationToken token;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnBattleBegan>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureArena <>4__this;

			public CancellationToken token;

			private DataRequestArenaBattleBegan <request>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private UniTask<DataRequestArenaBattleBegan>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnBattleComplete>d__66 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureArena <>4__this;

			public bool isWin;

			public bool haveDeadCards;

			public int foilCards;

			public CancellationToken token;

			public bool isEnemyFirst;

			public bool isLeave;

			private int <cupsDelta>5__2;

			private DataRequestArenaBattleComplete <request>5__3;

			private ArenaVictoryDefeatWindow <victoryWindow>5__4;

			private string <arenaListId>5__5;

			private UniTask<DataRequestArenaBattleComplete>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private UniTask<bool>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnEnemyPressLeaders>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureArena <>4__this;

			public IDataModelArenaPlayer arenaPlayer;

			public NetworkGuildInfo guildInfo;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnEnemyPressLog>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureArena <>4__this;

			public IDataModelArenaPlayer arenaPlayer;

			public NetworkGuildInfo guildInfo;

			public bool attackDeck;

			public IDataModelArenaLog log;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnPlayerRankChanged>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public FeatureArena <>4__this;

			public int rank;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RefreshArena>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureArena <>4__this;

			public DataRequestArenaBattleComplete requestArenaBattle;

			public bool autoRefresh;

			public bool refreshEnemies;

			public CancellationToken token;

			public string refreshType;

			private bool <showPreloader>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RefreshArenaWithBotPreset>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureArena <>4__this;

			public DataRequestArenaBattleComplete requestArenaBattle;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultArenaRefresh>>.Awaiter <>u__1;

			private UniTask<DataRequestArenaRefreshBotPreset>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RefreshArenaWithEnemy>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureArena <>4__this;

			public bool refreshEnemy;

			public DataRequestArenaBattleComplete requestArenaBattle;

			public CancellationToken token;

			public bool autoRefresh;

			private UniTask<NetworkRequestBase2<NetworkResultArenaRefresh>>.Awaiter <>u__1;

			private UniTask<DataRequestArenaRefresh>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RefreshEnemies>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureArena <>4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RefreshProfileEnemies>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RequestCheckArenaDefense>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureArena <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestArenaCheckDefense>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowArenaWindow>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IBaseWindow> <>t__builder;

			public FeatureArena <>4__this;

			public int beginTab;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<bool> m_OnArenaChanged;

		private IFeatureApplication _featureApplication;

		private IFeatureTimer _featureTimer;

		private IFeaturePreBattleWindows _featurePreBattleWindows;

		private IFeatureBattle _featureBattle;

		private IFeatureMissions _featureMissions;

		private IFeatureAdInterstitial _featureAdInterstitial;

		private IFeatureGuilds _featureGuilds;

		private IFeaturePossibleLoot _featurePossibleLoot;

		private IFeatureGuildWar _featureGuildWar;

		private DataFeatureArena _dataFeatureArena;

		private DataFeatureRank _dataFeatureRank;

		private bool _waitAdInterstitial;

		private DataTypes.Leagues _oldLeague;

		private float _lastRefreshTime;

		public IDataModelArenaPlayer Player
		{
			get
			{
				throw null;
			}
		}

		public IDataModelArenaPlayer EnemySelected
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int NewDefenceLogCount
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsPresetBattlesCompleted
		{
			get
			{
				throw null;
			}
		}

		public IFeatureArena.InitStatus InitializeStatus
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsPaidRefresh
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.Leagues NewLeague
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public event Action<bool> OnArenaChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public UniTask<IBaseWindow> ShowArenaWindow(int beginTab = 0)
		{
			throw null;
		}

		private void OnPlayerRankChanged(int rank)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelArenaPlayer> GetEnemies(Func<IDataModelArenaPlayer, bool> predicate = null)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelArenaPlayer> GetLeaderboards(Func<IDataModelArenaPlayer, bool> predicate = null)
		{
			throw null;
		}

		public bool EqualsLeaderboards(IReadOnlyList<IDataModelArenaPlayer> leaderboards1, IReadOnlyList<IDataModelArenaPlayer> leaderboards2)
		{
			throw null;
		}

		public NetworkGuildInfo GetGuildInfo(string playerId)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelArenaLog> GetLogs(Func<IDataModelArenaLog, bool> predicate = null)
		{
			throw null;
		}

		public DateTime GetTimeRanking()
		{
			throw null;
		}

		private static bool IsValidEnemies(IDataModelArena arena, IDataModelArenaInfo arenaInfo)
		{
			throw null;
		}

		public UniTask<bool> Initialize(CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> RequestCheckArenaDefense(CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> RefreshEnemies(CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask<bool> RefreshArena(bool autoRefresh, bool refreshEnemies, DataRequestArenaBattleComplete requestArenaBattle, string refreshType, CancellationToken token)
		{
			throw null;
		}

		private UniTask RefreshProfileEnemies(CancellationToken token)
		{
			throw null;
		}

		private UniTask<bool> RefreshArenaWithEnemy(bool autoRefresh, bool refreshEnemy, DataRequestArenaBattleComplete requestArenaBattle, CancellationToken token)
		{
			throw null;
		}

		private UniTask<bool> RefreshArenaWithBotPreset(DataRequestArenaBattleComplete requestArenaBattle, CancellationToken token)
		{
			throw null;
		}

		private static void AddPlayerIdToGroups(ICollection<SendGroup> groups, string id, bool excludeCardsAttack, bool excludeCardsDefend)
		{
			throw null;
		}

		private static UniTask GetPlayerInfo((IEnumerable<IDataModelArenaPlayer>, bool, bool)[] players, CancellationToken token)
		{
			throw null;
		}

		public bool IsWin(IDataModelArenaPlayer enemy)
		{
			throw null;
		}

		public int GetScore(bool isWin, int playerRating, int enemyRating, DataTypes.Leagues league)
		{
			throw null;
		}

		public void OnEnemyPressBattle(IDataModelArenaPlayer arenaPlayer)
		{
			throw null;
		}

		public UniTask OnEnemyPressLeaders(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, CancellationToken token)
		{
			throw null;
		}

		public UniTask OnEnemyPressLog(IDataModelArenaPlayer arenaPlayer, bool attackDeck, IDataModelArenaLog log, NetworkGuildInfo guildInfo, CancellationToken token)
		{
			throw null;
		}

		public UniTask OnBattleBegan(CancellationToken token)
		{
			throw null;
		}

		public UniTask OnBattleComplete(bool isWin, bool isLeave, bool haveDeadCards, int foilCards, bool isEnemyFirst, CancellationToken token)
		{
			throw null;
		}

		public int GetUnclaimedLeagueRewardsCount()
		{
			throw null;
		}

		public bool IsUnclaimedLeagueRewards()
		{
			throw null;
		}

		public bool IsLeagueRewardUnclaimed(DataTypes.Leagues league)
		{
			throw null;
		}

		private bool IsLeagueRewardUnclaimed(IConfigArenaLeague leagueCfg)
		{
			throw null;
		}

		public UniTask<LeagueReward> ClaimLeagueReward(DataTypes.Leagues league, bool isAutoClaim, CancellationToken token)
		{
			throw null;
		}

		public void ArenaRefill()
		{
			throw null;
		}

		public IEnumerable<IDataModelMission> GetProgressMissions(DataTypes.Leagues league, bool isProgressLeague)
		{
			throw null;
		}

		public bool IsUnclaimedMissionsRewards()
		{
			throw null;
		}

		public UniTask<IReadOnlyList<IDataModelItem>> ClaimMissionsRewards(CancellationToken token)
		{
			throw null;
		}

		public UniTask ClearNewDefenseLogCount(CancellationToken token)
		{
			throw null;
		}

		private UniTask<bool> Init(CancellationToken token)
		{
			throw null;
		}

		private DataTypes.Leagues GetProgressLeague(IDataModelMission mission)
		{
			throw null;
		}

		private void InvokeArenaChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeArenaSeasonCompleted(IEventBase eventBase)
		{
			throw null;
		}

		private void OnLeagueChanged(DataTypes.Leagues oldLeague)
		{
			throw null;
		}

		private void OnAfterInterstitial()
		{
			throw null;
		}

		public FeatureArena()
		{
			throw null;
		}

		private bool <ShowArenaWindow>b__34_0()
		{
			throw null;
		}

		private void <RequestCheckArenaDefense>b__50_0(DataRequestArenaCheckDefense r)
		{
			throw null;
		}

		private bool <OnBattleComplete>b__66_0()
		{
			throw null;
		}
	}
	public class FeatureAutoBattle : FeatureBase, IFeatureAutoBattle, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <StartBattle>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<ILogAutoBattle> <>t__builder;

			public FeatureAutoBattle <>4__this;

			public bool isUi;

			private LogAutoBattle <log>5__2;

			private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureBattle _battle;

		private IFeatureApplication _featureApplication;

		private IFeatureCardCollection _featureCardCollection;

		public override void OnInitialized()
		{
			throw null;
		}

		public UniTask<ILogAutoBattle> StartBattle(bool isUi, IEnumerable<IDataModelCard> playerCards, IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		public UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IEnumerable<IDataModelCard> enemyCards)
		{
			throw null;
		}

		public UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IReadOnlyList<IDeckCard> enemyCards)
		{
			throw null;
		}

		public UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IReadOnlyList<IDeckCard> playerCards, IReadOnlyList<IDeckCard> enemyCards)
		{
			throw null;
		}

		public UniTask<ILogAutoBattle> StartBattle(bool isUi = false)
		{
			throw null;
		}

		private IReadOnlyList<IDeckCard> CreateDeckCard(IEnumerable<IDataModelCard> modelCards, ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public FeatureAutoBattle()
		{
			throw null;
		}

		private bool <StartBattle>b__8_0()
		{
			throw null;
		}
	}
	public class LogAutoBattle : ILogAutoBattle
	{
		public ConfigEnums.GameMode GameMode
		{
			get
			{
				throw null;
			}
		}

		public long GuildBossDamage
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildBossDifficulty GuildBossDifficulty
		{
			get
			{
				throw null;
			}
		}

		public int BattleResult
		{
			get
			{
				throw null;
			}
		}

		public int AllTurnNumber
		{
			get
			{
				throw null;
			}
		}

		public int StartPlayerDecPower
		{
			get
			{
				throw null;
			}
		}

		public int StartEnemyDecPower
		{
			get
			{
				throw null;
			}
		}

		public int EndPlayerDecPower
		{
			get
			{
				throw null;
			}
		}

		public int EndEnemyDecPower
		{
			get
			{
				throw null;
			}
		}

		public Dictionary<string, object> Log
		{
			get
			{
				throw null;
			}
		}

		public LogAutoBattle(ConfigEnums.GameMode gameMode, IBattleLogics battleLogics)
		{
			throw null;
		}

		public string GetAnalyticsLog()
		{
			throw null;
		}
	}
	public class FeatureBattle : FeatureBase, IFeatureBattle, IFeature
	{
		private sealed class <>c__DisplayClass56_0
		{
			public TowerCheckPointWindow window;

			public <>c__DisplayClass56_0()
			{
				throw null;
			}

			internal bool <BattleVictoryTower>b__0()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <BattleDefeat>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			private CancellationToken <token>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <BattleDefeatTower>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			public CancellationToken token;

			private TowerFinishBattleRequest <request>5__2;

			private UniTask<TowerFinishBattleRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <BattleVictory>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			private CancellationToken <token>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <BattleVictoryTower>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			public CancellationToken token;

			private <>c__DisplayClass56_0 <>8__1;

			private List<IDataModelItem> <rewards>5__2;

			private UniTask<TowerCheckpointClearedRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CampaignBattleDefeat>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			public CancellationToken token;

			private bool <autoGrinding>5__2;

			private CampaignFinishBattleRequest <request>5__3;

			private UniTask<CampaignFinishBattleRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CampaignBattleVictory>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			public CancellationToken token;

			private IConfigCampaignStage <dungeonData>5__2;

			private int <aliveCards>5__3;

			private int <stars>5__4;

			private bool <autoGrinding>5__5;

			private CampaignFinishBattleRequest <request>5__6;

			private IReadOnlyList<IDataModelItem> <loot>5__7;

			private UniTask<CampaignFinishBattleRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <DungeonBattleDefeat>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			public CancellationToken token;

			private IConfigDungeonChapter <chapter>5__2;

			private bool <autoGrinding>5__3;

			private DungeonsFinishBattleRequest <request>5__4;

			private UniTask<DungeonsFinishBattleRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <DungeonBattleVictory>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			public CancellationToken token;

			private IConfigDungeonChapter <chapter>5__2;

			private bool <autoGrinding>5__3;

			private DungeonsFinishBattleRequest <request>5__4;

			private UniTask<DungeonsFinishBattleRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildBossBattleVictory>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public FeatureBattle <>4__this;

			private DataRequestGuildBossSpendEnergy <spendEnergyRequest>5__2;

			private long <damage>5__3;

			private long <userDamage>5__4;

			private DataRequestGuildBossFinishBattle <finishBattleRequest>5__5;

			private UniTask<DataRequestGuildBossSpendEnergy>.Awaiter <>u__1;

			private UniTask<long>.Awaiter <>u__2;

			private UniTask<DataRequestGuildBossFinishBattle>.Awaiter <>u__3;

			private UniTask.Awaiter <>u__4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildWarBattleFinish>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			public CancellationToken token;

			public bool isVictory;

			private IReadOnlyDictionary<string, IBattleCard> <startEnemyCards>5__2;

			private IReadOnlyList<IBattleCard> <remainingEnemyBattleCards>5__3;

			private List<IDeckCard> <remainingEnemyCards>5__4;

			private NetworkGuildWarChampion <defenderChampion>5__5;

			private List<string> <allEnemyAliveCards>5__6;

			private NetworkGuildWarAction <warAction>5__7;

			private NetworkGuildWarAction <resultAction>5__8;

			private List<IDeckCard> <enemyCards>5__9;

			private Dictionary<string, ICardLevelProgress> <cardsProgress>5__10;

			private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildWarGodsBattleFinish>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureBattle <>4__this;

			public CancellationToken token;

			public bool isVictory;

			private List<IDeckCard> <enemyCardsList>5__2;

			private NetworkGuildWarChampion <defenderChampion>5__3;

			private NetworkGuildWarAction <warAction>5__4;

			private NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> <battleCompleteResult>5__5;

			private NetworkGuildWarAction <resultAction>5__6;

			private IReadOnlyList<IDeckCard> <enemyCards>5__7;

			private UniTask<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const float DEFAULT_GAME_SPEED = 1f;

		private Action m_OnBattleSpeedChanged;

		private FeatureBattleCard _card;

		public IFeatureApplication FeatureApplication;

		public IFeatureCampaign FeatureCampaign;

		public IFeatureTutorial FeatureTutorial;

		private IFeaturePreBattleWindows _featurePreBattleWindows;

		private IFeatureAutoGrinding _featureAutoGrinding;

		private IFeatureArena _featureArena;

		private IFeatureTower _featureTower;

		private IFeatureAdInterstitial _featureAdInterstitial;

		private IFeatureGuildBoss _featureGuildBoss;

		private IFeatureGuildWar _featureGuildWar;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureDecks _featureDecks;

		private IFeatureRewards _featureRewards;

		public DataFeatureRank DataFeatureRank;

		private DataFeatureCardsStats _dataFeatureCardsStats;

		private bool _waitAdInterstitial;

		private bool _battleIsStarted;

		private bool _saveStateAnimations;

		private const string CARD_PARTICLE_SQUARE_SUFFIX = "_Square";

		private int _totalUnits;

		private int _killUnitsCount;

		private AltarBattleCard _enemyAltar;

		private AltarBattleCard _allyAltar;

		private bool _isGuildBossPause;

		private float _guildBossTimeScale;

		private GuildBossCard _guildBossCard;

		public bool BattleIsStarted
		{
			get
			{
				throw null;
			}
		}

		public IFeatureBattleCard Card
		{
			get
			{
				throw null;
			}
		}

		public IBattleLogics BattleLogics
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsRedealLastBattle
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CurrentBattleSpeed
		{
			get
			{
				throw null;
			}
		}

		public float CurrentDisplayableBattleSpeed
		{
			get
			{
				throw null;
			}
		}

		public bool IsShowPowersInfoDebug
		{
			set
			{
				throw null;
			}
		}

		public bool IsShowMoveInfoDebug
		{
			set
			{
				throw null;
			}
		}

		public bool IsShowBalanceInfoDebug
		{
			set
			{
				throw null;
			}
		}

		public bool IsTurnBasedDebug
		{
			set
			{
				throw null;
			}
		}

		public IBattleWindow BattleWindow
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public MonoBehaviour WindowObject
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool UIConnected
		{
			get
			{
				throw null;
			}
		}

		public bool AnimationsEnable
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public float CardScaleDefault
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IRectTransformArray> AlliesCardsPosition
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IRectTransformArray> EnemiesCardsPosition
		{
			get
			{
				throw null;
			}
		}

		public int TowerStartFloor
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int TowerFinishFloor
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool NeedSetupTowerBar
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public float TowerProgress
		{
			get
			{
				throw null;
			}
		}

		public RectTransform EnemyAltarRect
		{
			get
			{
				throw null;
			}
		}

		public RectTransform AllyAltarRect
		{
			get
			{
				throw null;
			}
		}

		public RectTransform GuildBossRect
		{
			get
			{
				throw null;
			}
		}

		public event Action OnBattleSpeedChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void StartBattle(IDataAI botAI, IDataAI playerAI, bool withUI = false, bool animationsEnable = false, bool randomTeamFirst = false, bool isRedeal = false)
		{
			throw null;
		}

		public void StopBattle(Action onClose = null, bool isHideLoadPanel = true, bool force = false)
		{
			throw null;
		}

		public void SetDefaultGameSpeed()
		{
			throw null;
		}

		public void ResetBattle()
		{
			throw null;
		}

		public UniTask BattleVictory()
		{
			throw null;
		}

		public UniTask BattleDefeat()
		{
			throw null;
		}

		public void AddCards(IReadOnlyList<IDeckCard> cards, ConfigEnums.BattleTeamType team, bool shuffle = true)
		{
			throw null;
		}

		public void SetupBotConfig(IDataAI enemyBotAI)
		{
			throw null;
		}

		public void SetupPlayerConfig(IDataAI playerBotAI)
		{
			throw null;
		}

		public (ConfigEnums.GameMode, Action) OnLeaveButtonClick()
		{
			throw null;
		}

		public void OnAutoplayButtonClick(Action whenBlocked)
		{
			throw null;
		}

		public void OnXSpeedButtonClick()
		{
			throw null;
		}

		private UniTask CampaignBattleVictory(CancellationToken token)
		{
			throw null;
		}

		private UniTask CampaignBattleDefeat(CancellationToken token)
		{
			throw null;
		}

		private UniTask DungeonBattleVictory(CancellationToken token)
		{
			throw null;
		}

		private UniTask DungeonBattleDefeat(CancellationToken token)
		{
			throw null;
		}

		private UniTask BattleVictoryTower(CancellationToken token)
		{
			throw null;
		}

		private UniTask BattleDefeatTower(CancellationToken token)
		{
			throw null;
		}

		private UniTask GuildBossBattleVictory(CancellationToken token)
		{
			throw null;
		}

		private UniTask GuildWarBattleFinish(bool isVictory, CancellationToken token)
		{
			throw null;
		}

		private UniTask GuildWarGodsBattleFinish(bool isVictory, CancellationToken token)
		{
			throw null;
		}

		private void GodsTestFightBattleFinish(bool isVictory)
		{
			throw null;
		}

		private BigNumber DeckPowerEnemyCards(IReadOnlyList<IBattleCard> cards)
		{
			throw null;
		}

		private void OnAfterInterstitial()
		{
			throw null;
		}

		private void OnAutoPlayBattleSpeedChanged()
		{
			throw null;
		}

		public void UpdateDebug()
		{
			throw null;
		}

		private void OpenBattleWindow()
		{
			throw null;
		}

		private string GetBattleWindowTag()
		{
			throw null;
		}

		private void CloseBattleWindow(Action onClose, bool isHideLoadPanel = true)
		{
			throw null;
		}

		private void ResetBattleWindow()
		{
			throw null;
		}

		private void UpdateAutoplayButton()
		{
			throw null;
		}

		private void UpdateMainButton()
		{
			throw null;
		}

		private void UpdateBackground()
		{
			throw null;
		}

		private ConfigEnums.CardParticleEffectsType GetCardFXSquareType(ConfigEnums.CardParticleEffectsType inType)
		{
			throw null;
		}

		private ConfigEnums.CardAnimationEffectsType GetCardFXSquareType(ConfigEnums.CardAnimationEffectsType inType)
		{
			throw null;
		}

		private ConfigEnums.CardCanvasEffectsType GetCardFXSquareType(ConfigEnums.CardCanvasEffectsType inType)
		{
			throw null;
		}

		public void ShowCardsPosition(ConfigEnums.BattleTeamType team, Action action)
		{
			throw null;
		}

		public void HideCardsPosition(ConfigEnums.BattleTeamType team, Action action)
		{
			throw null;
		}

		public RectTransform DeckPosition(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public void GiveStealthCard(IBattleCard card)
		{
			throw null;
		}

		public void GiveCard(IBattleCard card, Action onStart = null, Action onFinish = null)
		{
			throw null;
		}

		public void OnAllyTurnStart()
		{
			throw null;
		}

		public void SetStateLeaveButtonCanvas(bool state)
		{
			throw null;
		}

		public void UpdateDeckCardCount(int count, ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public void SetBarText(string text, bool localize = false)
		{
			throw null;
		}

		public void UpdateTextBarByTurn(ConfigEnums.BattleTeamType currentTeamTurnFirst, ConfigEnums.BattleTeamType currentTeamTurnSecond)
		{
			throw null;
		}

		public void DisableBackgroundFade()
		{
			throw null;
		}

		public void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer)
		{
			throw null;
		}

		public void SetupAutoplayDefault()
		{
			throw null;
		}

		public void SetupAutoplayBlock()
		{
			throw null;
		}

		public void ShowAutoplay(bool animation)
		{
			throw null;
		}

		public void SetBattleSpeed(int battleSpeed)
		{
			throw null;
		}

		public void HideAutoplay(bool animation)
		{
			throw null;
		}

		public void BaseAttack(IBattleCard attackCard, IBattleCard targetCard, Action onCompleteHit, Action onCompleteFull)
		{
			throw null;
		}

		public void RangedAttack(IBattleCard attackCard, IBattleCard targetCard, ConfigEnums.ParticleArrowType type, Action onCompleteHit, Action onCompleteFull)
		{
			throw null;
		}

		public void EffectArrow(RectTransform start, RectTransform finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false)
		{
			throw null;
		}

		public void EffectArrow(Vector3 start, Vector3 finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false)
		{
			throw null;
		}

		public void ScaleShakeAnimation(IBattleCard card)
		{
			throw null;
		}

		public void ShakeUI(bool full = true)
		{
			throw null;
		}

		public void ShakeUIGuildBossAttack()
		{
			throw null;
		}

		public void ShowDamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type)
		{
			throw null;
		}

		public void HideDamageBubble(IBattleCard card)
		{
			throw null;
		}

		public void PlayFX(IBattleCard card, ConfigEnums.CardParticleEffectsType type, Action callback = null)
		{
			throw null;
		}

		public void PlayFX(IBattleCard card, ConfigEnums.CardCanvasEffectsType type)
		{
			throw null;
		}

		public void PlayFX(IBattleCard card, ConfigEnums.CardAnimationEffectsType type, Action callback = null, Action animationCallback = null)
		{
			throw null;
		}

		public void StopFX(IBattleCard card, ConfigEnums.CardCanvasEffectsType type)
		{
			throw null;
		}

		public void SetupTowerBar(int towerFloor, int unitsCount)
		{
			throw null;
		}

		public ITowerBattleCheckpointUI GetTowerBattleCheckpointUI()
		{
			throw null;
		}

		public void TowerShowCheckpoint(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		public void TowerCardDestroyed()
		{
			throw null;
		}

		public void UpdateGodsAbility(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public void SetupGodsHp()
		{
			throw null;
		}

		public void UpdateGodsHp()
		{
			throw null;
		}

		public void AddCardAltar(IBattleCard battleCard, bool isAlly)
		{
			throw null;
		}

		public void SetGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		public void GiveCardGuildBoss(IBattleCard battleCard, Action onStart = null, Action onFinish = null)
		{
			throw null;
		}

		public void AddCardGuildBoss(IBattleCard battleCard)
		{
			throw null;
		}

		public void UpdateGuildBossHp()
		{
			throw null;
		}

		public void UpdateGuildBossAbilityStep()
		{
			throw null;
		}

		public void GuildBossStartAnimation()
		{
			throw null;
		}

		public void GuildBossEndAnimation()
		{
			throw null;
		}

		public void SetGuildBossBackFxState(bool isActive)
		{
			throw null;
		}

		public void SetCardInactive()
		{
			throw null;
		}

		public void SetCardActive()
		{
			throw null;
		}

		public void SetGuildBossPauseBattle(bool isPause)
		{
			throw null;
		}

		public FeatureBattle()
		{
			throw null;
		}

		private void <OnLeaveButtonClick>b__49_0()
		{
			throw null;
		}

		private bool <CampaignBattleVictory>b__52_0()
		{
			throw null;
		}

		private bool <CampaignBattleDefeat>b__53_0()
		{
			throw null;
		}

		private bool <DungeonBattleVictory>b__54_0()
		{
			throw null;
		}

		private bool <DungeonBattleDefeat>b__55_0()
		{
			throw null;
		}

		private bool <BattleDefeatTower>b__57_0()
		{
			throw null;
		}

		private bool <GuildBossBattleVictory>b__58_0()
		{
			throw null;
		}

		internal static void <GuildWarBattleFinish>g__Action|59_3()
		{
			throw null;
		}

		private bool <GuildWarBattleFinish>b__59_4()
		{
			throw null;
		}

		internal static void <GuildWarGodsBattleFinish>g__Action|60_2()
		{
			throw null;
		}

		private bool <GuildWarGodsBattleFinish>b__60_3()
		{
			throw null;
		}
	}
	public class FeatureBattleCard : IFeatureBattleCard
	{
		private readonly FeatureBattle _battle;

		private readonly IFeatureCardCollection _featureCardCollection;

		private readonly Dictionary<IBattleCard, IBattleCardUI> _cardsUI;

		private readonly Dictionary<IBattleCardUI, IBattleCard> _cards;

		private readonly HashSet<string> _classAbilityIcons;

		private IBattleCard _lastTapOnCard;

		public Sprite FireTexture
		{
			get
			{
				throw null;
			}
		}

		public Sprite FrostTexture
		{
			get
			{
				throw null;
			}
		}

		public Sprite LightningTexture
		{
			get
			{
				throw null;
			}
		}

		public Sprite PoisonTexture
		{
			get
			{
				throw null;
			}
		}

		public Sprite GroundTexture
		{
			get
			{
				throw null;
			}
		}

		public Sprite ElementShieldTexture
		{
			get
			{
				throw null;
			}
		}

		public FeatureBattleCard(FeatureBattle battle, IFeatureCardCollection featureCardCollection)
		{
			throw null;
		}

		~FeatureBattleCard()
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		public IBattleCard GetCard(IBattleCardUI cardUI)
		{
			throw null;
		}

		public IBattleCardUI GetCardUI(IBattleCard card)
		{
			throw null;
		}

		public RectTransform GetCardRect(IBattleCard card)
		{
			throw null;
		}

		public void AddCard(IBattleCard card, RectTransform rectTransform, bool isDefault = true)
		{
			throw null;
		}

		public void RemoveCard(IBattleCard card)
		{
			throw null;
		}

		public void UpdateCard(IBattleCard card)
		{
			throw null;
		}

		public void AddCardUI(IBattleCard card, IBattleCardUI cardUI)
		{
			throw null;
		}

		public void OnTapCard(IBattleCardUI cardUI)
		{
			throw null;
		}

		public void OnPressCard(IBattleCardUI cardUI)
		{
			throw null;
		}

		public void ShowCardInfo(IBattleCard card)
		{
			throw null;
		}

		public void ShowCardInfo(IDeckCard card)
		{
			throw null;
		}

		public IBattleCard GetBattleCard(IDeckCard card)
		{
			throw null;
		}

		private void ShowCardInfo(IDeckCard deckCard, IBattleCard battleCard)
		{
			throw null;
		}

		private void CheckAvailableMove(IBattleCard battleCard, IBattleCardUI battleCardUI)
		{
			throw null;
		}

		private bool GetCheckCondition(IBattleCard battleCard, ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		private void ActiveTeamCards(IBattleCard battleCard, ConfigEnums.BattleTeamType teamType, bool isAllies = false)
		{
			throw null;
		}

		private void ResetAvailableMove()
		{
			throw null;
		}

		public void SetStatusEffect(IBattleCard card, ConfigEnums.AbilityType type)
		{
			throw null;
		}

		public void SetDeadStatusEffect(IBattleCard card)
		{
			throw null;
		}

		public void SetEffectValue(IBattleCard card, float value)
		{
			throw null;
		}

		public void StatusEffectReset(IBattleCard card)
		{
			throw null;
		}

		public void SetEffectTurns(IBattleCard card, int value)
		{
			throw null;
		}

		public void DamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type)
		{
			throw null;
		}

		public void Deflect(IBattleCard card, BattleCardUIDeflectEffectType type)
		{
			throw null;
		}

		public void StartDaggerSwing(IBattleCard card, IBattleCard targetCard)
		{
			throw null;
		}

		public void StopDaggerSwing(IBattleCard card)
		{
			throw null;
		}

		public void SetupAttackTypeIcon(IBattleCard card)
		{
			throw null;
		}

		public void SetPatternIcon(IBattleCard card)
		{
			throw null;
		}

		public void SetCardLight(IBattleCard card, bool isLeader)
		{
			throw null;
		}

		public void UpdateHpValue(IBattleCard card, BigNumber value)
		{
			throw null;
		}

		public void UpdateHpColor(IBattleCard card, BigNumber value)
		{
			throw null;
		}

		public void UpdateHpColorGrey(IBattleCard card)
		{
			throw null;
		}

		public void UpdateHpColorNormal(IBattleCard card)
		{
			throw null;
		}

		public void EnablePhaseOutCounter(IBattleCard card, bool isEnable)
		{
			throw null;
		}

		public void UpdatePhaseOutCounter(IBattleCard card, int leftTurns)
		{
			throw null;
		}

		public void EnableGodPhaseOutCounter(IBattleCard card, bool isEnable)
		{
			throw null;
		}

		public void UpdateGodPhaseOutCounter(IBattleCard card, int leftTurns)
		{
			throw null;
		}

		public bool IsInfoShow(IBattleCard card)
		{
			throw null;
		}

		public void SetStateInfo(IBattleCard card, bool state)
		{
			throw null;
		}

		public void SetAdResurrectTimer(IBattleCard card, float delay)
		{
			throw null;
		}

		public void SetAdResurrectVariants(IBattleCard card, string[] cards)
		{
			throw null;
		}

		public bool IsShieldShow(IBattleCard card)
		{
			throw null;
		}

		public void SetStateShield(IBattleCard card, bool state)
		{
			throw null;
		}

		public bool IsCardShow(IBattleCard card)
		{
			throw null;
		}

		public void Show(IBattleCard card)
		{
			throw null;
		}

		public void Hide(IBattleCard card)
		{
			throw null;
		}

		public bool IsHighlight(IBattleCard card)
		{
			throw null;
		}

		public void SetHighlight(IBattleCard card)
		{
			throw null;
		}

		public void SetUnhighlight(IBattleCard card)
		{
			throw null;
		}

		public bool IsActive(IBattleCard card)
		{
			throw null;
		}

		public void SetCardActive(IBattleCard card)
		{
			throw null;
		}

		public void SetCardInactive(IBattleCard card)
		{
			throw null;
		}

		public void UpdateAbilitiesIcons(IBattleCard card)
		{
			throw null;
		}

		private bool IsClassAbilityIcon(BattleCardUIAbilityIconData abilityIconData)
		{
			throw null;
		}
	}
	public class FeatureCampaign : FeatureBase, IFeatureCampaign, IFeature
	{
		private Action<int> m_DifficultyChanged;

		private readonly List<IFeatureCampaignChapter> _chapters;

		private int _currentLevel;

		private int _currentEpisode;

		private int _currentDifficulty;

		private bool _isFirstCheck;

		public int LastCampaignEpisodeEntered
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastCampaignLevelEntered
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CollectedStarsAmount
		{
			get
			{
				throw null;
			}
		}

		public int CurrentLevel
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CurrentEpisode
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CurrentDifficulty
		{
			get
			{
				throw null;
			}
		}

		public bool NewEpisodeUnlocked
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LevelProgressCount
		{
			get
			{
				throw null;
			}
		}

		public int MaxReachedLevelZeroBase
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public event Action<int> DifficultyChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public int StarsByCards(int aliveCards, IConfigCampaignStage stageData)
		{
			throw null;
		}

		public int CountAliveCards(IReadOnlyList<IBattleCard> cards)
		{
			throw null;
		}

		public int GetLastLevelInChapter(int episode)
		{
			throw null;
		}

		public int GetLevelStatus(int episodeNum, int levelNum)
		{
			throw null;
		}

		public int GetLevelStarts(int levelNum)
		{
			throw null;
		}

		public int GetLevelWins(int levelNum, int difficult)
		{
			throw null;
		}

		public int GetWins(int level, int episode, int difficult)
		{
			throw null;
		}

		public (int, int) GetLevelInfo(int level)
		{
			throw null;
		}

		public int EpisodeAndLevelToNum(int episodeNum, int levelNum)
		{
			throw null;
		}

		public void LevelNumToEpisodeAndLevel(int level, ref int episodeNum, ref int levelNum, ref int lastLevelInEpisode)
		{
			throw null;
		}

		private int MaxReachedLevelZeroBaseCalc()
		{
			throw null;
		}

		public void LevelsProgressUpdate()
		{
			throw null;
		}

		public void ClearChaptersMigrate()
		{
			throw null;
		}

		private void CreateChapters()
		{
			throw null;
		}

		private void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelsAll)
		{
			throw null;
		}

		private int GetMaxReachedEpisode(ConfigEnums.Difficult difficult = ConfigEnums.Difficult.Normal)
		{
			throw null;
		}

		public bool IsChapterComplete(int chapterNum, ConfigEnums.Difficult diff)
		{
			throw null;
		}

		public int CalcMaxLevelForDiff(int diff)
		{
			throw null;
		}

		public FeatureCampaign()
		{
			throw null;
		}
	}
	internal class FeatureCampaignChapter : IFeatureCampaignChapter
	{
		private readonly bool[] _isComplete;

		private readonly bool _isLast;

		private readonly bool[] _isReached;

		private readonly List<IDataModelProgressCampaign> _levelProgresses;

		private IFeatureCampaign featureCampaign;

		public IReadOnlyList<IDataModelProgressCampaign> LevelProgress
		{
			get
			{
				throw null;
			}
		}

		public FeatureCampaignChapter(List<IDataModelProgressCampaign> levelProgresses, bool isLast)
		{
			throw null;
		}

		public void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelProgresses)
		{
			throw null;
		}

		private void CalculateIsComplete()
		{
			throw null;
		}

		public void CalculateIsReached(int chapterID)
		{
			throw null;
		}

		public bool IsComplete(ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public bool IsReached(ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public bool IsLast()
		{
			throw null;
		}
	}
	public class FeatureCardClasses : FeatureBase, IFeatureCardClasses, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <RequestCardClassUpgrade>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public SourceData source;

			public ConfigEnums.CardClassType cardClass;

			public CancellationToken token;

			private UniTask<CardClassUpgradeRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private DataFeatureRank _dataFeatureRank;

		public override void OnInitialized()
		{
			throw null;
		}

		public string GetLocalizedCardClass(ConfigEnums.CardClassType cardClass)
		{
			throw null;
		}

		public bool IsCanBuyUpgrade(int level)
		{
			throw null;
		}

		public UniTask RequestCardClassUpgrade(SourceData source, ConfigEnums.CardClassType cardClass, CancellationToken token)
		{
			throw null;
		}

		public int GetAlertsCount()
		{
			throw null;
		}

		public FeatureCardClasses()
		{
			throw null;
		}
	}
	public class FeatureCardCollection : FeatureBase, IFeatureCardCollection, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <SetFavoriteCard>d__87 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string cardId;

			public CancellationToken token;

			private UniTask<SetFavoriteCardRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnEquipCardAll>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureCardCollection <>4__this;

			public ConfigEnums.DeckType deckType;

			public string cardId;

			public CancellationToken token;

			public Action onComplete;

			private UniTask<UnEquipCardAllRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDeckCard, bool> m_OnCardChanged;

		private Action m_OnCardsChanged;

		private Action<string> m_OnCardDestroyed;

		private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatName;

		private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatDescription;

		private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatStory;

		private IFeatureDecks _featureDecks;

		private IFeatureArena _featureArena;

		private IFeatureGuilds _featureGuilds;

		private IFeatureSparringPit _featureSparringPit;

		private IFeatureCardSkins _featureCardSkins;

		private IFeatureAlerts _featureAlerts;

		private ILocalization _localization;

		private DataFeatureCardCollection _dataFeatureCardCollection;

		private DataFeatureArena _dataFeatureArena;

		private readonly Dictionary<string, string> _localizedDescriptionCache;

		private readonly Dictionary<string, string> _localizedStoryCache;

		private readonly Dictionary<string, string> _localizedNameCache;

		public IReadOnlyList<IDeckCard> Cards
		{
			get
			{
				throw null;
			}
		}

		public int UnitsPoolCount
		{
			get
			{
				throw null;
			}
		}

		public int HeroesPoolCount
		{
			get
			{
				throw null;
			}
		}

		public int MaxUnitsPoolAmount
		{
			get
			{
				throw null;
			}
		}

		public int MaxHeroesPoolAmount
		{
			get
			{
				throw null;
			}
		}

		public bool IsUnitsMaxPool
		{
			get
			{
				throw null;
			}
		}

		public bool IsHeroesMaxPool
		{
			get
			{
				throw null;
			}
		}

		public event Action<IDeckCard, bool> OnCardChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnCardsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnCardDestroyed
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnDeckCardChanged(IEventBase e)
		{
			throw null;
		}

		private void InvokeOnCardsChanged(IEventBase e)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false)
		{
			throw null;
		}

		public IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string skinId = null)
		{
			throw null;
		}

		public IDeckCard CreateDeckCard(IDeckCard inCard)
		{
			throw null;
		}

		public IDeckCard CreateDeckCard(IStageCardsConfig inCard)
		{
			throw null;
		}

		public IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy)
		{
			throw null;
		}

		public IDeckCard CreateDeckCardGods(string name, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally)
		{
			throw null;
		}

		public IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected)
		{
			throw null;
		}

		public IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected)
		{
			throw null;
		}

		public IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, IReadOnlyList<string> deadCards, IDataModelArenaPlayer arenaPlayer = null)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null)
		{
			throw null;
		}

		public IDeckCard GetCard(string cardId)
		{
			throw null;
		}

		public List<IDeckCard> GetCards(IEnumerable<string> cardIds)
		{
			throw null;
		}

		public List<IDeckCard> GetCards(Predicate<IDeckCard> predicate)
		{
			throw null;
		}

		public string GetCardLocalizedName(IDeckCard card)
		{
			throw null;
		}

		public string GetCardLocalizedDescription(IDeckCard card)
		{
			throw null;
		}

		public string GetCardLocalizedStory(IDeckCard card)
		{
			throw null;
		}

		public void RemoveNewCardsBadge(IReadOnlyList<IDeckCard> cards = null)
		{
			throw null;
		}

		public UniTask UnEquipCardAll(string cardId, ConfigEnums.DeckType deckType, Action onComplete, CancellationToken token)
		{
			throw null;
		}

		public string GetListDeckWithCard(string cardId)
		{
			throw null;
		}

		public IReadOnlyList<string> GetDeckIds(string cardId)
		{
			throw null;
		}

		public bool IsCardInAllDeck(string cardId)
		{
			throw null;
		}

		public bool IsCardInSimpleDeck(string cardId)
		{
			throw null;
		}

		public bool IsCardInGuildWarDefendDeck(string cardId, bool isCheckFrozen)
		{
			throw null;
		}

		private IDeckCard RefreshCard(IDataModelCard dataDeckCard)
		{
			throw null;
		}

		private void RefreshCards(IReadOnlyList<IDataModelCard> playerCards)
		{
			throw null;
		}

		private bool IsCardInGuildWarAttackDeck(string cardId)
		{
			throw null;
		}

		private bool IsCardInGuildBossDeck(string cardId)
		{
			throw null;
		}

		private bool IsCardInGuildWarGodAttackDeck(string cardId)
		{
			throw null;
		}

		private bool IsCardInGuildWarGodDefendDeck(string cardId, bool isCheckFrozen)
		{
			throw null;
		}

		private bool IsCardInDungeonFactionsDeck(string cardId)
		{
			throw null;
		}

		public bool IsCardInDeck(string cardId, ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public bool IsUniqueCardInCollection(IDeckCard card, IReadOnlyList<IDeckCard> excludeCards)
		{
			throw null;
		}

		public IDeckCard GetCardForCraftExp(IDeckCard targetCard, ICardLevelProgress cardLevelProgress)
		{
			throw null;
		}

		public IDeckCard GetCardNextEvolve(IDeckCard targetCard)
		{
			throw null;
		}

		public IDeckCard GetCardNextAscension(IDeckCard targetCard)
		{
			throw null;
		}

		public IDeckCard GetCardNextEquipmentLevel(IDeckCard targetCard, IDataModelEquipment equipment)
		{
			throw null;
		}

		public IDeckCard GetFoilCard(IDeckCard targetCard, int foilLevel)
		{
			throw null;
		}

		public IDeckCard GetLevelCapCard(IDeckCard targetCard)
		{
			throw null;
		}

		public IDeckCard GetMaxDeckCard(IDeckCard targetCard, int foilLevel)
		{
			throw null;
		}

		public IDeckCard GetGodNextLevelUp(IDeckCard targetCard)
		{
			throw null;
		}

		public IDeckCard GetGodNextRank(IDeckCard targetCard)
		{
			throw null;
		}

		public IDeckCard GetCardWithFakeTraitLevel(IDeckCard targetCard, int traitLevel)
		{
			throw null;
		}

		public IDeckCard GetFakeCard(IDataModelCard card, int traitLevel, string cardSkinId, int cardSkinLevel, bool isSkinSelected)
		{
			throw null;
		}

		public UniTask SetFavoriteCard(string cardId, CancellationToken token)
		{
			throw null;
		}

		public CardDisabledState GetDisableState(IDeckCard deckCard, bool isDisabled)
		{
			throw null;
		}

		private void AppendDeck(StringBuilder value, string cardId, string deckSId, IDataModelDeck deck, bool isFrozen)
		{
			throw null;
		}

		private IReadOnlyList<int> GetMaxAbilityLevels(IDeckCard targetCard)
		{
			throw null;
		}

		public IExpCard GetResourceCard(ConfigEnums.ResourceType resourceType, int amount)
		{
			throw null;
		}

		public FeatureCardCollection()
		{
			throw null;
		}

		static FeatureCardCollection()
		{
			throw null;
		}
	}
	public class FeatureCardsStats : FeatureBase, IFeatureCardsStats, IFeature
	{
		private DataFeatureCardsStats _dataFeatureCardsStats;

		public override void OnInitialized()
		{
			throw null;
		}

		public BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false)
		{
			throw null;
		}

		public FeatureCardsStats()
		{
			throw null;
		}
	}
	public class FeatureCardComparison : FeatureBase, IFeatureCardComparison, IFeature
	{
		public ICardComparisonResult CompareCards(IDeckCard firstCard, IDeckCard secondCard)
		{
			throw null;
		}

		public ICardAbilityComparisonResult CompareCardAbilities(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility)
		{
			throw null;
		}

		public IEquipmentComparisonResult CompareEquipments(IDataModelEquipment firstEquipment, IDeckCard firstCard, IDataModelEquipment secondEquipment, IDeckCard secondCard)
		{
			throw null;
		}

		private void CompareCardProperty<T>(CardPropertyType property, T firstValue, T secondValue, List<CardDifference> differences)
		{
			throw null;
		}

		public FeatureCardComparison()
		{
			throw null;
		}
	}
	internal class CardComparisonResult : ICardComparisonResult
	{
		public IDeckCard FirstCard
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDeckCard SecondCard
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<CardDifference> Differences
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IDeckCard ICardComparisonResult.FirstCard
		{
			get
			{
				throw null;
			}
		}

		IDeckCard ICardComparisonResult.SecondCard
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<ICardDifference> ICardComparisonResult.Differences
		{
			get
			{
				throw null;
			}
		}

		public bool HasDifference(CardPropertyType property)
		{
			throw null;
		}

		public ICardDifference GetDifference(CardPropertyType property)
		{
			throw null;
		}

		public CardComparisonResult(IDeckCard firstCard, IDeckCard secondCard, List<CardDifference> differences)
		{
			throw null;
		}
	}
	internal class CardAbilityComparisonResult : ICardAbilityComparisonResult
	{
		public IConfigAbilityBase FirstAbility
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IConfigAbilityBase SecondAbility
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<CardDifference> Differences
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IConfigAbilityBase ICardAbilityComparisonResult.FirstAbility
		{
			get
			{
				throw null;
			}
		}

		IConfigAbilityBase ICardAbilityComparisonResult.SecondAbility
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<ICardDifference> ICardAbilityComparisonResult.Differences
		{
			get
			{
				throw null;
			}
		}

		public bool HasDifference(CardPropertyType property)
		{
			throw null;
		}

		public ICardDifference GetDifference(CardPropertyType property)
		{
			throw null;
		}

		public CardAbilityComparisonResult(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility, List<CardDifference> differences)
		{
			throw null;
		}
	}
	internal class EquipmentComparisonResult : IEquipmentComparisonResult
	{
		public IDataModelEquipment FirstEquipment
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDataModelEquipment SecondEquipment
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<CardDifference> Differences
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IReadOnlyList<ICardDifference> IEquipmentComparisonResult.Differences
		{
			get
			{
				throw null;
			}
		}

		public bool HasDifference(CardPropertyType property)
		{
			throw null;
		}

		public ICardDifference GetDifference(CardPropertyType property)
		{
			throw null;
		}

		public EquipmentComparisonResult(IDataModelEquipment firstEquipment, IDataModelEquipment secondEquipment, List<CardDifference> differences)
		{
			throw null;
		}
	}
	internal abstract class CardDifference : ICardDifference
	{
		public CardPropertyType PropertyType
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public Type ValueType
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public ICardPropertyValue FirstValue
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public ICardPropertyValue SecondValue
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public string PropertyName
		{
			get
			{
				throw null;
			}
		}

		public string DifferenceString
		{
			get
			{
				throw null;
			}
		}

		public int DifferenceSign
		{
			get
			{
				throw null;
			}
		}

		public abstract T GetDifference<T>();

		protected abstract int GetDifferenceSign();

		protected abstract string GetDifferenceString();

		public ICardPropertyValue GetFirstValue()
		{
			throw null;
		}

		public ICardPropertyValue<T> GetFirstValue<T>()
		{
			throw null;
		}

		public ICardPropertyValue GetSecondValue()
		{
			throw null;
		}

		public ICardPropertyValue<T> GetSecondValue<T>()
		{
			throw null;
		}

		protected CardDifference()
		{
			throw null;
		}
	}
	internal class CardDifference<T> : CardDifference
	{
		public CardDifference(CardPropertyType propertyType, T firstValue, T secondValue)
		{
			throw null;
		}

		public override T GetDifference<T>()
		{
			throw null;
		}

		protected override string GetDifferenceString()
		{
			throw null;
		}

		protected override int GetDifferenceSign()
		{
			throw null;
		}
	}
	internal abstract class CardPropertyValue : ICardPropertyValue
	{
		public CardPropertyType PropertyType
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public string PropertyName
		{
			get
			{
				throw null;
			}
		}

		public Type ValueType
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public string ValueString
		{
			get
			{
				throw null;
			}
		}

		public abstract T GetValue<T>();

		protected abstract string GetValueString();

		protected CardPropertyValue()
		{
			throw null;
		}
	}
	internal class CardPropertyValue<T> : CardPropertyValue, ICardPropertyValue<T>, ICardPropertyValue
	{
		public T Value
		{
			get
			{
				throw null;
			}
		}

		public CardPropertyValue(CardPropertyType propertyType, T value)
		{
			throw null;
		}

		public override T GetValue<T>()
		{
			throw null;
		}

		protected override string GetValueString()
		{
			throw null;
		}
	}
	public class FeatureCardInfo : FeatureBase, IFeatureCardInfo, IFeature
	{
		private DataFeatureCardInfo _dataFeatureCardInfo;

		public override void OnInitialized()
		{
			throw null;
		}

		public int GetCardAbilitySlotCount(IDeckCard card)
		{
			throw null;
		}

		public int GetCardEquipmentSlotCount(IDeckCard card)
		{
			throw null;
		}

		public List<string> GetCardAbilityLevelsInfo(IDeckCard card, ConfigEnums.AbilitySlot slot)
		{
			throw null;
		}

		public string GetCardAbilityDescription(IDeckCard card, ConfigEnums.AbilitySlot slot, int level)
		{
			throw null;
		}

		public string GetCardAbilityDescription(IConfigAbilityBase ability, IDeckCard card)
		{
			throw null;
		}

		private string GetCardAbilityShortDescription(IConfigAbilityBase ability)
		{
			throw null;
		}

		public Dictionary<EquipmentAttributeType, float> GetCardEquipmentStats(IDataModelEquipment equip, IDeckCard card)
		{
			throw null;
		}

		public Dictionary<CardPropertyType, float> GetCardEquipmentStatsRaw(IDataModelEquipment equipment, IDeckCard card)
		{
			throw null;
		}

		public Dictionary<CardPropertyType, float> GetCardEquipmentStatsRaw(IDeckCard card)
		{
			throw null;
		}

		public Dictionary<CardPropertyType, float> GetCardSkillEffects(IDeckCard card)
		{
			throw null;
		}

		public Dictionary<CardPropertyType, float> GetCardSkillEffectsBySlot(IDeckCard card, ConfigEnums.AbilitySlot abilitySlot)
		{
			throw null;
		}

		private void ApplyModifier(EquipmentAttributeType attributeType, float value, Dictionary<CardPropertyType, float> stats, IDeckCard card)
		{
			throw null;
		}

		private void ApplyModifier(ConfigEnums.AbilityStatsType attributeType, float value, Dictionary<CardPropertyType, float> stats)
		{
			throw null;
		}

		public bool IsSpecialCardInfo(IConfigCard configCard)
		{
			throw null;
		}

		public FeatureCardInfo()
		{
			throw null;
		}
	}
	public sealed class FeatureCardSkins : FeatureBase, IFeatureCardSkins, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <AltUpgradeCardSkin>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureCardSkins <>4__this;

			public IDeckCard deckCard;

			public string skinId;

			public CancellationToken token;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AssignCardSkin>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureCardSkins <>4__this;

			public IDeckCard deckCard;

			public string skinId;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ResetCardSkin>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureCardSkins <>4__this;

			public IDeckCard deckCard;

			public string skinId;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SelectCardSkin>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureCardSkins <>4__this;

			public IDeckCard deckCard;

			public string skinId;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SelectDefaultSkin>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureCardSkins <>4__this;

			public IDeckCard deckCard;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpgradeCardSkin>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureCardSkins <>4__this;

			public IDeckCard deckCard;

			public string skinId;

			public CancellationToken token;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnCardSkinChanged;

		private IUI _ui;

		private ILocalization _localization;

		private IFeatureCardSkinsConfigProvider _configProvider;

		private IFeatureCardSkinsDataProvider _dataProvider;

		private IFeatureResources _featureResources;

		private IFeatureCodex _featureCodex;

		private IFeatureTimer _featureTimer;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureSettings _featureSettings;

		private DataFeatureCardSkins _dataFeatureCardSkins;

		private DataFeatureRank _dataFeatureRank;

		private bool _isCardSkinTaskInProgress;

		private readonly Dictionary<string, string> _localizedTitlesCache;

		public event Action OnCardSkinChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public override T GetFeatureConfigProvider<T>()
		{
			throw null;
		}

		public IConfigCardSkin GetCardSkinConfig(IDataModelItem modelItem)
		{
			throw null;
		}

		public void OpenCardSkinsWindow(IDeckCard deckCard)
		{
			throw null;
		}

		public void OpenAssignCardSkinPopup(IDeckCard deckCard, IConfigCardSkin cardSkin)
		{
			throw null;
		}

		public void OpenCardSkinInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin)
		{
			throw null;
		}

		public void OpenCardSkinInfoPopUp(string cardSkinId)
		{
			throw null;
		}

		public void OpenFindCardSkinPopUp(IConfigCardSkin cardSkin)
		{
			throw null;
		}

		public void OpenCardInfoPopUp(IDeckCard deckCard, CardInfoViewMode infoViewMode, ConfigEnums.CardInfoPage infoPage)
		{
			throw null;
		}

		public void OpenCardSkinsInspectPopUp(IDeckCard deckCard, ConfigEnums.CardSkinsInspectMode cardSkinsInspectMode)
		{
			throw null;
		}

		public void OpenCardBigIconPopUp(IDeckCard deckCard, bool isHideRewardState, bool isDefaultCardSprite)
		{
			throw null;
		}

		public void OpenCardSkinBigIconPopUp(IConfigCardSkin cardSkin)
		{
			throw null;
		}

		public void OpenResetCardSkinPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin)
		{
			throw null;
		}

		public void OpenCardSkinSacrificePopUp(IDeckCard deckCard, Action callback)
		{
			throw null;
		}

		public void OpenCardSkinLevelsInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState)
		{
			throw null;
		}

		public void ShowLockedSkinTooltip(RectTransform rect)
		{
			throw null;
		}

		public void ShowUnassignedSkinTooltip(RectTransform rect)
		{
			throw null;
		}

		public void ShowInfoCardSkinsTooltip(IConfigCardSkin configCardSkin, RectTransform rect)
		{
			throw null;
		}

		public void ShowInfoCardSkinsTooltip(string cardSkinId, RectTransform rect)
		{
			throw null;
		}

		private void ShowTransitionTooltipsWindow(ConfigEnums.ResourceType resource)
		{
			throw null;
		}

		public void SetLocalDontShowSacrificeCardSkins(bool value)
		{
			throw null;
		}

		public UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
		{
			throw null;
		}

		public UniTask SelectDefaultSkin(IDeckCard deckCard, CancellationToken token)
		{
			throw null;
		}

		public UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> UpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> ResetCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
		{
			throw null;
		}

		public ConfigEnums.CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public string GetSelectedCardSkinId(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetAvailableSkinsCount(string skinId)
		{
			throw null;
		}

		public int GetCurrentSkinLevel(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public int GetAttachedSkinsCount(IDeckCard deckCard)
		{
			throw null;
		}

		public List<NetworkPlayerDeckCardSkin> GetAttachedSkins(string cardId)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCardSkin> GetAttachedSkinsConfigs(IDeckCard deckCard)
		{
			throw null;
		}

		public IReadOnlyDictionary<ConfigEnums.AbilityStatsType, float> GetAttachedSkinsStats(List<NetworkPlayerDeckCardSkin> cardSkins)
		{
			throw null;
		}

		public IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> GetMaxDeckCardSkins(IDeckCard deckCard)
		{
			throw null;
		}

		public bool IsAltSkinUpgradePrice(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public string GetSkinUpgradePriceString(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public string GetAltSkinUpgradePriceString(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public string GetSkinResetPriceString()
		{
			throw null;
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinsResetResources(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetMaxSkinLevel(string cardId, string skinId)
		{
			throw null;
		}

		public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int level)
		{
			throw null;
		}

		public IConfigCardSkin GetCardSkinConfig(string skinId)
		{
			throw null;
		}

		public IConfigCardSkin TryGetCardSkinConfig(string skinId)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(IDeckCard deckCard)
		{
			throw null;
		}

		public IConfigCardSkin GetCardSkinConfig(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public Color GetSkinHangerColor(ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public Color GetSkinRarityColor(ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public string GetSkinRarityColorString(ConfigEnums.RarityType rarity)
		{
			throw null;
		}

		public string GetSkinLocalizedTitle(string skinId)
		{
			throw null;
		}

		public string GetSkinLocalizedName(string skinId)
		{
			throw null;
		}

		public string GetCardSkinsLocalizedTitle(IDeckCard deckCard)
		{
			throw null;
		}

		public bool IsCardSupportSkins(IDeckCard card)
		{
			throw null;
		}

		public bool IsCardSkinsLocked()
		{
			throw null;
		}

		public bool IsCardSkinsFeatureLocked()
		{
			throw null;
		}

		public string FormatStatValue(float value, ConfigEnums.AbilityStatsType statType)
		{
			throw null;
		}

		public bool IsUnAttachedSkins(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetAvatarSkinUnlockLevel()
		{
			throw null;
		}

		private void OnCardSkinChangedEvent(IEventBase baseEvent)
		{
			throw null;
		}

		private void OnCodexChanged()
		{
			throw null;
		}

		private void ShowInfoPopUp(string label, string body, RectTransform rect)
		{
			throw null;
		}

		private IConfigCardSkinUpgradeLevel GetNextSkinUpgradeConfig(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		private IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetAltSkinUpgradePrice(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		private IReadOnlyDictionary<ConfigEnums.ResourceType, int> CalculateAltSkinUpgradePrice(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		private int GetUpgradeConversionRate(ConfigEnums.ResourceType from, ConfigEnums.ResourceType to, int rate)
		{
			throw null;
		}

		private IReadOnlyList<IConfigCardSkin> GetAvailableCardSkins(IDeckCard deckCard)
		{
			throw null;
		}

		public FeatureCardSkins()
		{
			throw null;
		}

		private bool <AltUpgradeCardSkin>b__42_0(KeyValuePair<ConfigEnums.ResourceType, int> p)
		{
			throw null;
		}
	}
	public sealed class FeatureCardSkinsConfigProvider : IFeatureCardSkinsConfigProvider
	{
		private readonly IConfig _config;

		private readonly DataFeatureCardSkins _dataFeatureCardSkins;

		public FeatureCardSkinsConfigProvider(IConfig config, DataFeatureCardSkins dataFeatureCardSkins)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId)
		{
			throw null;
		}

		public IConfigCardSkin GetCardSkinConfig(string skinId)
		{
			throw null;
		}

		public IConfigCardSkin TryGetCardSkinConfig(string skinId)
		{
			throw null;
		}

		public IConfigCardSkin GetCardSkinConfig(string cardId, string skinId)
		{
			throw null;
		}

		public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel)
		{
			throw null;
		}

		public bool IsMaxSkinLevel(string cardId, string skinId, int skinLevel)
		{
			throw null;
		}

		public int GetMaxSkinLevel(string cardId, string skinId)
		{
			throw null;
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(string cardId, string skinId, int level)
		{
			throw null;
		}

		public (ConfigEnums.ResourceType, int) GetSkinResetPrice()
		{
			throw null;
		}

		public int GetResourceConversionRate()
		{
			throw null;
		}

		public Color GetSkinRarityColor(ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public Color GetSkinHangerColor(ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public bool IsCardSkinAvailable(DateTime current, string skinId)
		{
			throw null;
		}
	}
	public sealed class FeatureCardSkinsDataProvider : IFeatureCardSkinsDataProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <AltUpgradeCardSkin>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IDeckCard deckCard;

			public string skinId;

			public IReadOnlyDictionary<ConfigEnums.ResourceType, int> price;

			public FeatureCardSkinsDataProvider <>4__this;

			public CancellationToken token;

			private DataRequestUpgradeCardSkin <request>5__2;

			private UniTask<DataRequestUpgradeCardSkin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AssignCardSkin>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard deckCard;

			public string skinId;

			public FeatureCardSkinsDataProvider <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestAssignCardSkin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ResetCardSkin>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard deckCard;

			public string skinId;

			public int price;

			public ConfigEnums.ResourceType priceResource;

			public IReadOnlyDictionary<ConfigEnums.ResourceType, int> returnResources;

			public FeatureCardSkinsDataProvider <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestResetCardSkin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SelectCardSkin>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard deckCard;

			public string skinId;

			public FeatureCardSkinsDataProvider <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestSelectCardSkin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SelectDefaultCardSkin>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard deckCard;

			public FeatureCardSkinsDataProvider <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestSelectCardSkin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpgradeCardSkin>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public ConfigEnums.ResourceType resourceType;

			public int price;

			public IDeckCard deckCard;

			public string skinId;

			public FeatureCardSkinsDataProvider <>4__this;

			public CancellationToken token;

			private DataRequestUpgradeCardSkin <request>5__2;

			private UniTask<DataRequestUpgradeCardSkin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly IData _data;

		private readonly IFeatureCardSkinsConfigProvider _configProvider;

		public FeatureCardSkinsDataProvider(IData data, IFeatureCardSkinsConfigProvider configProvider)
		{
			throw null;
		}

		public ConfigEnums.CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public string GetSelectedCardSkinId(IDeckCard deckCard)
		{
			throw null;
		}

		public int GetAvailableSkinsCount(string skinId)
		{
			throw null;
		}

		public int GetCurrentSkinLevel(IDeckCard deckCard, string skinId)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelCardSkin> GetCardAttachedSkins(string cardId)
		{
			throw null;
		}

		public bool HasResource(int price, ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public int GetResourceCount(ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
		{
			throw null;
		}

		public UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
		{
			throw null;
		}

		public UniTask SelectDefaultCardSkin(IDeckCard deckCard, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> UpgradeCardSkin(IDeckCard deckCard, string skinId, int price, ConfigEnums.ResourceType resourceType, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, IReadOnlyDictionary<ConfigEnums.ResourceType, int> price, CancellationToken token)
		{
			throw null;
		}

		public UniTask ResetCardSkin(IDeckCard deckCard, string skinId, int price, ConfigEnums.ResourceType priceResource, IReadOnlyDictionary<ConfigEnums.ResourceType, int> returnResources, CancellationToken token)
		{
			throw null;
		}
	}
	public abstract class BaseFeatureCardUpgrade : FeatureBase
	{
		protected IFeatureCardCollection FeatureCardCollection;

		protected readonly Dictionary<ConfigEnums.ResourceType, List<ICardBase>> ResourceCards;

		public override void OnInitialized()
		{
			throw null;
		}

		protected void CheckResourceCards(ConfigEnums.ResourceType resourceType, int count, Func<ICardBase> onCreate)
		{
			throw null;
		}

		protected void RemoveResourceCards(IReadOnlyList<ICardBase> removeCards)
		{
			throw null;
		}

		protected BaseFeatureCardUpgrade()
		{
			throw null;
		}
	}
	public class FeatureCardAbilityUpgrade : BaseFeatureCardUpgrade, IFeatureCardAbilityUpgrade, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <CardAbilityUpgrade>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureCardAbilityUpgrade <>4__this;

			public IReadOnlyList<ICardBase> sacrifices;

			public IDeckCard targetCard;

			private UniTask<CardAbilityUpgradeRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDataEventCardAbilityUpgraded> m_OnCardAbilityUpgraded;

		private static readonly List<ConfigEnums.ResourceType> SacrificeResourceTypes;

		private static readonly Dictionary<ConfigEnums.ResourceType, ConfigEnums.RarityType> SacrificeResourceTypesRarity;

		private IFeatureDecks _featureDecks;

		private IFeatureSparringPit _featureSparringPit;

		private DataFeatureCardAbilityUpgrade _dataFeatureCardAbilityUpgrade;

		public event Action<IDataEventCardAbilityUpgraded> OnCardAbilityUpgraded
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnCardAbilityUpgraded(IEventBase eventBase)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public UniTask CardAbilityUpgrade(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices)
		{
			throw null;
		}

		public List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard)
		{
			throw null;
		}

		public bool IsNotification(IDeckCard deckCard)
		{
			throw null;
		}

		private ConfigEnums.RarityType GetSacrificeResourceRarity(ConfigEnums.ResourceType resType)
		{
			throw null;
		}

		public int GetCardAbilityUpgradeCountAvailable(IDeckCard card)
		{
			throw null;
		}

		public List<int> GetAbilityUpgradableSlots(IDeckCard card)
		{
			throw null;
		}

		public int GetCardAbilityUpgradeCountAvailableForSlot(ConfigEnums.AbilitySlot slot, IDeckCard card)
		{
			throw null;
		}

		public ConfigEnums.ResourceType GetAbilityUpgradePriceResourceType()
		{
			throw null;
		}

		public int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount)
		{
			throw null;
		}

		public bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount)
		{
			throw null;
		}

		public FeatureCardAbilityUpgrade()
		{
			throw null;
		}

		static FeatureCardAbilityUpgrade()
		{
			throw null;
		}

		private bool <IsNotification>b__13_0(ICardBase c)
		{
			throw null;
		}
	}
	public class FeatureCardAscension : BaseFeatureCardUpgrade, IFeatureCardAscension, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <CardAscension>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard targetCard;

			private UniTask<CardAscensionRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDataEventCardAscension> m_OnCardAscension;

		private Action<ConfigEnums.ResourceType, int> m_OnMixSouls;

		private static List<ConfigEnums.ResourceType> ascensionResourceTypes;

		private DataFeatureCardCollection _dataFeatureCardCollection;

		public event Action<IDataEventCardAscension> OnCardAscension
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<ConfigEnums.ResourceType, int> OnMixSouls
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnCardAscension(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeOnMixSouls(IEventBase eventBase)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public UniTask CardAscension(IDeckCard targetCard)
		{
			throw null;
		}

		public IReadOnlyList<IResourcePrice> GetAscensionPrice(IDeckCard card)
		{
			throw null;
		}

		public bool CheckAscensionPrice(IDeckCard card)
		{
			throw null;
		}

		public IReadOnlyList<IResourceItem> GetAllAscensionResourceTypes()
		{
			throw null;
		}

		public bool TryGetSoulPrevTier(ConfigEnums.ResourceType soul, out ConfigEnums.ResourceType outValue)
		{
			throw null;
		}

		public bool TryGetSoulNextTier(ConfigEnums.ResourceType soul, out ConfigEnums.ResourceType outValue)
		{
			throw null;
		}

		private int GetSoulMixSacrificeCount(int amount = 1)
		{
			throw null;
		}

		private ConfigEnums.ResourceType GetSoulMixPriceResourceType()
		{
			throw null;
		}

		public int GetSoulMixPrice(ConfigEnums.ResourceType targetSoul, int amount)
		{
			throw null;
		}

		public bool CheckSoulMixPrice(ConfigEnums.ResourceType targetSoul, int amount)
		{
			throw null;
		}

		public bool CheckSoulMixResources(ConfigEnums.ResourceType targetSoul, int amount)
		{
			throw null;
		}

		public UniTask MixSouls(ConfigEnums.ResourceType targetSoul, int amount)
		{
			throw null;
		}

		public FeatureCardAscension()
		{
			throw null;
		}

		static FeatureCardAscension()
		{
			throw null;
		}

		private IExpCard <GetAllAscensionResourceTypes>b__15_0(ConfigEnums.ResourceType resType)
		{
			throw null;
		}
	}
	public class FeatureCardEvolve : BaseFeatureCardUpgrade, IFeatureCardEvolve, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <CardEvolve>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureCardEvolve <>4__this;

			public IReadOnlyList<ICardBase> sacrifices;

			public IDeckCard targetCard;

			private UniTask<CardEvolveRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDataEventCardEvolve> m_OnCardEvolve;

		public static readonly List<ConfigEnums.ResourceType> SacrificeResourceTypes;

		public static readonly Dictionary<ConfigEnums.ResourceType, ConfigEnums.RarityType> SacrificeResourceTypesRarity;

		private DataFeatureCardEvolve _dataFeatureCardEvolve;

		public event Action<IDataEventCardEvolve> OnCardEvolve
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnCardEvolve(IEventBase eventBase)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public UniTask CardEvolve(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices)
		{
			throw null;
		}

		public bool IsCardReadyToEvolve(IDeckCard card)
		{
			throw null;
		}

		public List<ICardBase> GetAllSacrificeCards(IDeckCard card)
		{
			throw null;
		}

		public IEvolveCard GetEvolveCard(ConfigEnums.ResourceType resourceType, int rarity, int amount)
		{
			throw null;
		}

		public int GetSacrificeCountForEvolve(IDeckCard card)
		{
			throw null;
		}

		public ConfigEnums.ResourceType GetEvolvePriceResourceType()
		{
			throw null;
		}

		public int GetEvolvePrice(IDeckCard card)
		{
			throw null;
		}

		public bool CheckEvolvePrice(IDeckCard card)
		{
			throw null;
		}

		public static ConfigEnums.RarityType GetEvolveSacrificeResourceRarity(ConfigEnums.ResourceType resType)
		{
			throw null;
		}

		public FeatureCardEvolve()
		{
			throw null;
		}

		static FeatureCardEvolve()
		{
			throw null;
		}
	}
	public class FeatureCardLevelUp : BaseFeatureCardUpgrade, IFeatureCardLevelUp, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <CardLevelUp>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IReadOnlyList<ICardBase> sacrifices;

			public IDeckCard targetCard;

			private UniTask<CardLevelUpRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDataEventCardLevelUp> m_OnCardLevelUp;

		private static List<ConfigEnums.ResourceType> sacrificeResourceTypes;

		private DataFeatureCardLevelUp _dataFeatureCardLevelUp;

		public event Action<IDataEventCardLevelUp> OnCardLevelUp
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnCardLevelUp(IEventBase eventBase)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public UniTask CardLevelUp(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices)
		{
			throw null;
		}

		public List<ICardBase> GetAllSacrificeCards(IDeckCard card)
		{
			throw null;
		}

		public ConfigEnums.ResourceType GetLevelUpPriceResourceType()
		{
			throw null;
		}

		public int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards)
		{
			throw null;
		}

		public bool CheckLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards)
		{
			throw null;
		}

		public ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card)
		{
			throw null;
		}

		public ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp)
		{
			throw null;
		}

		public int GetExpForLevel(int level, IDeckCard card)
		{
			throw null;
		}

		public int GetExpForLevel(int level, int rank)
		{
			throw null;
		}

		public IExpCard GetExpCard(ConfigEnums.ResourceType resource, int amount)
		{
			throw null;
		}

		public int GetCardTotalExp(IDeckCard card)
		{
			throw null;
		}

		public int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard)
		{
			throw null;
		}

		public int GetExpFromSacrificeResource(IDeckCard upgradeCard, ConfigEnums.ResourceType resource)
		{
			throw null;
		}

		public FeatureCardLevelUp()
		{
			throw null;
		}

		static FeatureCardLevelUp()
		{
			throw null;
		}
	}
	public class ArenaPlayerLocalCheat : IDataModelArenaPlayer
	{
		private float[] _altarsMultipliers;

		public string Id
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int Cups
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int Rank
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int Position
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Avatar
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsDefendTime
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataTypes.Leagues League
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private IReadOnlyList<IDataModelCardClass> cardClasses
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, int> Traits
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private IReadOnlyList<IDataModelTrait> traits
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsDefendData
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsAttackData
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int DeckPowerDefend
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int HistoricalDeckPower
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool Bot
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataTypes.PlayerDifficulty Difficulty
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public long LastSyncTime
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public long TimeServer
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsSubscription
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards0
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards1
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards2
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods0
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods1
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods2
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public void LoadDecks(IReadOnlyList<string> deckIds, IReadOnlyList<NetworkPlayerDeck> decks)
		{
			throw null;
		}

		public float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType)
		{
			throw null;
		}

		public int GetTraitLevel(IConfigCard card, string cardId)
		{
			throw null;
		}

		public bool Equals(IDataModelArenaPlayer other)
		{
			throw null;
		}

		public ArenaPlayerLocalCheat()
		{
			throw null;
		}

		public ArenaPlayerLocalCheat(IDataModelArenaPlayer other)
		{
			throw null;
		}

		public void UpdateCardsDefendData(IReadOnlyList<IDataModelCard> cards)
		{
			throw null;
		}

		public void ValidateData()
		{
			throw null;
		}
	}
	public class CheatsRemoteConfigOverwrite : INotifyPropertyChanged
	{
		private PropertyChangedEventHandler m_PropertyChanged;

		public int RemoteConfigOverwriteId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string RemoteConfigOverwriteName
		{
			get
			{
				throw null;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public CheatsRemoteConfigOverwrite()
		{
			throw null;
		}
	}
	public class DebugLabelDrawer : MonoBehaviour
	{
		private abstract class Drawer
		{
			public abstract void Draw(Action<IPoolElement, string> drawAction);

			protected Drawer()
			{
				throw null;
			}
		}

		private class Drawer<T> : Drawer where T : IPoolElement
		{
			private IAssets _assets;

			private Func<T, string> _labelFunction;

			public Drawer(IAssets assets, Func<T, string> labelFunction)
			{
				throw null;
			}

			public override void Draw(Action<IPoolElement, string> drawAction)
			{
				throw null;
			}
		}

		private Texture2D _backgroundTexture;

		private Texture2D _transparentTexture;

		private readonly Dictionary<Type, Drawer> _drawers;

		private void Awake()
		{
			throw null;
		}

		public void AddTypeForDrawer<T>(Func<T, string> labelFunction) where T : IPoolElement
		{
			throw null;
		}

		public void RemoveTypeForDrawer<T>() where T : IPoolElement
		{
			throw null;
		}

		private void OnGUI()
		{
			throw null;
		}

		private void DrawLabel(IPoolElement poolElement, string label)
		{
			throw null;
		}

		public DebugLabelDrawer()
		{
			throw null;
		}
	}
	public sealed class FeatureCheats : FeatureBase, IFeatureCheats, IFeature, INotifyPropertyChanged
	{
		private PropertyChangedEventHandler m_PropertyChanged;

		public bool IsTestNotification
		{
			get
			{
				throw null;
			}
		}

		public bool IsClickObjectEnable
		{
			get
			{
				throw null;
			}
		}

		public bool IsUseFuseWithoutCards
		{
			get
			{
				throw null;
			}
		}

		public List<string> SelectedCards
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string SelectedGod
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool ShowPowersInfoDebug
		{
			get
			{
				throw null;
			}
		}

		public bool OverrideNetworkMode
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool OverrideNakamaSettings
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkMode NetworkMode
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string NakamaScheme
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string NakamaServerAddress
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string NakamaServerKey
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int NakamaServerPort
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string EnemyGuildId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string WarId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsCopyDeckButtonsActive
		{
			get
			{
				throw null;
			}
		}

		public bool ShowPower
		{
			get
			{
				throw null;
			}
		}

		public int GuildShard
		{
			get
			{
				throw null;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public void AddOffers(List<string> ids)
		{
			throw null;
		}

		public void ShowDebugPanel()
		{
			throw null;
		}

		public void x5()
		{
			throw null;
		}

		public void SkipTutorial()
		{
			throw null;
		}

		public void SetRank(int rank)
		{
			throw null;
		}

		public void SetCups(int cups)
		{
			throw null;
		}

		public void AddResource(ConfigEnums.ResourceType resourceType, int resourceCount)
		{
			throw null;
		}

		public IDataModelArenaPlayer ChangeArenaPlayerCardsDefend(IDataModelArenaPlayer dataPlayer, IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		public IArenaPlayerCheatConverter GetArenaPlayerCheatConverter()
		{
			throw null;
		}

		public FeatureCheats()
		{
			throw null;
		}
	}
	public class FeatureAutoEquipDeck : FeatureBase, IFeatureAutoEquipDeck, IFeature
	{
		private class DeckState
		{
			public bool IsGodsDeck;

			public IDeckCard PreviousLeaderCard;

			public IReadOnlyList<IDeckCard> PreviousAcolyteCards;

			public IDeckCard NextLeaderCard;

			public IReadOnlyList<IDeckCard> NextAcolyteCards;

			public (Dictionary<DeckCardEquipUnEquip, List<string>>, List<string>) DiffNextCardsIds
			{
				get
				{
					throw null;
				}
			}

			public (Dictionary<DeckCardEquipUnEquip, List<string>>, List<string>) DiffPreviousCardsIds
			{
				get
				{
					throw null;
				}
			}

			private (Dictionary<DeckCardEquipUnEquip, List<string>>, List<string>) GetDiff(IDeckCard previousLeaderCard, IReadOnlyList<IDeckCard> previousAcolyteCards, IDeckCard nextLeaderCard, IReadOnlyList<IDeckCard> nextAcolyteCards)
			{
				throw null;
			}

			public DeckState()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AutoEquipDeck>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureAutoEquipDeck <>4__this;

			public string deckId;

			public IReadOnlyList<string> availableTags;

			public CancellationToken token;

			private ConfigEnums.DeckType <deckType>5__2;

			private bool <isGodsDeck>5__3;

			private DeckState <deckState>5__4;

			private List<IDeckCard> <allNextCards>5__5;

			private List<string> <allNextCardIds>5__6;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AutoEquipEquipments>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public bool isGodsDeck;

			public FeatureAutoEquipDeck <>4__this;

			public IReadOnlyList<string> cardIds;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UndoAutoEquipDeck>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureAutoEquipDeck <>4__this;

			public string deckId;

			public CancellationToken token;

			private DeckState <deckState>5__2;

			private List<string> <allNextCardIds>5__3;

			private ConfigEnums.DeckType <deckType>5__4;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UndoAutoEquipEquipments>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public bool isGodsDeck;

			public FeatureAutoEquipDeck <>4__this;

			public IEnumerable<string> cardIds;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<string> m_OnAutoEquipDeck;

		private IFeatureDecks _featureDecks;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureApplication _featureApplication;

		private IFeaturePreBattleWindows _featurePreBattleWindows;

		private IFeatureEquipmentCollection _featureEquipmentCollection;

		private IFeatureGuildWar _featureGuildWar;

		private IFeatureGuildBoss _featureGuildBoss;

		private IFeatureSparringPit _featureSparringPit;

		private IFeatureGods _featureGods;

		private IFeatureGodsDecks _featureGodsDecks;

		private DataFeatureRank _dataFeatureRank;

		private readonly Dictionary<string, DeckState> _decksState;

		public event Action<string> OnAutoEquipDeck
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private int GetDeckCapacity(bool isGodsDeck)
		{
			throw null;
		}

		private ConfigEnums.CardTypes GetLeaderType(bool isGodsDeck)
		{
			throw null;
		}

		private ConfigEnums.CardTypes GetAcolyteType(bool isGodsDeck)
		{
			throw null;
		}

		private IDeckCard GetLeaderCard(string deckId, bool isGodsDeck)
		{
			throw null;
		}

		private IReadOnlyList<IDeckCard> GetAcolyteCards(string deckId, bool isGodsDeck)
		{
			throw null;
		}

		private void OnCardChangedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private IEnumerable<IDeckCard> GetFreeCards(ConfigEnums.DeckType deckType, IReadOnlyList<string> availableTags)
		{
			throw null;
		}

		private BigNumber GetCardPower(IDeckCard card)
		{
			throw null;
		}

		public ConfigEnums.AutoEquipState GetAutoEquipState(string deckId, IReadOnlyList<string> availableTags)
		{
			throw null;
		}

		private bool HasNoLeaderCard(IDeckCard leaderCard, IEnumerable<IDeckCard> freeCards, bool isGod)
		{
			throw null;
		}

		private bool HasNoPowerfulCards(IDeckCard leaderCard, IReadOnlyList<IDeckCard> acolyteCards, IEnumerable<IDeckCard> freeCards, bool isGod)
		{
			throw null;
		}

		private bool HasAlertState(IDeckCard leaderCard, IReadOnlyCollection<IDeckCard> acolyteCards, IEnumerable<IDeckCard> freeCards, bool isGod)
		{
			throw null;
		}

		private DeckState CalculateDeckState(IDeckCard previousLeaderCard, IReadOnlyList<IDeckCard> previousUnitCards, IEnumerable<IDeckCard> freeCards, bool isGod)
		{
			throw null;
		}

		public UniTask AutoEquipDeck(string deckId, IReadOnlyList<string> availableTags, CancellationToken token)
		{
			throw null;
		}

		private void RemoveIsNewFromCards(IEnumerable<IDeckCard> allCardsIds, bool isGodsDeck)
		{
			throw null;
		}

		private void SendAutoEquipEvent(string deckId, ConfigEnums.DeckType deckType, DeckState deckState)
		{
			throw null;
		}

		private UniTask AutoEquipEquipments(IReadOnlyList<string> cardIds, bool isGodsDeck, CancellationToken token)
		{
			throw null;
		}

		public UniTask UndoAutoEquipDeck(string deckId, CancellationToken token)
		{
			throw null;
		}

		private List<string> MergeAllGodsCards(string altar, List<string> gods)
		{
			throw null;
		}

		private void SendUndoAutoEquipEvent(string deckId, ConfigEnums.DeckType deckType, DeckState deckState)
		{
			throw null;
		}

		private UniTask UndoAutoEquipEquipments(IEnumerable<string> cardIds, bool isGodsDeck, CancellationToken token)
		{
			throw null;
		}

		public void ResetDeck(string deckId)
		{
			throw null;
		}

		public void ResetAllDecks()
		{
			throw null;
		}

		public FeatureAutoEquipDeck()
		{
			throw null;
		}

		private bool <UndoAutoEquipEquipments>b__38_0(string cardId)
		{
			throw null;
		}
	}
	public class FeatureDecks : FeatureBase, IFeatureDecks, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <ChangeDefenceDeck>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDecks <>4__this;

			public int tab;

			public CancellationToken token;

			private UniTask<ChangeDefendDeckRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ChangeSelectedDeck>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDecks <>4__this;

			public int tab;

			public ConfigEnums.DeckType deckType;

			public CancellationToken token;

			private UniTask<ChangeSelectedDeckRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckCurrentWarDecks>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDecks <>4__this;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultDecksGet>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private UniTask<DataRequestUpdateDecks>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CopyDeck>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDecks <>4__this;

			public string sourceDeckId;

			public string targetDeckId;

			public CancellationToken token;

			private UniTask<CopyDeckRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CopyGuildWarAttackDeck>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDecks <>4__this;

			public CancellationToken token;

			private int <deckCount>5__2;

			private int <i>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <EquipUnEquipCard>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string deckSid;

			public bool isActive;

			public Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds;

			public string leaderId;

			public List<string> allUnitCardIds;

			public CancellationToken token;

			private UniTask<DeckEquipUnEquipRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ProcessSyncDecks>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDecks <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SetDecksAsync>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDecks <>4__this;

			public CancellationToken token;

			public IReadOnlyList<NetworkPlayerDeck> newDecks;

			private UniTask.Awaiter <>u__1;

			private UniTask<DataRequestUpdateDecks>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SyncDecksAsync>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureDecks <>4__this;

			public CancellationToken token;

			private List<NetworkPlayerDeck> <updateDecks>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<string> m_OnDeckChanged;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureArena _featureArena;

		private IFeatureTownHall _featureTownHall;

		private IFeatureGuilds _featureGuilds;

		private IFeatureGuildWar _featureGuildWar;

		private IFeatureGods _featureGods;

		private IFeatureGodsDecks _featureGodsDecks;

		private ILocalization _localization;

		private DataFeatureDecks _dataFeatureDecks;

		private DataFeatureCardsStats _dataFeatureCardsStats;

		private IReadOnlyList<IDeckCard> _targetDeckCards;

		private readonly Dictionary<string, (NetworkPlayerDeck, IReadOnlyList<IDataModelCard>)> _cacheDecks;

		private bool _isSetDecks;

		private bool _dirtyDecks;

		private DateTime _syncDecksTime;

		public int DeckCapacity
		{
			get
			{
				throw null;
			}
		}

		public int UnitsPoolCount
		{
			get
			{
				throw null;
			}
		}

		public int HeroesPoolCount
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDeckCard> TargetDeckCards
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string TargetDeckSId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string TargetDeckUniqId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public event Action<string> OnDeckChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnDecksChanged(IEventBase eventBase)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public string DeckIdByNumber(int number, ConfigEnums.DeckType deckType = ConfigEnums.DeckType.SimpleDeck)
		{
			throw null;
		}

		public int GetDeckCount(ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public UniTask ChangeDefenceDeck(int tab, CancellationToken token)
		{
			throw null;
		}

		public UniTask ChangeSelectedDeck(int tab, ConfigEnums.DeckType deckType, CancellationToken token)
		{
			throw null;
		}

		public UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token)
		{
			throw null;
		}

		public UniTask CopyGuildWarAttackDeck(CancellationToken token)
		{
			throw null;
		}

		public int DeckNumberByID(string deckId)
		{
			throw null;
		}

		public ConfigEnums.DeckType DeckTypeByID(string deckId)
		{
			throw null;
		}

		public string GetDeckNameShort(string deckId, bool isSingleDeck = false)
		{
			throw null;
		}

		public string GetDeckName(string deckId, bool isSingleDeck = false)
		{
			throw null;
		}

		public string GetFrozenDeckName(string deckId, bool isSingleDeck = false)
		{
			throw null;
		}

		public string GetDeckDescriptionKey(string deckId, ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public bool IsCardMatchingTag(IDeckCard card, IReadOnlyList<string> tags)
		{
			throw null;
		}

		public IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<string> availableCardTags = null)
		{
			throw null;
		}

		public IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<string> availableCardTags = null)
		{
			throw null;
		}

		public bool IsAnyCardFoil(string deckId)
		{
			throw null;
		}

		public bool IsAnyCardFoil(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		public BigNumber GetDeckPower(string deckId)
		{
			throw null;
		}

		public BigNumber GetDeckPower(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		public UniTask EquipUnEquipCard(string deckSid, bool isActive, Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds, string leaderId, List<string> allUnitCardIds, CancellationToken token)
		{
			throw null;
		}

		public bool IsDeckContainsCard(string deckSid, IDeckCard card)
		{
			throw null;
		}

		public bool IsDeckContains(string deckSid, IDeckCard card)
		{
			throw null;
		}

		public bool IsAnyDeckContains(IDeckCard card)
		{
			throw null;
		}

		public void SetDecks(IReadOnlyList<NetworkPlayerDeck> newDecks)
		{
			throw null;
		}

		public int GetFreeUnitsSlots()
		{
			throw null;
		}

		public int GetFreeHeroSlots()
		{
			throw null;
		}

		private void OnTownHallCardClassUpgraded()
		{
			throw null;
		}

		private void OnCardChanged(IDeckCard _, bool __)
		{
			throw null;
		}

		private void OnGodsCardsChanged()
		{
			throw null;
		}

		private void OnGodsCardChanged(IDeckCard card)
		{
			throw null;
		}

		private void OnArenaChanged(bool _)
		{
			throw null;
		}

		private void OnTownHallUpgraded(ConfigEnums.FractionType _)
		{
			throw null;
		}

		private void OnGuildWarsChanged()
		{
			throw null;
		}

		private void OnJoinLeaveGuild()
		{
			throw null;
		}

		private static int RemoveString(string startValue, string removeValue)
		{
			throw null;
		}

		private UniTask ProcessSyncDecks(CancellationToken token)
		{
			throw null;
		}

		private void SetNextSyncDecksTime()
		{
			throw null;
		}

		private void SyncDecksNow()
		{
			throw null;
		}

		private UniTask CheckCurrentWarDecks(CancellationToken token)
		{
			throw null;
		}

		private UniTask SyncDecksAsync(CancellationToken token)
		{
			throw null;
		}

		private void CheckSyncDeck(List<NetworkPlayerDeck> updateDecks, IDataModelDeck deckModel, ConfigEnums.DeckType deckType, string deckTypeString)
		{
			throw null;
		}

		private void AddDeckToSync(List<NetworkPlayerDeck> updateDecks, IDataModelDeck deckModel, ConfigEnums.DeckType deckType, string deckTypeString)
		{
			throw null;
		}

		private (IDataModelDeck, bool) GetDeckModel(NetworkPlayerDeck deck, List<NetworkPlayerDeck> decksSetFrozenDecks, List<(NetworkPlayerDeck, string)> setDecks)
		{
			throw null;
		}

		private UniTask SetDecksAsync(IReadOnlyList<NetworkPlayerDeck> newDecks, CancellationToken token)
		{
			throw null;
		}

		private void SetDeck(NetworkPlayerDeck deck, List<(IDataModelDeck, string)> decksSetId, List<NetworkPlayerDeck> setFrozenDecks, List<(NetworkPlayerDeck, string)> setDecks, ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		private NetworkPlayerDeck CreatePlayerDeck(IDataModelDeck deckModel, ConfigEnums.DeckType deckType, string deckTypeString)
		{
			throw null;
		}

		private string GetTraitsJson(List<string> cardIds)
		{
			throw null;
		}

		private string GetCardSkinsJson(List<string> cardIds)
		{
			throw null;
		}

		private IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deckModel)
		{
			throw null;
		}

		private IDeckCard GetDeckLeaderCard(IDataModelDeck deckModel)
		{
			throw null;
		}

		private IReadOnlyList<IDeckCard> GetDeckFull(string deckId, IReadOnlyList<string> availableCardTags = null)
		{
			throw null;
		}

		private IReadOnlyList<IDeckCard> GetDeckFull(IDataModelDeck deckModel)
		{
			throw null;
		}

		private IReadOnlyList<IDataModelCard> GetDeckCardModels(IDataModelDeck deckModel, ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public FeatureDecks()
		{
			throw null;
		}

		private bool <ProcessSyncDecks>b__73_0()
		{
			throw null;
		}

		private bool <ProcessSyncDecks>b__73_1()
		{
			throw null;
		}

		private bool <CheckCurrentWarDecks>b__76_0(NetworkGuildWarChampion c)
		{
			throw null;
		}

		private bool <SetDecksAsync>b__81_0()
		{
			throw null;
		}
	}
	public sealed class BattlePassWindowDeepLinkHandler : IDeepLinkHandler
	{
		private IFeatureBattlePass _featureBattlePass;

		public void Initialize()
		{
			throw null;
		}

		public void Handle(IReadOnlyDictionary<string, string> parameters)
		{
			throw null;
		}

		public BattlePassWindowDeepLinkHandler()
		{
			throw null;
		}
	}
	public sealed class DeepLinkDispatcher
	{
		private readonly Dictionary<string, IDeepLinkHandler> _handlers;

		private const string ACTION_OPEN = "open";

		private const string TARGET_SCREEN = "screen";

		public void Register(string key, IDeepLinkHandler handler)
		{
			throw null;
		}

		public void Dispatch(Uri uri)
		{
			throw null;
		}

		private Dictionary<string, string> ParseQueryParams(string query)
		{
			throw null;
		}

		public DeepLinkDispatcher()
		{
			throw null;
		}
	}
	public sealed class FeatureDeepLink : FeatureBase, IFeatureDeepLink, IFeature
	{
		private IFeatureTutorial _featureTutorial;

		private IFeatureMainMenu _featureMainMenu;

		private DeepLinkDispatcher _dispatcher;

		private string _pendingDeepLink;

		private HashSet<string> _lockWindows;

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void ProcessDeepLink()
		{
			throw null;
		}

		public void ProcessDeepLink(string deepLink)
		{
			throw null;
		}

		private void OnDeepLinkActivated(string url)
		{
			throw null;
		}

		private void OnAfterCloseWindow(IBaseWindow window)
		{
			throw null;
		}

		public FeatureDeepLink()
		{
			throw null;
		}

		private bool <ProcessDeepLink>b__8_0(IBaseWindow window)
		{
			throw null;
		}
	}
	public class LiveOpsWindowDeepLinkHandler : IDeepLinkHandler
	{
		private IFeatureLiveOps _featureLiveOps;

		public void Initialize()
		{
			throw null;
		}

		public void Handle(IReadOnlyDictionary<string, string> parameters)
		{
			throw null;
		}

		public LiveOpsWindowDeepLinkHandler()
		{
			throw null;
		}
	}
	public sealed class MailWindowDeepLinkHandler : IDeepLinkHandler
	{
		private IFeatureMail _featureMail;

		public void Initialize()
		{
			throw null;
		}

		public void Handle(IReadOnlyDictionary<string, string> parameters)
		{
			throw null;
		}

		public MailWindowDeepLinkHandler()
		{
			throw null;
		}
	}
	public sealed class SummonWindowDeepLinkHandler : IDeepLinkHandler
	{
		private IFeatureLiveOps _featureLiveOps;

		private IFeatureSummon _featureSummon;

		public void Initialize()
		{
			throw null;
		}

		public void Handle(IReadOnlyDictionary<string, string> parameters)
		{
			throw null;
		}

		public SummonWindowDeepLinkHandler()
		{
			throw null;
		}
	}
	public class FeatureDungeons : FeatureBase, IFeatureDungeons, IFeature
	{
		private IUI _ui;

		private IFeatureDungeonsConfigProvider _configProvider;

		private IFeatureDungeonsDataProvider _dataProvider;

		public bool IsDungeonFactionsLocked
		{
			get
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public DateTime GetFactionsDungeonShopRefreshTime()
		{
			throw null;
		}

		public int GetChapterIndex(IConfigDungeonChapter chapter)
		{
			throw null;
		}

		public IConfigDungeonChapter GetChapter(int index)
		{
			throw null;
		}

		public IReadOnlyList<IConfigDungeonChapter> GetChaptersAll()
		{
			throw null;
		}

		public IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap()
		{
			throw null;
		}

		public IConfigDungeonChapter GetChapterFactionsAll()
		{
			throw null;
		}

		public IReadOnlyList<IConfigDungeonChapter> GetChapterFactions()
		{
			throw null;
		}

		public bool IsDungeonOwnDeck(IConfigDungeonChapter chapter)
		{
			throw null;
		}

		public string GetDungeonDeckId(IConfigDungeonChapter chapter)
		{
			throw null;
		}

		public List<string> GetDungeonAllDecks()
		{
			throw null;
		}

		public void OpenDungeonNoEnergyPopUp(IConfigDungeonChapter chapter)
		{
			throw null;
		}

		public void OpenFactionDungeonsRulesPopUp()
		{
			throw null;
		}

		public void OpenDungeonHubWindow()
		{
			throw null;
		}

		public void OpenFactionDungeonShop()
		{
			throw null;
		}

		public void ShowLockedDungeonInfo(RectTransform rect)
		{
			throw null;
		}

		public bool IsAlert(bool isAllFactions)
		{
			throw null;
		}

		public void DisableAlert(bool isAllFactions)
		{
			throw null;
		}

		public FeatureDungeons()
		{
			throw null;
		}
	}
	public class FeatureDungeonsConfigProvider : IFeatureDungeonsConfigProvider
	{
		private readonly IConfig _config;

		private IConfigDungeonChapter _dungeonFactionsAll;

		private List<IConfigDungeonChapter> _chaptersForMap;

		private List<IConfigDungeonChapter> _chapterFactions;

		public FeatureDungeonsConfigProvider(IConfig config)
		{
			throw null;
		}

		public IReadOnlyList<IConfigDungeonChapter> GetChaptersAll()
		{
			throw null;
		}

		public IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap()
		{
			throw null;
		}

		public IConfigDungeonChapter GetChapterFactionsAll()
		{
			throw null;
		}

		public IReadOnlyList<IConfigDungeonChapter> GetChapterFactions()
		{
			throw null;
		}
	}
	public class FeatureDungeonsDataProvider : IFeatureDungeonsDataProvider
	{
		private readonly IData _data;

		private readonly IFeatureDungeonsConfigProvider _configProvider;

		public FeatureDungeonsDataProvider(IData data, IFeatureDungeonsConfigProvider configProvider)
		{
			throw null;
		}
	}
	public class FeatureEquipmentCollection : FeatureBase, IFeatureEquipmentCollection, IFeature
	{
		private sealed class AutoEquipmentSet
		{
			private class DataModelEquipmentComparer : IEqualityComparer<IDataModelEquipment>
			{
				public bool Equals(IDataModelEquipment x, IDataModelEquipment y)
				{
					throw null;
				}

				public int GetHashCode(IDataModelEquipment obj)
				{
					throw null;
				}

				public DataModelEquipmentComparer()
				{
					throw null;
				}
			}

			private readonly List<IDataModelEquipment>[] _equipments;

			private readonly List<IDataModelEquipment> _equipmentsBests;

			private readonly Dictionary<IDataModelEquipment, float> _scoreCache;

			private IDeckCard Card
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public IConfigSetEquipment ConfigSet
			{
				get
				{
					throw null;
				}
				private set
				{
					throw null;
				}
			}

			public float Score
			{
				get
				{
					throw null;
				}
				private set
				{
					throw null;
				}
			}

			public IReadOnlyList<IDataModelEquipment> EquipmentsBest
			{
				get
				{
					throw null;
				}
			}

			public AutoEquipmentSet()
			{
				throw null;
			}

			public void Setup(IConfigSetEquipment configSet, IDeckCard card)
			{
				throw null;
			}

			public void Clear()
			{
				throw null;
			}

			public void UpdateScore(bool fullSet, IReadOnlyList<IDataModelEquipment> selectedEquipments)
			{
				throw null;
			}

			public void SortEquipment(IReadOnlyList<IDataModelEquipment> selectedEquipments)
			{
				throw null;
			}

			public void AddEquipment(IDataModelEquipment equipment)
			{
				throw null;
			}

			public void RemoveEquipment(IDataModelEquipment equipment)
			{
				throw null;
			}

			private int ComparisonEquipment(IDataModelEquipment equipment0, IDataModelEquipment equipment1)
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AutoEquipEquipment>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string cardId;

			public FeatureEquipmentCollection <>4__this;

			public IReadOnlyList<IDataModelEquipment> autoEquipments;

			public ConfigEnums.EquipUnEquipEquipmentEventSource source;

			public CancellationToken token;

			private IDeckCard <card>5__2;

			private double <powerBefore>5__3;

			private UniTask<EquipOrUnEquipEquipmentRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AutoEquipEquipments>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IReadOnlyDictionary<string, IReadOnlyList<IDataModelEquipment>> cardsEquipments;

			public FeatureEquipmentCollection <>4__this;

			public ConfigEnums.EquipUnEquipEquipmentEventSource source;

			public CancellationToken token;

			private Dictionary<IDeckCard, IReadOnlyList<ulong>> <equipEquipments>5__2;

			private UniTask<EquipOrUnEquipEquipmentsRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <EquipUnEquipEquipment>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDataModelEquipment equipID;

			public IDataModelEquipment unEquipID;

			public string cardId;

			public bool isDestroy;

			public FeatureEquipmentCollection <>4__this;

			private UniTask<EquipOrUnEquipEquipmentRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnEquipAllEquipment>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard card;

			public CancellationToken token;

			private UniTask<EquipOrUnEquipEquipmentRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UndoAutoEquipEquipment>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string cardId;

			public FeatureEquipmentCollection <>4__this;

			public ConfigEnums.EquipUnEquipEquipmentEventSource source;

			public CancellationToken token;

			private IDeckCard <card>5__2;

			private double <powerBefore>5__3;

			private UniTask<EquipOrUnEquipEquipmentRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UndoAutoEquipEquipments>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IReadOnlyList<string> cardIds;

			public FeatureEquipmentCollection <>4__this;

			public ConfigEnums.EquipUnEquipEquipmentEventSource source;

			public CancellationToken token;

			private Dictionary<IDeckCard, IReadOnlyList<ulong>> <equipEquipments>5__2;

			private UniTask<EquipOrUnEquipEquipmentsRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IReadOnlyList<IDataModelEquipment>, IReadOnlyList<IDataModelEquipment>, string, bool, ConfigEnums.EquipUnEquipEquipmentEventSource> m_OnEquipUnEquipEquipmentChanged;

		private Action m_OnSellEquipments;

		private Action<IDataModelEquipment> m_OnRemovedNewBadgeChanged;

		private readonly Dictionary<string, IList<IDataModelEquipment>> _previousEquipments;

		private IFeatureCardCollection _featureCardCollection;

		private bool _isBlockedResetAutoEquipUndo;

		private readonly Comparison<AutoEquipmentSet> _scoreComparison;

		private AutoEquipmentSet[] _setsCache;

		public int FreeSlots
		{
			get
			{
				throw null;
			}
		}

		public bool IsFullSlots
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyCollection<IDataModelEquipment> Equipments
		{
			get
			{
				throw null;
			}
		}

		public event Action<IReadOnlyList<IDataModelEquipment>, IReadOnlyList<IDataModelEquipment>, string, bool, ConfigEnums.EquipUnEquipEquipmentEventSource> OnEquipUnEquipEquipmentChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnSellEquipments
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<IDataModelEquipment> OnRemovedNewBadgeChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void InvokeEquipUnEquipEquipmentChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeSellEquipments()
		{
			throw null;
		}

		private void InvokeOnRemovedNewBadgeChanged(IEventBase eventBase)
		{
			throw null;
		}

		public void RemoveNewEquipmentBadge(IDataModelEquipment equipment)
		{
			throw null;
		}

		public UniTask EquipUnEquipEquipment(IDataModelEquipment equipID, IDataModelEquipment unEquipID, string cardId, bool isDestroy)
		{
			throw null;
		}

		private void RemoveExistEquipment(IDataModelEquipment equipment)
		{
			throw null;
		}

		public UniTask UndoAutoEquipEquipment(string cardId, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token)
		{
			throw null;
		}

		public UniTask UndoAutoEquipEquipments(IReadOnlyList<string> cardIds, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token)
		{
			throw null;
		}

		public void ResetAutoEquipUndo()
		{
			throw null;
		}

		public void ResetAutoEquipUndo(string cardId)
		{
			throw null;
		}

		public bool CanAutoEquipUndo(string cardId)
		{
			throw null;
		}

		private IReadOnlyList<IDataModelEquipment> FindAutoEquipCards(IDeckCard card, IReadOnlyCollection<IDataModelEquipment> equipments)
		{
			throw null;
		}

		public bool CanAutoEquipBest(string cardId, out IReadOnlyList<IDataModelEquipment> autoEquipments)
		{
			throw null;
		}

		public bool CanAutoEquipBestInEmptySlots(IReadOnlyList<string> cardIds, out Dictionary<string, IReadOnlyList<IDataModelEquipment>> autoEquipments)
		{
			throw null;
		}

		public UniTask AutoEquipEquipment(string cardId, IReadOnlyList<IDataModelEquipment> autoEquipments, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token)
		{
			throw null;
		}

		public UniTask AutoEquipEquipments(IReadOnlyDictionary<string, IReadOnlyList<IDataModelEquipment>> cardsEquipments, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token)
		{
			throw null;
		}

		public IReadOnlyList<IConfigSetEquipment> GetAllSetsInfo()
		{
			throw null;
		}

		public IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card)
		{
			throw null;
		}

		public IReadOnlyList<(string, List<IDataModelEquipment>)> GetAllSetsEquipmentsInCard(IDeckCard card)
		{
			throw null;
		}

		public IConfigSetEquipment GetSetConfig(string setId)
		{
			throw null;
		}

		public bool IsCardSlotUnLocked(IDeckCard card, EquipmentSlot slot)
		{
			throw null;
		}

		public IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(string cardId)
		{
			throw null;
		}

		public IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(IDeckCard card)
		{
			throw null;
		}

		public UniTask UnEquipAllEquipment(IDeckCard card, CancellationToken token)
		{
			throw null;
		}

		public int GetSellPriceEquipment(IDataModelEquipment equipment)
		{
			throw null;
		}

		public void SellEquipments(List<IDataModelEquipment> equipments)
		{
			throw null;
		}

		public bool IsNotStackSetEffects(IDeckCard card, IDataModelEquipment equipment, out string tag)
		{
			throw null;
		}

		public bool IsNotHeroSetEffects(IDeckCard card, string tag)
		{
			throw null;
		}

		public string GetAttributeShortName(IDataModelEquipment equipment, IDataModelEquipmentAttribute attribute)
		{
			throw null;
		}

		public string GetIconName(IDataModelEquipment dataEquipment)
		{
			throw null;
		}

		public string GetSetIconName(IDataModelEquipment dataEquipment)
		{
			throw null;
		}

		public Color GetSetColor(IDataModelEquipment dataEquipment)
		{
			throw null;
		}

		public string GetSetName(IDataModelEquipment dataEquipment)
		{
			throw null;
		}

		public FeatureEquipmentCollection()
		{
			throw null;
		}
	}
	public class FeatureLevelUpEquipment : FeatureBase, IFeatureLevelUpEquipment, IFeature
	{
		private Action<IDataLevelUpEquipmentChanged> m_OnLevelUpEquipmentChanged;

		public EUpgradeOption UpgradeOption
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public event Action<IDataLevelUpEquipmentChanged> OnLevelUpEquipmentChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void InvokeOnLevelUpEquipmentChanged(IEventBase eventBase)
		{
			throw null;
		}

		public void LevelUpEquipment(ulong equipmentId, string cardId, EUpgradeOption upgradeOption)
		{
			throw null;
		}

		public float GetMaxPrimaryStatEquipment(IDataModelEquipment equipment)
		{
			throw null;
		}

		public float GetMaxPrimaryStatEquipment(int rank, EquipmentSlot slot, EquipmentAttributeType type)
		{
			throw null;
		}

		public int GetPriceLevelUpEquipment(IDataModelEquipment equipment)
		{
			throw null;
		}

		public float GetLevelUpEquipmentValue(IDataModelEquipment equipment)
		{
			throw null;
		}

		public bool IsCanLevelUpForCoins(IDataModelEquipment equipment)
		{
			throw null;
		}

		public bool IsEquipementAtMaxLevel(IDataModelEquipment equipment)
		{
			throw null;
		}

		public int AttributeLevelUnlock(IDataModelEquipment equipment, int attributeIndex)
		{
			throw null;
		}

		public IDataModelEquipment GetEquipmentUpgradeLevel(IDataModelEquipment equipment, int level)
		{
			throw null;
		}

		public string GetChanceKey(IDataModelEquipment equipment)
		{
			throw null;
		}

		public FeatureLevelUpEquipment()
		{
			throw null;
		}
	}
	public class FeatureAlerts : FeatureBase, IFeatureAlerts, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <OnPlayerRankChangedAsync>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureAlerts <>4__this;

			public int rank;

			public CancellationToken token;

			private int <i>5__2;

			private ConfigEnums.LockFeature <lockFeature>5__3;

			private bool <isFeatureLock>5__4;

			private UniTask<DataRequestSetNewFeatureState>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnChanged;

		private bool _isDirty;

		private readonly Dictionary<AlertType, int> _alertCounters;

		private readonly Dictionary<string, int> _alertCountersByStringId;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureTownHall _featureTownHall;

		private IFeatureGuilds _featureGuilds;

		private IFeatureGuildChat _featureGuildChat;

		private IFeatureArena _featureArena;

		private IFeatureGods _featureGods;

		private IFeaturePlayer _featurePlayer;

		private IFeatureMissions _featureMissions;

		private IFeatureGuildBoss _featureGuildBoss;

		private IFeatureGuildWar _featureGuildWar;

		private IFeatureFragmentSummon _featureFragmentSummon;

		private IFeatureCodex _featureCodex;

		private IFeatureBattlePass _featureBattlePass;

		private IFeatureCardClasses _featureCardClasses;

		private IFeatureCardLevelCap _featureCardLevelCap;

		private IFeatureCardConverter _featureCardConverter;

		private IFeatureShopPacks _featureShopPacks;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureDungeons _featureDungeons;

		private DataFeatureRank _dataFeatureRank;

		public event Action OnChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void Setup()
		{
			throw null;
		}

		private void EventResourceChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void OnCompleteMiniGames(bool isVictory)
		{
			throw null;
		}

		private void OnPlayerRankChanged(int rank)
		{
			throw null;
		}

		private UniTask OnPlayerRankChangedAsync(int rank, CancellationToken token)
		{
			throw null;
		}

		public int GetAlertCount(AlertType alertType)
		{
			throw null;
		}

		public void OnGuildAnnouncementChanged(string message)
		{
			throw null;
		}

		public int GetAlertCount(string alertName)
		{
			throw null;
		}

		public void UpdateAlert()
		{
			throw null;
		}

		public void OpenFeature(ConfigEnums.LockFeature lockFeature)
		{
			throw null;
		}

		public void OnSummonPanelTap(AlertType alertType)
		{
			throw null;
		}

		private void SetCounter(AlertType alertType, int count)
		{
			throw null;
		}

		private void Validate()
		{
			throw null;
		}

		private void ShopPackChanged()
		{
			throw null;
		}

		private void ShopBankChanged()
		{
			throw null;
		}

		private void ShopGemsChanged()
		{
			throw null;
		}

		private void ShopTabOffersChanged()
		{
			throw null;
		}

		private void UpdateCardsCounter()
		{
			throw null;
		}

		private void UpdateSummonCounter()
		{
			throw null;
		}

		private void UpdateGodsSummonCounter()
		{
			throw null;
		}

		private void UpdateGodsDeckBuilderCounter()
		{
			throw null;
		}

		private void UpdateArenaCounter()
		{
			throw null;
		}

		private void UpdateQuestsCounter()
		{
			throw null;
		}

		private void UpdateChallengesCounter()
		{
			throw null;
		}

		private void UpdateMissionsCounter()
		{
			throw null;
		}

		private void UpdateGrowthFundCampaignCounter()
		{
			throw null;
		}

		private void UpdateGrowthFundRankCounter()
		{
			throw null;
		}

		private void UpdateGrowthFundTowerCounter()
		{
			throw null;
		}

		private void UpdateGrowthFundDailyReward()
		{
			throw null;
		}

		private void UpdateGrowthFundCounter(DataTypes.OfferDisplayArea displayArea, AlertType alertType)
		{
			throw null;
		}

		private void UpdateGuildQuestsCounter()
		{
			throw null;
		}

		private void UpdateRewardsCounter()
		{
			throw null;
		}

		private void UpdateTownHallCardClassesCounter()
		{
			throw null;
		}

		private void UpdateTownHallCardLevelCounter()
		{
			throw null;
		}

		private void UpdateTownHallCounter()
		{
			throw null;
		}

		private void UpdateTowerCounter()
		{
			throw null;
		}

		private void UpdateMarketCounter()
		{
			throw null;
		}

		private void GemMineChanged()
		{
			throw null;
		}

		private void SparringPitChanged()
		{
			throw null;
		}

		private void TownHallFactionsChanged()
		{
			throw null;
		}

		private void FuseChanged()
		{
			throw null;
		}

		private void FragmentSummonChanged()
		{
			throw null;
		}

		private void DungeonsChanged()
		{
			throw null;
		}

		private void MailChanged()
		{
			throw null;
		}

		private void LiveOpsChanged()
		{
			throw null;
		}

		private void BattlePuzzleChanged()
		{
			throw null;
		}

		private void WheelOfFortuneChanged()
		{
			throw null;
		}

		private void GuildsChanged()
		{
			throw null;
		}

		private void UpdateGuildShopAlert()
		{
			throw null;
		}

		private void UpdateGuildBossAlert()
		{
			throw null;
		}

		private void UpdateGuildChatAlert()
		{
			throw null;
		}

		private void UpdateGuildChatUnreadAlert()
		{
			throw null;
		}

		private int UpdateGuildWarsNewWarAlert()
		{
			throw null;
		}

		private int UpdateGuildWarsNextDefenseAlert()
		{
			throw null;
		}

		private void UpdateGuildWarsRewardsAlert()
		{
			throw null;
		}

		private void UpdateCodexCardsCounter()
		{
			throw null;
		}

		private void UpdateCodexCardsRewardsCounter()
		{
			throw null;
		}

		private void UpdateCodexProgressRewardsCounter()
		{
			throw null;
		}

		private void UpdateBattlePassCounter()
		{
			throw null;
		}

		private void UpdateBattlePassTournamentAlert()
		{
			throw null;
		}

		private void UpdateFoodConverterAlert()
		{
			throw null;
		}

		private void TimerUpdatedHandler()
		{
			throw null;
		}

		private void SupportMessageChanged()
		{
			throw null;
		}

		private void ShopAlertChanged()
		{
			throw null;
		}

		public FeatureAlerts()
		{
			throw null;
		}

		private void <OnInitialized>b__26_0(IDeckCard arg1, bool arg2)
		{
			throw null;
		}

		private void <OnInitialized>b__26_1(ConfigEnums.ShopTabs x)
		{
			throw null;
		}

		private void <OnInitialized>b__26_2(string x)
		{
			throw null;
		}

		private void <OnInitialized>b__26_3(string s, int s1, string arg3)
		{
			throw null;
		}

		private void <OnInitialized>b__26_4(IDataModelLetter l)
		{
			throw null;
		}

		private void <OnInitialized>b__26_5(string s)
		{
			throw null;
		}

		private void <OnInitialized>b__26_6(IFeatureTutorialStage x)
		{
			throw null;
		}

		private void <OnInitialized>b__26_7(IFeatureTutorialStage x)
		{
			throw null;
		}

		private void <OpenFeature>b__37_0(DataRequestSetNewFeatureState _)
		{
			throw null;
		}
	}
	internal class FeatureAnalytics : FeatureBase, IFeatureAnalytics
	{
		private IFeatureCardCollection _featureCardCollection;

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void EventCardSkinSelectedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardSkinResetHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardSkinUpgradedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardSkinAssignedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardSkinAddedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardTraitifyHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardLevelCapUpgradedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventTownHallCardClassUpgradedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventDeckCreatedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGodsCardCollectedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGodsCardUpgradedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardFoilResetHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardFoilLevelPurchasedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGuildWarRewardClaimedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGuildBossChestUnlockedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGuildBossDifficultyUnlockedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGuildBossChestClaimedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGuildShopItemPurchasedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGuildShopChangedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGuildQuestRewardCollectedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventMoneyBoxChangedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventRewardedVideoSkippedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventTimeReducedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventCardXpChangedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventArenaRewardClaimedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventArenaSeasonCompletedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventArenaSeasonStartedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventMakeFoilCardHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventGainStarsHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventPlayerNameChangedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventAdRewardsBattleRewardShowedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventLiveOpsLootClaimHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventCheatDetectedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void DataEventArenaMilestoneCollected(IEventBase eventBase)
		{
			throw null;
		}

		private void EventCardCollectionLimitReached(IEventBase eventBase)
		{
			throw null;
		}

		private void EventMarketItemPurchasedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventLiveOpsGetLoot(IEventBase eventBase)
		{
			throw null;
		}

		private void EventLevelUpHandler()
		{
			throw null;
		}

		private void AnalyticsEventCustomHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventClaimMissionRewardHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void ClaimDailyRewardEventHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void ClaimActivityRewardEventHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventShopPackPurchaseHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventArenaHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventMarketSlotPurchasedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventMarketLootRefreshHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventGemMineUpgradedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventSummonLiveOpsChangedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventFuseHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventWheelOfFortuneSpin(IEventBase eventBase)
		{
			throw null;
		}

		private void EventEventTempleRaidingHandler(IEventBase eventBase)
		{
			throw null;
		}

		public FeatureAnalytics()
		{
			throw null;
		}
	}
	public class FeatureAutoGrinding : FeatureBase, IFeatureAutoGrinding, IFeature
	{
		private sealed class <>c__DisplayClass62_0
		{
			public bool full;

			public FeatureAutoGrinding <>4__this;

			public string place;

			public <>c__DisplayClass62_0()
			{
				throw null;
			}

			internal IBaseWindow <StartBattle>g__OnShow|0()
			{
				throw null;
			}

			internal bool <StartBattle>b__1()
			{
				throw null;
			}

			internal bool <StartBattle>b__2()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CampaignInstantBattles>d__88 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureAutoGrinding <>4__this;

			public int count;

			public CancellationToken token;

			private CampaignFinishBattleRequest <campaignFinishBattleRequest>5__2;

			private UniTask<CampaignFinishBattleRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <DungeonsInstantBattles>d__89 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureAutoGrinding <>4__this;

			public int count;

			public CancellationToken token;

			private DungeonsFinishBattleRequest <dungeonsFinishBattleRequest>5__2;

			private UniTask<DungeonsFinishBattleRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <InstantBattles>d__86 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureAutoGrinding <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartBattle>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public bool full;

			public FeatureAutoGrinding <>4__this;

			public string place;

			public bool isUI;

			public CancellationToken token;

			private <>c__DisplayClass62_0 <>8__1;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartGrinding>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureAutoGrinding <>4__this;

			public bool full;

			public bool isUI;

			public CancellationToken token;

			public string place;

			private AutoGrindingBattleRequest <request>5__2;

			private UniTask<AutoGrindingBattleRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryAutoRefillStamina>d__74 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureAutoGrinding <>4__this;

			public IFeaturePreBattleWindows featurePreBattleWindows;

			public int staminaCost;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryStartGrinding>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<int> <>t__builder;

			public bool full;

			public FeatureAutoGrinding <>4__this;

			public CancellationToken token;

			public bool isUI;

			private int <staminaCost>5__2;

			private UniTask.Awaiter <>u__1;

			private IConfigDungeonChapter <chapter>5__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureBattle _featureBattle;

		private IFeaturePreBattleWindows _featurePreBattleWindows;

		private IFeatureApplication _featureApplication;

		private IFeatureShopPacks _featureShopPacks;

		private IFeatureDecks _featureDecks;

		private IFeatureRewards _featureRewards;

		private IFeatureAdInterstitial _featureAdInterstitial;

		private IFeatureCampaign _featureCampaign;

		private IFeatureDungeons _featureDungeons;

		private bool _waitAdInterstitial;

		private static readonly List<int> BaseEquipmentsRankParams;

		private bool _dontStopFightIfDefeat;

		private bool _dontStopFightIfMaxLevel;

		private bool _autoRefillStamina;

		private readonly List<int> _equipmentsRankParams;

		private int _battleSettingCount;

		private int _battleCount;

		private int _battleCompleteCount;

		private int _battleWinsCount;

		private int _battleLosesCount;

		private readonly List<IDeckCard> _cards;

		private readonly List<IDataModelItem> _levelLoot;

		private readonly Dictionary<string, ICardLevelProgress> _cardUpgradeProgresses;

		public AutoGrindingState State
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsActiveGrindingState
		{
			get
			{
				throw null;
			}
		}

		public bool DontStopFightIfDefeat
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontStopFightIfMaxLevel
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool AutoRefillStamina
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int BattleSettingCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int BattleCount
		{
			get
			{
				throw null;
			}
		}

		public int BattleCompleteCount
		{
			get
			{
				throw null;
			}
		}

		public int BattleWinsCount
		{
			get
			{
				throw null;
			}
		}

		public int BattleLosesCount
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> EquipmentsRankParams
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDeckCard> Cards
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> LevelLoot
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, ICardLevelProgress> CardUpgradeProgresses
		{
			get
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public bool StateEquipmentsRankParam(int param)
		{
			throw null;
		}

		private void NormalizeBattleSettingCount()
		{
			throw null;
		}

		public void SetEquipmentsRankParams(int param)
		{
			throw null;
		}

		public void SetEquipmentsRankParamsMin()
		{
			throw null;
		}

		public void SetEquipmentsRankParamsMax()
		{
			throw null;
		}

		public void ResetParameters()
		{
			throw null;
		}

		public int GetSkipTicketCount()
		{
			throw null;
		}

		public int GetStaminaCount()
		{
			throw null;
		}

		public int GetStaminaCostByMode()
		{
			throw null;
		}

		public int GetFullStaminaCostByMode(int battleCount)
		{
			throw null;
		}

		public bool IsPossibleStart()
		{
			throw null;
		}

		public UniTask<int> TryStartGrinding(bool full, bool isUI, CancellationToken token)
		{
			throw null;
		}

		private UniTask StartGrinding(string place, bool full, bool isUI, CancellationToken token)
		{
			throw null;
		}

		private UniTask StartBattle(string place, bool full, bool isUI, CancellationToken token)
		{
			throw null;
		}

		private void OnAfterInterstitial()
		{
			throw null;
		}

		private void StartGrinding()
		{
			throw null;
		}

		private void FinishGrinding()
		{
			throw null;
		}

		public List<IDataModelItem> AutoSellEquipment(IReadOnlyList<IDataModelItem> loot, IReadOnlyList<int> itemRanks)
		{
			throw null;
		}

		private void OnAutoGrindingResult()
		{
			throw null;
		}

		public void TryContinueGrinding(bool isShowStateWindow = true)
		{
			throw null;
		}

		public void TryStopGrinding()
		{
			throw null;
		}

		public void TryCancelGrindingOnClickAutoPlay()
		{
			throw null;
		}

		public void OnBattleVictory()
		{
			throw null;
		}

		public void OnBattleDefeat()
		{
			throw null;
		}

		public void TryCancelGrindingOnAllCardMaxLevel()
		{
			throw null;
		}

		private UniTask TryAutoRefillStamina(IFeaturePreBattleWindows featurePreBattleWindows, int staminaCost, CancellationToken token)
		{
			throw null;
		}

		public void SaveBattleData(IReadOnlyList<IDataModelItem> loot, CampaignFinishBattleRequest request)
		{
			throw null;
		}

		public void SaveBattleData(DungeonsFinishBattleRequest request)
		{
			throw null;
		}

		public UniTask InstantBattles(CancellationToken token)
		{
			throw null;
		}

		private void SaveBattleCardUpgradeProgresses(Dictionary<string, ICardLevelProgress> progresses)
		{
			throw null;
		}

		private UniTask CampaignInstantBattles(int count, CancellationToken token)
		{
			throw null;
		}

		private UniTask DungeonsInstantBattles(int count, CancellationToken token)
		{
			throw null;
		}

		private IReadOnlyList<IDeckCard> GetSelectDeckCards()
		{
			throw null;
		}

		private void SendSkipBattleStart()
		{
			throw null;
		}

		public FeatureAutoGrinding()
		{
			throw null;
		}

		static FeatureAutoGrinding()
		{
			throw null;
		}
	}
	public abstract class FeatureBase : IFeature
	{
		protected IConfig config
		{
			get
			{
				throw null;
			}
		}

		protected IDataPlayer player
		{
			get
			{
				throw null;
			}
		}

		protected ILocalization localization
		{
			get
			{
				throw null;
			}
		}

		public virtual void OnInitialized()
		{
			throw null;
		}

		public virtual void OnDispose()
		{
			throw null;
		}

		public virtual T GetFeatureConfigProvider<T>() where T : class
		{
			throw null;
		}

		protected FeatureBase()
		{
			throw null;
		}
	}
	public class FeatureCodex : FeatureBase, IFeatureCodex, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <ClaimReward>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public FeatureCodex <>4__this;

			public string cardId;

			public CancellationToken token;

			private ClaimRewardCardRequest <request>5__2;

			private UniTask<ClaimRewardCardRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <MarkAsSeen>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string cardId;

			public CancellationToken token;

			public Action action;

			private UniTask<RemoveNewFoundCardBadgeRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RefreshFoundCards>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureCodex <>4__this;

			public CancellationToken token;

			private UniTask<RefreshFoundCardsRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnCodexChanged;

		private IFeatureMissions _featureMissions;

		private IFeatureTimer _featureTimer;

		private DataFeatureCodex _dataFeatureCodex;

		private readonly Dictionary<ConfigEnums.FractionType, List<IConfigCard>> _cardsDict;

		private DateTime _cacheUpdateTime;

		private List<IConfigCard> _allCards;

		public event Action OnCodexChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void InvokeOnCodexChanged()
		{
			throw null;
		}

		public UniTask<bool> RefreshFoundCards(CancellationToken token)
		{
			throw null;
		}

		public int GetFoundCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
		{
			throw null;
		}

		public int GetNewCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
		{
			throw null;
		}

		public IEnumerable<IDataModelMission> GetProgressMissionsToCollect()
		{
			throw null;
		}

		public int GetNotClaimRewardCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
		{
			throw null;
		}

		public int GetTotalCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
		{
			throw null;
		}

		public IEnumerable<IConfigCard> GetAllCards()
		{
			throw null;
		}

		public IEnumerable<IConfigCard> GetCardsByFraction(ConfigEnums.FractionType fraction)
		{
			throw null;
		}

		public bool IsCardFound(string cardId)
		{
			throw null;
		}

		public bool IsCardNew(string cardId)
		{
			throw null;
		}

		public UniTask MarkAsSeen(string cardId, Action action, CancellationToken token)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCardReward(string cardId)
		{
			throw null;
		}

		public bool IsCardReward(string cardId)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<IDataModelItem>> ClaimReward(string cardId, CancellationToken token)
		{
			throw null;
		}

		private void CheckCache()
		{
			throw null;
		}

		public FeatureCodex()
		{
			throw null;
		}
	}
	public class FeatureCollection : IFeatureCollection, IModuleInitialize, IModule, IModuleUpdate, IModuleLateUpdate, IModuleOnApplicationPause2, IModuleOnApplicationResume, IModuleDestroy
	{
		[StructLayout((LayoutKind)3)]
		private struct <OnApplicationResume>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureCollection <>4__this;

			public CancellationToken token;

			private List<IFeature>.Enumerator <>7__wrap1;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private bool _isInitialized;

		private Action m__onInitialized;

		private Action<IFeature> m__onFeatureAdded;

		private readonly List<IFeature> _featuresList;

		private readonly Dictionary<Type, IFeature> _featuresCache;

		public IReadOnlyList<IFeature> FeaturesList
		{
			get
			{
				throw null;
			}
		}

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public event Action OnInitialized
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private event Action _onInitialized
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private event Action<IFeature> _onFeatureAdded
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public T GetFeature<T>() where T : IFeature
		{
			throw null;
		}

		public UniTask<T> GetFeatureAsync<T>() where T : IFeature
		{
			throw null;
		}

		private void AddFeature(IFeature feature)
		{
			throw null;
		}

		public FeatureCollection()
		{
			throw null;
		}

		public void OnInitialize()
		{
			throw null;
		}

		public void OnLateUpdate()
		{
			throw null;
		}

		public void OnUpdate(float deltaTime)
		{
			throw null;
		}

		public UniTask OnApplicationResume(CancellationToken token)
		{
			throw null;
		}

		public void OnApplicationPause()
		{
			throw null;
		}

		public void OnDestroy()
		{
			throw null;
		}
	}
	internal sealed class FeatureEvents : FeatureBase, IFeatureEvents, IFeature
	{
		public string CurrentEvent
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int CurrentEventBattle
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public FeatureEvents()
		{
			throw null;
		}
	}
	public class FeatureLuckyBoard : FeatureBase, IFeatureLuckyBoard, IFeature
	{
		private class LuckyBoardItemView : IGameItemWeight
		{
			public float Weight
			{
				get
				{
					throw null;
				}
				private set
				{
					throw null;
				}
			}

			public IDataLootConfig Item
			{
				get
				{
					throw null;
				}
			}

			public void SetWeight(float newWeight)
			{
				throw null;
			}

			public LuckyBoardItemView(IGameItemWeight data)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass22_0
		{
			public FeatureLuckyBoard <>4__this;

			public int rewardId;

			public <>c__DisplayClass22_0()
			{
				throw null;
			}

			internal bool <ApplyLoot>b__0(IGameItemWeight x)
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ApplyLoot>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<DataRequestLuckyBoardSpinResult> <>t__builder;

			public FeatureLuckyBoard <>4__this;

			public int rewardId;

			public CancellationToken token;

			private <>c__DisplayClass22_0 <>8__1;

			private UniTask<DataRequestLuckyBoardSpin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Spin>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<int> <>t__builder;

			public FeatureLuckyBoard <>4__this;

			public RectTransform rectTransform;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryShowLuckyBord>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLuckyBoard <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int SLOTS_COUNT = 9;

		private readonly List<IGameItemWeight> _items;

		private readonly List<IGameItemWeight> _itemsView;

		private ILootPackage _lootPackage;

		private IFeatureAdRewards _featureAdRewards;

		private int _spinCounter;

		private string _luckyBoardGuid;

		public bool IsFreeSpin
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IGameItemWeight> Items
		{
			get
			{
				throw null;
			}
		}

		public int BestRewardId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void TriggeredHandler(IEventBase eventBase)
		{
			throw null;
		}

		public void Triggered(string packId)
		{
			throw null;
		}

		public UniTask TryShowLuckyBord(CancellationToken token)
		{
			throw null;
		}

		public UniTask<int> Spin(RectTransform rectTransform, CancellationToken token)
		{
			throw null;
		}

		public UniTask<DataRequestLuckyBoardSpinResult> ApplyLoot(int rewardId, CancellationToken token)
		{
			throw null;
		}

		private void UpdateRewards()
		{
			throw null;
		}

		private void RemoveRewardAt(int index)
		{
			throw null;
		}

		private int GetRandomReward(IReadOnlyList<IGameItemWeight> items)
		{
			throw null;
		}

		public FeatureLuckyBoard()
		{
			throw null;
		}
	}
	public class FeatureMainMenu : FeatureBase, IFeatureMainMenu, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <OpenMainMenuWindow>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureMainMenu <>4__this;

			public CancellationToken token;

			private bool <completeBattleTutorial>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowPopups>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureMainMenu <>4__this;

			public bool full;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WaitForMiniGame>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureMainMenu <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly ILogger Logger;

		private IFeaturePreBattleWindows _featurePreBattleWindows;

		private IFeatureTutorial _featureTutorial;

		private IFeatureMiniGames _featureMiniGames;

		private IFeatureMail _featureMail;

		private IFeatureOffers _featureOffers;

		private IFeaturePlayer _featurePlayer;

		private IFeatureOfferwall _featureOfferwall;

		private IFeatureIAP _featureIap;

		private bool _isFirstCheckCompleted;

		public bool IsFirstOpenMainMenu
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public UniTask OpenMainMenuWindow(CancellationToken token)
		{
			throw null;
		}

		private UniTask WaitForMiniGame(CancellationToken token)
		{
			throw null;
		}

		private void AfterOpenMainMenuWindow(bool full)
		{
			throw null;
		}

		private UniTask ShowPopups(bool full)
		{
			throw null;
		}

		public IFeatureTutorialStage TryStartTutorial(bool trigger = true)
		{
			throw null;
		}

		public void ExitToMainMenu()
		{
			throw null;
		}

		public FeatureMainMenu()
		{
			throw null;
		}

		static FeatureMainMenu()
		{
			throw null;
		}

		private void <OpenMainMenuWindow>b__15_0()
		{
			throw null;
		}
	}
	public sealed class FeatureMigration : IFeatureMigration, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <Migration>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public bool IsNeedMigrate
		{
			get
			{
				throw null;
			}
		}

		public void OnInitialized()
		{
			throw null;
		}

		public void OnDispose()
		{
			throw null;
		}

		public UniTask Migration(NetworkContext contextFrom, NetworkContext contextTo, CancellationToken token)
		{
			throw null;
		}

		public T GetFeatureConfigProvider<T>() where T : class
		{
			throw null;
		}

		public FeatureMigration()
		{
			throw null;
		}
	}
	public class FeatureNotifications : FeatureBase, IFeatureNotifications, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <TryShowNotificationWindowAsync>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public FeatureNotifications <>4__this;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureGuilds _featureGuilds;

		private IFeaturePlayer _featurePlayer;

		private IFeatureMissions _featureMissions;

		private List<IDataModelMission> _completedMissions;

		private Dictionary<string, int> _eventScore;

		private Dictionary<string, int> _fragmentsDonations;

		private Dictionary<string, int> _eventSoftCurrency;

		private Dictionary<string, List<IDataModelItem>> _eventCurrency;

		private List<string> _lockWindows;

		private List<string> _openedWindows;

		private Dictionary<DataTypes.MissionType, int> _missionsTabs;

		private IDataModelMission _shownMission;

		private (string, int) _shownEventScore;

		private string _fragmentsCardId;

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void MissionCompleteHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void ReceiveEventCurrencyHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void ReceiveSoftCurrencyHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void ReceiveEventScoreHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void ReceiveBattlePassExpHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void Prepare()
		{
			throw null;
		}

		private void DataEventGuildFragmentsHelpReceivedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private bool OnClickNotificationWindow()
		{
			throw null;
		}

		private void OnOpenWindow(IBaseWindow obj)
		{
			throw null;
		}

		private void OnAfterCloseWindow(IBaseWindow obj)
		{
			throw null;
		}

		private void TryShowNotificationWindow()
		{
			throw null;
		}

		private UniTask TryShowNotificationWindowAsync(CancellationToken token)
		{
			throw null;
		}

		private void TryShowMissionNotificationWindow()
		{
			throw null;
		}

		private void TryShowEventScoreNotificationWindow()
		{
			throw null;
		}

		private void TryShowSoftCurrencyNotificationWindow()
		{
			throw null;
		}

		private void TryShowFragmentsReceivedNotificationWindow()
		{
			throw null;
		}

		private void ShowMissionNotificationWindow(IDataModelMission mission)
		{
			throw null;
		}

		private void ShowEventScoreNotificationWindow(string eventId, int eventScore, IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}

		private void ShowFragmentsReceivedNotificationWindow(string userName, int count)
		{
			throw null;
		}

		public void MissionComplete(IDataModelMission mission)
		{
			throw null;
		}

		public void ReceiveEventScore(string eventId, int addedEventScore, SourceData source)
		{
			throw null;
		}

		private void ReceiveBattlePassExp(string eventId, int addedEventScore, SourceData source)
		{
			throw null;
		}

		private void ReceiveSoftCurrency(string eventId, int addedEventScore)
		{
			throw null;
		}

		public void ReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}

		public FeatureNotifications()
		{
			throw null;
		}
	}
	internal sealed class FeaturePlayer : FeatureBase, IFeaturePlayer, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <TryCheckProfile>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public bool ignoreTimer;

			public FeaturePlayer <>4__this;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultProfileCheck>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private UniTask<bool>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<int> m_OnPlayerRankChanged;

		private Action<int> m_OnPlayerAvatarChanged;

		private Action m_OnPlayerAvatarAdded;

		private Action m_OnPlayerIsBannedChanged;

		private IFeatureApplication _featureApplication;

		private IFeatureConfigBundleLoader _featureConfigBundleLoader;

		private DataFeaturePlayer _dataFeaturePlayer;

		private DateTime _lastCheckProfile;

		private const float CHECK_PROFILE_DELAY = 60f;

		private bool _newRankAchieved;

		public List<string> ABSegmentsList
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool NewRankAchieved
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastRank
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsArenaBan
		{
			get
			{
				throw null;
			}
		}

		public bool IsGuildsBan
		{
			get
			{
				throw null;
			}
		}

		public bool IsLiveopsBan
		{
			get
			{
				throw null;
			}
		}

		public event Action<int> OnPlayerRankChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<int> OnPlayerAvatarChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnPlayerAvatarAdded
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnPlayerIsBannedChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void EventAvatarChangedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventAvatarAddedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void EventLevelUpHandler()
		{
			throw null;
		}

		private void EventPlayerBanStatusChangedHandler()
		{
			throw null;
		}

		public UniTask<bool> TryCheckProfile(bool ignoreTimer, CancellationToken token)
		{
			throw null;
		}

		public string GetUniqueId(bool temp)
		{
			throw null;
		}

		public void SetSettings(NetworkPlayerSettings data)
		{
			throw null;
		}

		public FeaturePlayer()
		{
			throw null;
		}
	}
	public class FeaturePossibleLoot : FeatureBase, IFeaturePossibleLoot, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <InitializeLoot>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeaturePossibleLoot <>4__this;

			public CancellationToken token;

			private IReadOnlyList<IConfigCampaignChapter> <chapters>5__2;

			private IReadOnlyList<IDungeonConfig> <dungeons>5__3;

			private int <chapterIndex>5__4;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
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

		private Dictionary<string, List<IDataModelItem>> _cachedLoot
		{
			get
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public UniTask InitializeLoot(CancellationToken token)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int currentEpisode, int currentLevel, int campaignDifficulty)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty, ConfigEnums.GameItemType itemType)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCampaignPossibleLimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty, int lootReceivedCount)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCampaignPossibleUnlimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty)
		{
			throw null;
		}

		private IReadOnlyList<IDataLootConfig> GetCampaignLevelLootConfig(int levelAbsoluteNumber, int campaignDifficulty)
		{
			throw null;
		}

		public void GetCampaignPossibleLoot(out List<IReadOnlyList<IDataModelItem>> loots, int currentEpisode, int campaignDifficulty)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level, ConfigEnums.ResourceType resourceFilter)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLimitedLoot(string dungeonId, int level, int limit)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetDungeonsPossibleUnlimitedLoot(string dungeonId, int level)
		{
			throw null;
		}

		private IDungeonConfig GetDungeonConfig(string id)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetPackagePossibleLoot(ILootPackage lootPackage)
		{
			throw null;
		}

		public void GetItemMinMaxRank(IReadOnlyList<IDataModelItem> items, out int equipmentMinRank, out int equipmentMaxRank)
		{
			throw null;
		}

		public List<IDataModelEquipment> GetOneItemByRank(IReadOnlyList<IDataModelItem> items)
		{
			throw null;
		}

		public void CombineLoot(List<IReadOnlyList<IDataModelItem>> loots, out IReadOnlyList<IDataModelItem> equipments, out int equipmentMinRank, out int equipmentMaxRank, out IReadOnlyList<IDataModelItem> resources)
		{
			throw null;
		}

		public void CombineLoot(IReadOnlyList<IDataModelItem> loot, out List<IDataModelItem> ring, out List<IDataModelItem> necklace, out List<IDataModelItem> banner, out List<IDataModelItem> others)
		{
			throw null;
		}

		private List<IDataModelItem> ClearLootFromEmptyPackages(IEnumerable<IDataModelItem> items)
		{
			throw null;
		}

		private IReadOnlyList<IDataModelItem> GetAllItems(IEnumerable<IDataModelItem> items, ConfigEnums.GameItemType type)
		{
			throw null;
		}

		public FeaturePossibleLoot()
		{
			throw null;
		}
	}
	public class FeaturePreBattleWindows : FeatureBase, IFeaturePreBattleWindows, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <AddEnemyCards>d__104 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IDataAI> <>t__builder;

			public FeaturePreBattleWindows <>4__this;

			public IFeatureTutorialStage tutorialStage;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartBattle>d__97 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeaturePreBattleWindows <>4__this;

			public CancellationToken token;

			public bool isUI;

			public bool isRedeal;

			private UniTask<IDataAI>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartBattleGods>d__99 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeaturePreBattleWindows <>4__this;

			public CancellationToken token;

			private UniTask<IDataAI>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartBattleGuildBoss>d__98 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeaturePreBattleWindows <>4__this;

			public IConfigGuildBoss guildBoss;

			public IConfigGuildBossDifficulty guildBossDifficulty;

			public CancellationToken token;

			private DataRequestGuildBossStartBattle <request>5__2;

			private UniTask<DataRequestGuildBossStartBattle>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryStartCampaignBattle>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeaturePreBattleWindows <>4__this;

			public int currentEpisode;

			public int currentLevel;

			public int campaignDifficulty;

			public CancellationToken token;

			private UniTask<CampaignStartBattleRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryStartDungeonBattle>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string id;

			public int level;

			public CancellationToken token;

			private UniTask<DungeonsStartBattleRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureApplication _featureApplication;

		private IFeatureBattle _featureBattle;

		private IFeatureCampaign _featureCampaign;

		private IFeatureDungeons _featureDungeons;

		private IFeatureTower _featureTower;

		private IFeatureArena _featureArena;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureDecks _featureDecks;

		private IFeatureGodsDecks _featureGodsDecks;

		private IFeaturePossibleLoot _featurePossibleLoot;

		private IFeatureRewards _featureRewards;

		private IFeatureGuildWar _featureGuildWar;

		private IFeatureTutorial _featureTutorial;

		private IFeatureTimer _featureTimer;

		private IFeatureAdInterstitial _featureAdInterstitial;

		private DataFeatureRank _dataFeatureRank;

		private DataFeatureCardsStats _dataFeatureCardsStats;

		private Action<int> m_OnChangeCampaignDifficulty;

		private int _lastCampaignEpisodeEntered;

		private int _lastCampaignLevelEntered;

		private int _lastDungeonsEpisodeEntered;

		private int _lastDungeonsLevelEntered;

		public IConfigCampaign ConfigCampaign
		{
			get
			{
				throw null;
			}
		}

		public int GetCurrentEpisode
		{
			get
			{
				throw null;
			}
		}

		public int GetCurrentLevel
		{
			get
			{
				throw null;
			}
		}

		public int LastOpenEpisodeCampaign
		{
			get
			{
				throw null;
			}
		}

		public int LastEpisodeCampaignEntered
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastLevelCampaignEntered
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IConfigDungeons ConfigDungeons
		{
			get
			{
				throw null;
			}
		}

		public int LastEpisodeDungeonsEntered
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastLevelDungeonsEntered
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int GetSkipTicketCount
		{
			get
			{
				throw null;
			}
		}

		public Color GetSkipTicketTextColor
		{
			get
			{
				throw null;
			}
		}

		public event Action<int> OnChangeCampaignDifficulty
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public bool IsCampaignChapterComplete(int index, ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public bool IsCampaignChapterAvailable(int index, ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public bool IsCampaignChapterActive(int index, ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public int GetCampaignChapterStars(int index, ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public IConfigCampaignStage GetCampaignStageData(int currentEpisode = -1, int currentLevel = -1)
		{
			throw null;
		}

		public bool IsLevelSkipAvailable(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
		{
			throw null;
		}

		public int GetCampaignLevelWins(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
		{
			throw null;
		}

		public int GetCampaignLevelStarts(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
		{
			throw null;
		}

		public bool IsCampaignLevelAvailable(int index, ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public int GetCampaignLevelStars(int index, ConfigEnums.Difficult difficult)
		{
			throw null;
		}

		public int GetCampaignLevelStaminaCost(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
		{
			throw null;
		}

		public int GetCampaignLevelStatus(int index)
		{
			throw null;
		}

		public List<IDeckCard> GetCampaignEnemies(out double enemyDeckPower, int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1)
		{
			throw null;
		}

		public UniTask TryStartCampaignBattle(int currentEpisode, int currentLevel, int campaignDifficulty, CancellationToken token)
		{
			throw null;
		}

		public int GetLastLevelInChapterGlobal(int index)
		{
			throw null;
		}

		public int GetLastLevelInChapter(int index)
		{
			throw null;
		}

		public bool CampaignNewEpisodeUnlocked()
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCampaingPossibleUnlimitedLoot(ref bool excludeEquipments)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetCampaingPossibleLimitedLoot()
		{
			throw null;
		}

		private bool SortLoot(ref List<IDataModelItem> loot)
		{
			throw null;
		}

		public (IConfigDungeonChapter, int) GetDungeonChapterById(string id)
		{
			throw null;
		}

		public List<IDeckCard> GetDungeonEnemies(string dungeonId, int level)
		{
			throw null;
		}

		public List<IDeckCard> GetDungeonEnemies(string dungeonId, int level, out double enemyDeckPower, out double clientPowerShift)
		{
			throw null;
		}

		public int GetDungeonLevelWins(string dungeonId, int level)
		{
			throw null;
		}

		public int GetDungeonLevelStarts(string dungeonId, int level)
		{
			throw null;
		}

		public int GetDungeonLevelStatus(string dungeonId, int level)
		{
			throw null;
		}

		public bool IsDungeonLevelSkipAvailable(string dungeonId, int level)
		{
			throw null;
		}

		public bool IsDungeonLevelAvailable(string dungeonId, int level)
		{
			throw null;
		}

		public int GetDungeonLevelStaminaCost(string dungeonId, int level)
		{
			throw null;
		}

		public int GetPriceBuyOpenDungeon(string dungeonId)
		{
			throw null;
		}

		public int GetHourPeriodOpenBuy(string dungeonId)
		{
			throw null;
		}

		public void BuyOpenDungeon(string dungeonId)
		{
			throw null;
		}

		private IDungeonConfig GetDungeonConfig(string id)
		{
			throw null;
		}

		public IConfigCampaignStage GetTargetDungeonStageData()
		{
			throw null;
		}

		public bool IsDungeonEnable(string id)
		{
			throw null;
		}

		public DateTime GetDungeonStartTime(string id)
		{
			throw null;
		}

		public DateTime GetDungeonEndTime(string id)
		{
			throw null;
		}

		public string GetDungeonTimer(string id)
		{
			throw null;
		}

		public UniTask TryStartDungeonBattle(string id, int level, CancellationToken token)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetDungeonAllLoot()
		{
			throw null;
		}

		public bool GetFreeUnitsSlots()
		{
			throw null;
		}

		public bool GetFreeHeroSlots()
		{
			throw null;
		}

		public bool IsEnoughStamina(int cost)
		{
			throw null;
		}

		public bool SetUserCardsByMode(ConfigEnums.GameMode modeType)
		{
			throw null;
		}

		private void NormalizeParams(ref int currentEpisode, ref int currentLevel)
		{
			throw null;
		}

		private void NormalizeParams(ref int currentEpisode, ref int currentLevel, ref int campaignDifficulty)
		{
			throw null;
		}

		public UniTask StartBattle(CancellationToken token, bool isRedeal = false, bool isUI = true)
		{
			throw null;
		}

		public UniTask StartBattleGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token)
		{
			throw null;
		}

		public UniTask StartBattleGods(CancellationToken token)
		{
			throw null;
		}

		public void StartTestBattleGods()
		{
			throw null;
		}

		public void StartTestFightBattleGods()
		{
			throw null;
		}

		public void StartTestBattle(IReadOnlyList<IDeckCard> allyCards, IReadOnlyList<IDeckCard> enemiesCards, ConfigEnums.GameMode mode)
		{
			throw null;
		}

		private (List<IDeckCard>, IFeatureTutorialStage) AddAllyCards()
		{
			throw null;
		}

		private UniTask<IDataAI> AddEnemyCards(IFeatureTutorialStage tutorialStage, CancellationToken token)
		{
			throw null;
		}

		private void SendAnalytics()
		{
			throw null;
		}

		public string GetLootId(IDataModelItem item)
		{
			throw null;
		}

		public FeaturePreBattleWindows()
		{
			throw null;
		}
	}
	public class FeatureRemoteNotifications : FeatureBase, IFeatureRemoteNotifications, IFeature
	{
		private static readonly ILogger Logger;

		public int TimeZoneShiftMinutes
		{
			get
			{
				throw null;
			}
		}

		private string PushToken
		{
			get
			{
				throw null;
			}
		}

		public bool IsDisable
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void UpdateRemoteProperties()
		{
			throw null;
		}

		private void OnTokenReceived(string token)
		{
			throw null;
		}

		private void TrySubscribeToNotifications()
		{
			throw null;
		}

		public void TellServerAboutNotificationSettings(bool disableNotifications)
		{
			throw null;
		}

		private void TrySetNotificationsLanguage()
		{
			throw null;
		}

		public FeatureRemoteNotifications()
		{
			throw null;
		}

		static FeatureRemoteNotifications()
		{
			throw null;
		}
	}
	public class FeatureResources : FeatureBase, IFeatureResources, IFeature
	{
		private Action m_OnResourcesChanged;

		private Action m_OnResourceChanged;

		private IXPBoostFeature _featureXpBoost;

		private readonly StringBuilder _priceStringBuilder;

		private DataFeatureResources _dataFeatureResources;

		public event Action OnResourcesChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnResourceChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void InvokeOnResourcesChanged()
		{
			throw null;
		}

		private void InvokeOnResourceChanged()
		{
			throw null;
		}

		public int GetResourceMaxValue(int rank, ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public int GetResourceRegenTime(ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public int GetResourceCount(ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public int GetResourceCount(string currency)
		{
			throw null;
		}

		public int GetResourceMaxValue(ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		public bool HasResource(ConfigEnums.ResourceType resourceType, int count)
		{
			throw null;
		}

		public bool HasResource(string currency, int count)
		{
			throw null;
		}

		public void UseResources(IReadOnlyCollection<IDataModelItem> items)
		{
			throw null;
		}

		public string GetPriceString(string currency, int priceAmount)
		{
			throw null;
		}

		public string GetPriceString(IReadOnlyDictionary<ConfigEnums.ResourceType, int> price)
		{
			throw null;
		}

		private void UseResourcesHandler(IEventBase eventBase)
		{
			throw null;
		}

		public FeatureResources()
		{
			throw null;
		}
	}
	public class FeatureRewards : FeatureBase, IFeatureUpdate, IFeature, IFeatureRewards
	{
		[StructLayout((LayoutKind)3)]
		private struct <BlackDeck-IFeatureRewards-ClaimActivityReward>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public int index;

			public FeatureRewards <>4__this;

			public CancellationToken token;

			private ClaimActivityRewardRequest <claimActivityRewardRequest>5__2;

			private UniTask<ClaimActivityRewardRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <BlackDeck-IFeatureRewards-ClaimDailyReward>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public CancellationToken token;

			private ClaimDailyRewardRequest <claimDailyRewardRequest>5__2;

			private UniTask<ClaimDailyRewardRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadActivityRewardTime>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureRewards <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private double _activityRewardTime;

		private long _activityRewardChangedCounter;

		private long _activityRewardSaveCounter;

		private const string ActivityRewardTimeKey = "ActivityRewardTime";

		private const int SaveActivityRewardSeconds = 5;

		private Action m_OnClaimDailyReward;

		private Action m_OnResetActivityRewards;

		private Action m_OnClaimActivityReward;

		private Action m_OnActivityRewardTimerChanged;

		private Action m_OnActivityRewardReady;

		int IFeatureRewards.DailyRewardsLineDays
		{
			get
			{
				throw null;
			}
		}

		int IFeatureRewards.DailyRewardsBlockDays
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelRewardDaily> IFeatureRewards.DailyRewards
		{
			get
			{
				throw null;
			}
		}

		int IFeatureRewards.CurrentDailyRewardDay
		{
			get
			{
				throw null;
			}
		}

		bool IFeatureRewards.IsAvailableDailyReward
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataModelRewardActivity> IFeatureRewards.ActivityRewards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IActivityRewardConfig> IFeatureRewards.ActivityRewardConfigs
		{
			get
			{
				throw null;
			}
		}

		public event Action OnClaimDailyReward
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnResetActivityRewards
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnClaimActivityReward
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnActivityRewardTimerChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnActivityRewardReady
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeClaimDailyReward()
		{
			throw null;
		}

		private void InvokeResetActivityRewards()
		{
			throw null;
		}

		private void InvokeClaimActivityReward()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		UniTask<IReadOnlyList<IDataModelItem>> IFeatureRewards.ClaimDailyReward(CancellationToken token)
		{
			throw null;
		}

		public DateTime GetActivityRewardsResetTime()
		{
			throw null;
		}

		TimeSpan IFeatureRewards.GetActivityRewardNextTime()
		{
			throw null;
		}

		bool IFeatureRewards.IsAvailableActivityReward(int index)
		{
			throw null;
		}

		int IFeatureRewards.GetActivityRewardCount()
		{
			throw null;
		}

		UniTask<IReadOnlyList<IDataModelItem>> IFeatureRewards.ClaimActivityReward(int index, CancellationToken token)
		{
			throw null;
		}

		UniTask<IReadOnlyList<IDataModelItem>> IFeatureRewards.ClaimActivityRewardNow(int index, CancellationToken token)
		{
			throw null;
		}

		public void AddActiveRewardTime(TimeSpan timeSpan)
		{
			throw null;
		}

		public void OnUpdate(float deltaTime)
		{
			throw null;
		}

		private UniTask LoadActivityRewardTime(CancellationToken token)
		{
			throw null;
		}

		private void SaveActivityRewardTime()
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GenerateLoot(IReadOnlyList<IDataLootConfig> configs)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> RemoveDisableInterstitialAds(IReadOnlyList<IDataModelItem> rewards)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetRewardRankUp(int rank)
		{
			throw null;
		}

		public FeatureRewards()
		{
			throw null;
		}
	}
	public class FeatureTimer : FeatureBase, IFeatureTimer, IFeature, IFeatureOnApplicationResume
	{
		[StructLayout((LayoutKind)3)]
		private struct <OnApplicationResume>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTimer <>4__this;

			private CancellationToken <token>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private UniTask<NetworkGuildInfo>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureApplication _featureApplication;

		private IFeaturePlayer _featurePlayer;

		private IFeatureSubscribe _featureSubscribe;

		private IFeatureOfferwall _featureOfferwall;

		private IFeatureGuilds _featureGuilds;

		private IFeatureDeepLink _featureDeepLink;

		private DataFeatureTimer _dataFeatureTimer;

		private DataFeatureResources _dataFeatureResources;

		private DataFeatureRank _dataFeatureRank;

		private DateTime _requestGuildInfoNextTime;

		private Action m_OnTimerUpdated;

		private Action m_OnDayCircleChanged;

		private RepeatedTimerAction _timerUpdateTask;

		public bool IsAvailable
		{
			get
			{
				throw null;
			}
		}

		public event Action OnTimerUpdated
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnDayCircleChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public DateTime GetServerTime()
		{
			throw null;
		}

		public DateTime GetUtcTime()
		{
			throw null;
		}

		public DateTime GetTime()
		{
			throw null;
		}

		public DateTime GetTime(TimeSpan shift)
		{
			throw null;
		}

		public DateTime GetTimer(TimersType timerType)
		{
			throw null;
		}

		public TimeSpan GetLeftTime(TimersType timerType)
		{
			throw null;
		}

		public TimeSpan GetLeftTime(DateTime dataTime)
		{
			throw null;
		}

		public TimeSpan GetTemporaryResourceLeftTime(ConfigEnums.ResourceType resource)
		{
			throw null;
		}

		public TimeSpan GetResourceLeftTime(ConfigEnums.ResourceType resource)
		{
			throw null;
		}

		public TimeSpan GetPassedTime(IDataPlayer dataPlayer, TimersType timerType)
		{
			throw null;
		}

		public TimeSpan GetPassedTime(DateTime dataTime)
		{
			throw null;
		}

		public UniTask OnApplicationResume()
		{
			throw null;
		}

		private void InvokeOnDayCircleChanged()
		{
			throw null;
		}

		private DateTime GetTime(IDataPlayer dataPlayer)
		{
			throw null;
		}

		private void OnTimerUpdatedHandler()
		{
			throw null;
		}

		public FeatureTimer()
		{
			throw null;
		}
	}
	public class FeatureTransitionTooltips : FeatureBase, IFeatureTransitionTooltips, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <SendStatistics>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public string key;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeaturePreBattleWindows _featurePreBattleWindows;

		private IFeatureAdRewards _featureAdRewards;

		private IFeatureGuilds _featureGuilds;

		private IFeaturePlayer _featurePlayer;

		private IFeatureGuildWar _featureGuildWar;

		private IFeatureArena _featureArena;

		private IFeatureBattlePass _featureBattlePass;

		private IFeatureBattle _featureBattle;

		private IFeatureEquipmentCollection _featureEquipmentCollection;

		private IFeatureOffers _featureOffers;

		private IFeatureShopPacks _featureShopPacks;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureDungeons _featureDungeons;

		private IFeatureSummon _featureSummon;

		private DataFeatureRank _dataFeatureRank;

		private readonly Dictionary<string, UniversalShopInfo> _universalShopMap;

		public override void OnInitialized()
		{
			throw null;
		}

		public void SetTransitionTooltipsWindows(ITransitionTooltipsWindow iwindow, ConfigEnums.ResourceType? resourceType, MissionTrigger? missionTrigger, string equipmentSet, string places, IConfigCard card, string shopCategory, string convertCategory, string softCurrency, IConfigCardSkin configCardSkin)
		{
			throw null;
		}

		private void SetupCardSkin(TransitionTooltipsWindow window, IConfigCardSkin configCardSkin)
		{
			throw null;
		}

		private bool ShouldShowUniversalShopForSkin(string shopId, IConfigCardSkin skin)
		{
			throw null;
		}

		private void AddShop(TransitionTooltipsWindow window, ConfigEnums.ShopTabs tabs = ConfigEnums.ShopTabs.Bank, string packId = "")
		{
			throw null;
		}

		private void AddUniversalLiveOpsEventsShop(TransitionTooltipsWindow window, IConfigLiveOpsEvent eventConfig)
		{
			throw null;
		}

		private void AddUniversalShop(TransitionTooltipsWindow window, string shopId, Func<DateTime> getRefreshTime)
		{
			throw null;
		}

		private UniversalShopInfo GetUniversalShopInfo(string shopId)
		{
			throw null;
		}

		private void AddBattlePass(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddDeckBuilder(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddQuests(TransitionTooltipsWindow window, int tabIndex = 0)
		{
			throw null;
		}

		private void AddMissions(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddChallenges(TransitionTooltipsWindow window, int tabIndex = 0)
		{
			throw null;
		}

		private void AddSummon(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddSummonRegular(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddSummonElite(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddSummonHero(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddSummonPremium(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddSummonFragment(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddSummonGods(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddCampaign(TransitionTooltipsWindow window, string param = null)
		{
			throw null;
		}

		private void AddArena(TransitionTooltipsWindow window, string param = null)
		{
			throw null;
		}

		private void AddTower(TransitionTooltipsWindow window, bool isShowLocked = false)
		{
			throw null;
		}

		private void AddDungeons(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddDungeon(TransitionTooltipsWindow window, string id)
		{
			throw null;
		}

		private void AddMarket(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddForge(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddAds(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddGodsDeckBuilder(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddGuildShop(TransitionTooltipsWindow window, ConfigEnums.ResourceType? resource = null, bool isEquipment = false, IConfigCard configCard = null, bool isAnyCard = false, IConfigCardSkin configCardSkin = null)
		{
			throw null;
		}

		private void AddTownHall(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddSettings(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddPlayerInfo(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private bool CheckItem(IReadOnlyList<IDataModelItem> loot, Func<IDataModelItem, bool> condition)
		{
			throw null;
		}

		private bool CheckResourceType(IReadOnlyList<IDataModelItem> loot, ConfigEnums.ResourceType resourceType)
		{
			throw null;
		}

		private bool CheckEquipment(IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}

		private bool CheckCard(IReadOnlyList<IDataModelItem> loot, IConfigCard card)
		{
			throw null;
		}

		private bool CheckAnyCard(IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}

		private bool CheckConfigCardSkin(IReadOnlyList<IDataModelItem> loot, IConfigCardSkin configCardSkin)
		{
			throw null;
		}

		private void AddGuildQuests(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddGuildBoss(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddGuildWars(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddLiveOps(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddFactionDungeons(TransitionTooltipsWindow window)
		{
			throw null;
		}

		public void CheckStatistics(ConfigEnums.ResourceType? resourceType)
		{
			throw null;
		}

		private UniTask SendStatistics(string key, CancellationToken token)
		{
			throw null;
		}

		public void Go(string target, string param = null)
		{
			throw null;
		}

		private void HideAllOtherWindows(IBaseWindow baseWindow)
		{
			throw null;
		}

		private void HideWithBattleWindow(Action callback)
		{
			throw null;
		}

		private void AddGuildsItem(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private void AddGuildChat(TransitionTooltipsWindow window)
		{
			throw null;
		}

		private bool IsUniversalFactionDungeonShopLocked()
		{
			throw null;
		}

		private bool IsUniversalArenaShopLocked()
		{
			throw null;
		}

		private bool IsGuildsShopLocked()
		{
			throw null;
		}

		private bool IsLiveOpsLocked()
		{
			throw null;
		}

		private bool IsMatchingGuildShopItem(ConfigEnums.ResourceType? resource = null, bool isEquipment = false, IConfigCard configCard = null, bool isAnyCard = false, IConfigCardSkin configCardSkin = null)
		{
			throw null;
		}

		public void OpenGuildFeatureWindow<T>(string poolTag, WindowData data = null, Func<IBaseWindow, bool> condition = null) where T : IBaseWindow
		{
			throw null;
		}

		public FeatureTransitionTooltips()
		{
			throw null;
		}

		private void <AddDeckBuilder>b__25_0(RectTransform _)
		{
			throw null;
		}

		private void <AddMissions>b__27_0(RectTransform _)
		{
			throw null;
		}

		private void <AddSummon>b__29_0(RectTransform _)
		{
			throw null;
		}

		private void <AddSummonRegular>b__30_0(RectTransform _)
		{
			throw null;
		}

		private void <AddSummonElite>b__31_0(RectTransform _)
		{
			throw null;
		}

		private void <AddSummonHero>b__32_0(RectTransform _)
		{
			throw null;
		}

		private void <AddSummonPremium>b__33_0(RectTransform _)
		{
			throw null;
		}

		private void <AddSummonFragment>b__34_0(RectTransform _)
		{
			throw null;
		}

		private void <AddSummonGods>b__35_0(RectTransform _)
		{
			throw null;
		}

		private void <AddTower>b__38_0(RectTransform _)
		{
			throw null;
		}

		private void <AddDungeons>b__39_0(RectTransform _)
		{
			throw null;
		}

		private void <AddMarket>b__41_0(RectTransform _)
		{
			throw null;
		}

		private void <AddForge>b__42_0(RectTransform _)
		{
			throw null;
		}

		private void <AddGodsDeckBuilder>b__44_0(RectTransform _)
		{
			throw null;
		}

		private void <AddGuildShop>b__45_0(RectTransform _)
		{
			throw null;
		}

		private void <AddTownHall>b__46_0(RectTransform _)
		{
			throw null;
		}

		private void <AddSettings>b__47_0(RectTransform _)
		{
			throw null;
		}

		private void <AddPlayerInfo>b__48_0(RectTransform _)
		{
			throw null;
		}

		private void <AddGuildQuests>b__55_0(RectTransform _)
		{
			throw null;
		}

		private void <AddGuildBoss>b__56_0(RectTransform _)
		{
			throw null;
		}

		private void <AddGuildWars>b__57_0(RectTransform _)
		{
			throw null;
		}

		private void <AddLiveOps>b__58_0(RectTransform _)
		{
			throw null;
		}

		private void <AddFactionDungeons>b__59_0(RectTransform _)
		{
			throw null;
		}

		private void <AddGuildsItem>b__65_0(RectTransform _)
		{
			throw null;
		}

		internal static void <AddGuildsItem>g__Action|65_1()
		{
			throw null;
		}
	}
	public sealed class UniversalShopInfo
	{
		public string IconKey
		{
			get
			{
				throw null;
			}
		}

		public string LabelKey
		{
			get
			{
				throw null;
			}
		}

		public Func<bool> IsLocked
		{
			get
			{
				throw null;
			}
		}

		public bool OpenSecondaryBeforeUniversal
		{
			get
			{
				throw null;
			}
		}

		public Func<IBaseWindow> OpenSecondary
		{
			get
			{
				throw null;
			}
		}

		public UniversalShopInfo(string iconKey, string labelKey, Func<bool> isLocked, bool openSecondaryBeforeUniversal, Func<IBaseWindow> openSecondary)
		{
			throw null;
		}
	}
	public class FeatureUnlock : FeatureBase, IFeatureUnlock, IFeature
	{
		private ILocalization _localization;

		public override void OnInitialized()
		{
			throw null;
		}

		public string GetLabel(ConfigEnums.LockFeature feature)
		{
			throw null;
		}

		public string GetDescription(ConfigEnums.LockFeature feature)
		{
			throw null;
		}

		public string GetPopUpTag(ConfigEnums.LockFeature feature)
		{
			throw null;
		}

		public string GetSpriteName(ConfigEnums.LockFeature feature)
		{
			throw null;
		}

		public void OnWindowShown(ConfigEnums.LockFeature feature)
		{
			throw null;
		}

		public FeatureUnlock()
		{
			throw null;
		}
	}
	public class FeatureFoil : FeatureBase, IFeatureFoil, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <ResetFoil>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard dataDeckCard;

			public SourceData source;

			public CancellationToken token;

			private UniTask<DataRequestResetCardFoil>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpgradeFoil>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDeckCard dataDeckCard;

			public int totalPrice;

			public int nextFoilLevel;

			public bool isMaxUpgrade;

			public CancellationToken token;

			private UniTask<DataRequestUpgradeCardFoil>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public bool IsCardSupportFoil(IDeckCard card)
		{
			throw null;
		}

		public void OpenFoilCardWindow(IDeckCard deckCard)
		{
			throw null;
		}

		public UniTask UpgradeFoil(IDeckCard dataDeckCard, int totalPrice, int nextFoilLevel, bool isMaxUpgrade, CancellationToken token)
		{
			throw null;
		}

		public UniTask ResetFoil(IDeckCard dataDeckCard, SourceData source, CancellationToken token)
		{
			throw null;
		}

		public (int, int) GetPossibleFoilUpgrades(IDeckCard deckCard, bool isMaxLevelUpgrade)
		{
			throw null;
		}

		public int GetFoilPrice(IDeckCard deckCard)
		{
			throw null;
		}

		public bool IsUpgradeNotification(IDeckCard deckCard)
		{
			throw null;
		}

		private bool CheckFoilPrice(IDeckCard deckCard)
		{
			throw null;
		}

		public FeatureFoil()
		{
			throw null;
		}
	}
	public class FeatureFragmentSummon : FeatureBase, IFeatureFragmentSummon, IFeature
	{
		private Action<IConfigCard> m_OnFragmentSummon;

		private DataFeatureFragmentSummon _dataFeatureFragmentSummon;

		public event Action<IConfigCard> OnFragmentSummon
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeFragmentSummon(IEventBase eventBase)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public IReadOnlyList<IFragmentSummonCardConfig> GetAvailableIdsCardConfigs()
		{
			throw null;
		}

		public bool IsCardLimit(string cardId)
		{
			throw null;
		}

		public string GetCardId(string gameItemId)
		{
			throw null;
		}

		public string GetShardId(string cardId)
		{
			throw null;
		}

		public IConfigCard GetCardConfig(string gameItemId)
		{
			throw null;
		}

		public int GetShardCount(string cardId)
		{
			throw null;
		}

		public int GetShardPrice(string cardId)
		{
			throw null;
		}

		public string GetPriceString(IConfigCard configCard, string format, bool highlightDeficit)
		{
			throw null;
		}

		public void Summon(string cardId)
		{
			throw null;
		}

		public void Transition(string cardId)
		{
			throw null;
		}

		public int GetAlerts()
		{
			throw null;
		}

		public FeatureFragmentSummon()
		{
			throw null;
		}
	}
	public class FeatureFuse : FeatureBase, IFeatureFuse, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <Fuse>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public Action onComplete;

			public FeatureFuse <>4__this;

			public string fuseId;

			private UniTask<FuseCardRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<string, int, string> m_OnSelectedCardChanged;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureTimer _featureTimer;

		private IFeatureArena _featureArena;

		private IFeatureSparringPit _featureSparringPit;

		private IFeatureMail _featureMail;

		private DataFeatureFuse _dataFeatureFuse;

		private DataFeatureRank _dataFeatureRank;

		public event Action<string, int, string> OnSelectedCardChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void InvokeOnSelectedCardChanged(IEventBase eventBase)
		{
			throw null;
		}

		public IReadOnlyList<IConfigFuseCard> GetAllMainFuses()
		{
			throw null;
		}

		public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id)
		{
			throw null;
		}

		public void SelectCard(string fuseId, int slotIndex, string fullCardId)
		{
			throw null;
		}

		public string GetSelectedCardId(string fuseID, int slotIndex)
		{
			throw null;
		}

		public bool IsCardIdSelected(string fuseId, string cardId)
		{
			throw null;
		}

		public IDeckCard GetSelectedCard(string fuseId, int slotIndex)
		{
			throw null;
		}

		private void CheckCardForFuseSelect()
		{
			throw null;
		}

		private void CheckCardHasEquipment(IEventBase eventBase)
		{
			throw null;
		}

		public bool IsFuseReady(string fuseId)
		{
			throw null;
		}

		public void RemoveSelectedCard(List<string> cardIds)
		{
			throw null;
		}

		public UniTask Fuse(string fuseId, Action onComplete)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCard> GetMainInfo()
		{
			throw null;
		}

		public List<IDeckCard> CreateSubCardData(string mainFuseId)
		{
			throw null;
		}

		public bool IsLimitedTimeEvent(string mainFuseId)
		{
			throw null;
		}

		public bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig)
		{
			throw null;
		}

		public TimeSpan GetTimer(string mainFuseId)
		{
			throw null;
		}

		public FuseCardStatus GetStatus(string fuseId, int slotIndex)
		{
			throw null;
		}

		public bool IsCanSelectCard(IDeckCard card, string fuseId, int slotIndex)
		{
			throw null;
		}

		public bool IsLimitedEvent(string fuseId)
		{
			throw null;
		}

		public int GetLostFuseLimit(string fuseId)
		{
			throw null;
		}

		public int GetCountAlertsInFuse()
		{
			throw null;
		}

		public void AlertsShowed()
		{
			throw null;
		}

		public bool IsPossibleUseCard(IDeckCard card)
		{
			throw null;
		}

		public FeatureFuse()
		{
			throw null;
		}

		private bool <RemoveSelectedCard>b__22_0(string c)
		{
			throw null;
		}

		private IConfigCard <GetMainInfo>b__24_0(IConfigFuseCard fuse)
		{
			throw null;
		}
	}
	public class FeatureGodsSummon : FeatureBase, IFeatureGodsSummon, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <Summon>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<ISummonItem>> <>t__builder;

			public FeatureGodsSummon <>4__this;

			public int amount;

			public ConfigEnums.ResourceType resource;

			public int price;

			public CancellationToken token;

			private DataRequestGodsSummon <request>5__2;

			private UniTask<DataRequestGodsSummon>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureGods _featureGods;

		private IFeatureTutorial _featureTutorial;

		private bool _isSummonProcess;

		public override void OnInitialized()
		{
			throw null;
		}

		public UniTask<IReadOnlyList<ISummonItem>> Summon(int amount, ConfigEnums.ResourceType resource, int price, CancellationToken token)
		{
			throw null;
		}

		public List<string> GetTopPowerIds()
		{
			throw null;
		}

		public int GetSummonGemPrice()
		{
			throw null;
		}

		public int GetSummonGemPrice10()
		{
			throw null;
		}

		public bool CheckSummonGemPrice(int amount)
		{
			throw null;
		}

		public bool CheckSummonGemPrice10()
		{
			throw null;
		}

		public FeatureGodsSummon()
		{
			throw null;
		}
	}
	public class FeatureGuilds : FeatureBase, IFeatureGuilds, IFeature, IFeatureUpdate
	{
		private sealed class <>c__DisplayClass112_0
		{
			public FeatureGuilds <>4__this;

			public Action callBack;

			public bool isLoadPanel;

			public bool isOpenPopUps;

			public Func<bool, IBaseWindow> actionNotGuild;

			public Func<bool, IBaseWindow> <>9__1;

			public <>c__DisplayClass112_0()
			{
				throw null;
			}

			internal IBaseWindow <OpenGuildsAsync>b__0(bool isLoadProcess)
			{
				throw null;
			}

			internal IBaseWindow <OpenGuildsAsync>b__1(bool isChange)
			{
				throw null;
			}

			internal IBaseWindow <OpenGuildsAsync>b__3(bool isChange)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass132_0
		{
			public FeatureGuilds <>4__this;

			public string helpId;

			public <>c__DisplayClass132_0()
			{
				throw null;
			}

			internal bool <GuildRequestFragmentSendHelp>b__0()
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass175_0
		{
			public IDataModelArenaPlayer arenaPlayer;

			public <>c__DisplayClass175_0()
			{
				throw null;
			}

			internal bool <LoadArenaPlayerInfo>b__0(IDataModelArenaPlayer e)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass176_0
		{
			public NetworkGuildWarChampion champion;

			public <>c__DisplayClass176_0()
			{
				throw null;
			}

			internal bool <LoadArenaPlayerInfo>b__0(IDataModelArenaPlayer e)
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AutoJoin>d__110 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			private UniTask<NetworkGuildInfo>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClearGuildData>d__173 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestGuildLeave>.Awaiter <>u__1;

			private UniTask<DataRequestGuildChatClear>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetGuildInfo>d__120 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkGuildInfo> <>t__builder;

			public FeatureGuilds <>4__this;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultGuildInfo>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildAnnouncementUpdate>d__126 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureGuilds <>4__this;

			public string message;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildAutoJoin>d__121 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkGuildInfo> <>t__builder;

			public FeatureGuilds <>4__this;

			public string language;

			public CancellationToken token;

			public bool guildPopup;

			private NetworkRequestBase2<NetworkResultGuildAutoJoin> <requestGuildJoinRequest>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultGuildAutoJoin>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildJoinAccept>d__123 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public string userId;

			public string messageId;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildJoinReject>d__124 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public string userId;

			public string messageId;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildJoinRequest>d__122 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public string guildId;

			public string requestMessage;

			public CancellationToken token;

			private NetworkRequestBase2<NetworkResultGuildJoin> <requestGuildJoinRequest>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultGuildJoin>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildLeave>d__129 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureGuilds <>4__this;

			public CancellationToken token;

			private string <guildId>5__2;

			private GuildRole <role>5__3;

			private NetworkRequestBase2<NetworkResultGuildInfo> <requestGuildLeave>5__4;

			private UniTask<NetworkRequestBase2<NetworkResultGuildInfo>>.Awaiter <>u__1;

			private UniTask<DataRequestGuildLeave>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildNextLeaderInfo>d__130 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkUserInfo> <>t__builder;

			public FeatureGuilds <>4__this;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultUserInfo>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildRequestFragmentSendHelp>d__132 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public IChatMessageFragmentsRequest message;

			public CancellationToken token;

			public int count;

			public int chapterIndex;

			private <>c__DisplayClass132_0 <>8__1;

			private string <cardId>5__2;

			private string <targetUserId>5__3;

			private string <messageId>5__4;

			private int <leftCount>5__5;

			private SourceData <source>5__6;

			private UniTask.Awaiter <>u__1;

			private int <addExp>5__7;

			private NetworkRequestBase2<NetworkResultFragmentsSendHelp> <requestGuildFragmentSendHelp>5__8;

			private UniTask<NetworkRequestBase2<NetworkResultFragmentsSendHelp>>.Awaiter <>u__2;

			private UniTask<DataRequestGuildFragmentsSend>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildRequestFragmentsHelp>d__131 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public int maxFragmentsCount;

			public string cardId;

			public CancellationToken token;

			private NetworkRequestBase2<NetworkResultFragmentsHelp> <requestGuildFragmentHelp>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultFragmentsHelp>>.Awaiter <>u__1;

			private UniTask<DataRequestGuildFragmentsHelp>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildRequestFragmentsHelpSpeedUp>d__134 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public string messageId;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultRemoveFragmentsHelp>>.Awaiter <>u__1;

			private UniTask<DataRequestGuildFragmentsHelpSpeedUp>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildSearch>d__118 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<(bool, bool)> <>t__builder;

			public FeatureGuilds <>4__this;

			public string nameFilter;

			public bool? isOpen;

			public string language;

			public CancellationToken token;

			private NetworkRequestBase2<NetworkResultGuildSearch> <request>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultGuildSearch>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildSearchNext>d__119 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultGuildSearch>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildUserDemote>d__128 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureGuilds <>4__this;

			public string userId;

			public bool clearMessages;

			public CancellationToken token;

			private GuildRole <roleOld>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildUserPromote>d__127 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureGuilds <>4__this;

			public string userId;

			public CancellationToken token;

			private GuildRole <roleOld>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <JoinGuildInfoAsync>d__190 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkGuildInfo guildInfo;

			public CancellationToken token;

			public FeatureGuilds <>4__this;

			private UniTask<DataRequestGuildJoin>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <KickedAsync>d__174 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadArenaPlayerInfo>d__175 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<(IDataModelArenaPlayer, NetworkGuildInfo)> <>t__builder;

			public IDataModelArenaPlayer arenaPlayer;

			public bool isShowPreloader;

			public CancellationToken token;

			private <>c__DisplayClass175_0 <>8__1;

			public FeatureGuilds <>4__this;

			public NetworkGuildInfo guildInfo;

			private UniTask<NetworkRequestBase2<NetworkResultArenaInfo>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadArenaPlayerInfo>d__176 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<(IDataModelArenaPlayer, NetworkGuildInfo)> <>t__builder;

			public NetworkGuildWarChampion champion;

			public bool isShowPreloader;

			public bool attackDeck;

			public CancellationToken token;

			private <>c__DisplayClass176_0 <>8__1;

			public FeatureGuilds <>4__this;

			public NetworkGuildInfo guildInfo;

			private List<string> <decks>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultArenaInfo>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadGuildInfo>d__177 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public bool isShowPreloader;

			public string guildId;

			public bool isDisableSendWars;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultGuildInfo>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OpenChampionInfoAsync>d__117 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public bool attackDeck;

			public FeatureGuilds <>4__this;

			public NetworkGuildWarChampion champion;

			public int deckIndex;

			public bool forceSelectButtonsState;

			public CancellationToken token;

			private ChampionInfoPopUp <championInfoPopUp>5__2;

			private Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)> <cache>5__3;

			private (IDataModelArenaPlayer, NetworkGuildInfo) <playerPair>5__4;

			private UniTask<(IDataModelArenaPlayer, NetworkGuildInfo)>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OpenGuildsAsync>d__112 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public Action callBack;

			public bool isLoadPanel;

			public bool isOpenPopUps;

			public CancellationToken token;

			private <>c__DisplayClass112_0 <>8__1;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OpenPlayerInfoAsync>d__115 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDataModelArenaPlayer arenaPlayer;

			public FeatureGuilds <>4__this;

			public NetworkGuildInfo guildInfo;

			public CancellationToken token;

			public bool isPlayerInfoUpdated;

			public bool attackDeck;

			public IDataModelArenaLog log;

			private IDataModelArenaPlayer <arenaPlayerOrigin>5__2;

			private UniTask<(IDataModelArenaPlayer, NetworkGuildInfo)>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RequestGuildAddExpAsync>d__162 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureGuilds <>4__this;

			public int addExp;

			public CancellationToken token;

			public SourceData source;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RequestGuildBuyShopItem>d__156 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public IConfigGuildShopSlot configGuildShopSlot;

			public int buyCount;

			public CancellationToken token;

			public FeatureGuilds <>4__this;

			private DataRequestGuildBuyShopItem <request>5__2;

			private UniTask<DataRequestGuildBuyShopItem>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RequestGuildCreate>d__135 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<(NetworkGuildInfo, GuildJoinType)> <>t__builder;

			public FeatureGuilds <>4__this;

			public string name;

			public string description;

			public string avatarUrl;

			public bool isOpen;

			public int minRank;

			public string language;

			public CancellationToken token;

			private GuildJoinType <guildJoinType>5__2;

			private NetworkRequestBase2<NetworkResultGuildCreate> <requestGuildCreate>5__3;

			private UniTask<NetworkRequestBase2<NetworkResultGuildCreate>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private UniTask<DataRequestGuildCreate>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RequestGuildEdit>d__125 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureGuilds <>4__this;

			public string name;

			public string description;

			public string avatarUrl;

			public bool isOpen;

			public int minRank;

			public string language;

			public int maxCount;

			public CancellationToken token;

			private string <oldName>5__2;

			private string <oldDescription>5__3;

			private string <oldAvatarUrl>5__4;

			private bool <oldIntroType>5__5;

			private string <oldLanguage>5__6;

			private int <oldMinRank>5__7;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SetGuildInfoAsync>d__172 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public FeatureGuilds <>4__this;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TimeOutRemoveFragmentsHelp>d__187 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuilds <>4__this;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultRemoveFragmentsHelp>>.Awaiter <>u__1;

			private UniTask<DataRequestGuildFragmentsHelpClear>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<NetworkGuildInfo> m_OnGuildChanged;

		private Action<IDataModelArenaPlayer> m_OnArenaPlayerChanged;

		private Action m_OnJoinLeaveGuild;

		private Action<string> m_OnGuildRemoved;

		private Action<NetworkGuildInfo> m_OnGuildJoin;

		private Action m_OnGuildLeave;

		private Action m_OnSearchGuildsChanged;

		private Action<bool> m_OnRoleChanged;

		private Action m_OnGuildChatOpened;

		private Action m_OnGuildChatClosed;

		private Action<string> m_OnAnnouncementChanged;

		private Action<string> m_OnGuildArenaPlayerLeave;

		private Action m_OnGuildBossesChanged;

		private Action m_OnGuildInfoUpdated;

		private Action m_OnGuildWarsChanged;

		private Action m_OnFragmentRequestQueueChanged;

		private NetworkGuildBosses _guildBosses;

		private NetworkGuildWars _guildWars;

		private bool _isAnySetGuildInfo;

		private INetworkBackendGuildsApi _backendGuildsApi;

		private FeatureGuildChat _featureGuildChat;

		private IFeatureArena _featureArena;

		private IFeatureTimer _featureTimer;

		private IFeatureMissions _featureMissions;

		private IFeatureGuildBoss _featureGuildBoss;

		private IFeatureGods _featureGods;

		private IFeatureBattle _featureBattle;

		private IFeaturePlayer _featurePlayer;

		private IFeatureTutorial _featureTutorial;

		private IFeatureGuildWar _featureGuildWar;

		private DataFeatureGuilds _dataFeatureGuilds;

		private DataFeatureGuildShop _dataFeatureGuildShop;

		private DataFeatureRank _dataFeatureRank;

		private readonly List<NetworkGuildInfo> _searchGuilds;

		private string _searchGuildsNextCursor;

		private string _searchGuildsNameFilter;

		private bool? _searchGuildsIsOpen;

		private string _searchGuildsLanguage;

		private bool _isDirtySearchGuilds;

		private string _currentWarId;

		private readonly Queue<INetworkEventReceivedChannelMessage> _eventReceivedChannelMessages;

		private readonly Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)> _dataPlayersCache;

		private readonly Dictionary<string, Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)>> _championsAttackCache;

		private readonly Dictionary<string, Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)>> _championsDefendCache;

		private readonly Queue<string> _fragmentRequestQueue;

		public NetworkGuildInfo GuildInfo
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBosses GuildBosses
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildWars GuildWars
		{
			get
			{
				throw null;
			}
		}

		public string GuildShard
		{
			get
			{
				throw null;
			}
		}

		public string GuildId
		{
			get
			{
				throw null;
			}
		}

		public GuildRole GuildRole
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<NetworkGuildInfo> SearchGuilds
		{
			get
			{
				throw null;
			}
		}

		public int ActiveGuildJoinRequestCount
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int ActiveGuildBansCount
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public event Action<NetworkGuildInfo> OnGuildChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<IDataModelArenaPlayer> OnArenaPlayerChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnJoinLeaveGuild
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnGuildRemoved
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<NetworkGuildInfo> OnGuildJoin
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnGuildLeave
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnSearchGuildsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<bool> OnRoleChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnGuildChatOpened
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnGuildChatClosed
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnAnnouncementChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnGuildArenaPlayerLeave
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnGuildBossesChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnGuildInfoUpdated
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnGuildWarsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnFragmentRequestQueueChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void SetActiveGuildJoinRequestCount(int activeGuildApplicationsCount)
		{
			throw null;
		}

		public void SetActiveGuildBansCount(int activeGuildBansCount)
		{
			throw null;
		}

		public void SetGuildInfo(NetworkGuildInfo guildInfo, GuildChangeStatsType type = GuildChangeStatsType.None)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetShopSlotLootById(string slotId, IGameRandom random = null)
		{
			throw null;
		}

		public void UpdateShopSlotLoot(string slotId, IGameRandom random = null)
		{
			throw null;
		}

		public void JoinGuildInfo(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		public string GetSearchGuildsNextCursor()
		{
			throw null;
		}

		public bool IsNextLeader()
		{
			throw null;
		}

		public bool IsSupportGuilds()
		{
			throw null;
		}

		public UniTask AutoJoin()
		{
			throw null;
		}

		public void OpenGuilds(bool isLoadPanel = false, bool isOpenPopUps = true, Action callBack = null)
		{
			throw null;
		}

		private UniTask OpenGuildsAsync(bool isLoadPanel, bool isOpenPopUps, Action callBack, CancellationToken token)
		{
			throw null;
		}

		public void OpenGuild(NetworkGuildInfo guildInfo, bool isShowPreloader = false, bool isDisableSendWars = false)
		{
			throw null;
		}

		public void OpenPlayerInfo(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, IDataModelArenaLog log = null)
		{
			throw null;
		}

		private UniTask OpenPlayerInfoAsync(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool attackDeck, bool isPlayerInfoUpdated, IDataModelArenaLog log, CancellationToken token)
		{
			throw null;
		}

		public void OpenChampionInfo(NetworkGuildWarChampion champion, bool attackDeck = false, int deckIndex = -1, bool forceSelectButtonsState = false)
		{
			throw null;
		}

		private UniTask OpenChampionInfoAsync(NetworkGuildWarChampion champion, bool attackDeck, int deckIndex, bool forceSelectButtonsState, CancellationToken token)
		{
			throw null;
		}

		public UniTask<(bool, bool)> GuildSearch(string nameFilter, bool? isOpen, string language, CancellationToken token)
		{
			throw null;
		}

		public UniTask GuildSearchNext(CancellationToken token)
		{
			throw null;
		}

		public UniTask<NetworkGuildInfo> GetGuildInfo(CancellationToken token)
		{
			throw null;
		}

		public UniTask<NetworkGuildInfo> GuildAutoJoin(string language, bool guildPopup, CancellationToken token)
		{
			throw null;
		}

		public UniTask GuildJoinRequest(string guildId, string requestMessage, CancellationToken token)
		{
			throw null;
		}

		public UniTask GuildJoinAccept(string userId, string messageId, CancellationToken token)
		{
			throw null;
		}

		public UniTask GuildJoinReject(string userId, string messageId, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> GuildAnnouncementUpdate(string message, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> GuildUserPromote(string userId, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> GuildUserDemote(string userId, bool clearMessages, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> GuildLeave(CancellationToken token)
		{
			throw null;
		}

		public UniTask<NetworkUserInfo> GuildNextLeaderInfo(CancellationToken token)
		{
			throw null;
		}

		public UniTask GuildRequestFragmentsHelp(int maxFragmentsCount, string cardId, CancellationToken token)
		{
			throw null;
		}

		public UniTask GuildRequestFragmentSendHelp(IChatMessageFragmentsRequest message, int count, int chapterIndex, CancellationToken token)
		{
			throw null;
		}

		public bool IsQueueGuildRequestFragmentSendHelp(string helpId)
		{
			throw null;
		}

		public UniTask GuildRequestFragmentsHelpSpeedUp(string messageId, CancellationToken token)
		{
			throw null;
		}

		public UniTask<(NetworkGuildInfo, GuildJoinType)> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, CancellationToken token)
		{
			throw null;
		}

		public bool CheckCreateGuild()
		{
			throw null;
		}

		public bool IsHaveGuild()
		{
			throw null;
		}

		public bool IsMyGuild(string guildId)
		{
			throw null;
		}

		public bool IsUserGuild(NetworkGuildInfo guildInfo, string userId)
		{
			throw null;
		}

		public bool CheckRoleAction(ConfigEnums.GuildRoleAction roleAction)
		{
			throw null;
		}

		public NetworkUserInfo GetUserInfo(string userId)
		{
			throw null;
		}

		public TimeSpan GetFragmentsHelpRequestCooldownTime()
		{
			throw null;
		}

		public string GetLegendarySundayLeftTime()
		{
			throw null;
		}

		public bool CanSendAnnouncement(out TimeSpan leftTime)
		{
			throw null;
		}

		public bool CanSendFragmentsHelpRequest()
		{
			throw null;
		}

		public int GetAlerts()
		{
			throw null;
		}

		public int GetGuildChatAlerts()
		{
			throw null;
		}

		public int? GetGuildLevel()
		{
			throw null;
		}

		public int? GetCurrentGuildExp()
		{
			throw null;
		}

		public bool IsRoleChanged(out bool isPromoted)
		{
			throw null;
		}

		public void SaveRoleInPlayer()
		{
			throw null;
		}

		public bool IsNeedShowJoinedPopUp()
		{
			throw null;
		}

		public bool IsNeedShowKickedPopUp()
		{
			throw null;
		}

		public void JoinedPopUpShowed()
		{
			throw null;
		}

		public void KickedPopUpShowed()
		{
			throw null;
		}

		public UniTask<IReadOnlyList<IDataModelItem>> RequestGuildBuyShopItem(IConfigGuildShopSlot configGuildShopSlot, int buyCount, CancellationToken token)
		{
			throw null;
		}

		public void InvokeOnGuildChatClosed()
		{
			throw null;
		}

		public bool IsGuildShopTimerSlotLocked(IConfigGuildShopSlot slotConfig)
		{
			throw null;
		}

		public string GetGuildShopSlotTimerString(IConfigGuildShopSlot slotConfig)
		{
			throw null;
		}

		public string GetGuildShopResetTimeString()
		{
			throw null;
		}

		public string GetGuildQuestsResetTimeString()
		{
			throw null;
		}

		public UniTask<bool> RequestGuildAddExpAsync(int addExp, SourceData source, CancellationToken token)
		{
			throw null;
		}

		public void UpdateUserDamage(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty difficulty, long userDamage, int revision)
		{
			throw null;
		}

		public void OnUpdate(float deltaTime)
		{
			throw null;
		}

		private void UpdateInfoGuildBosses(NetworkGuildBosses guildBosses)
		{
			throw null;
		}

		private void UpdateChampionStatusInvoke(IEnumerable<NetworkGuildWarChampion> guildWarChampions)
		{
			throw null;
		}

		private void UpdateGuildWarInfos(IReadOnlyList<NetworkGuildWarInfo> guildWarInfos, bool isRemove)
		{
			throw null;
		}

		private void UpdateGuildWarGuildsInfo(IReadOnlyList<NetworkGuildInfo> guildsInfo, bool isRemove)
		{
			throw null;
		}

		private void UpdateGuildWarActions(IReadOnlyList<NetworkGuildWarAction> guildWarActions)
		{
			throw null;
		}

		private void UpdateGuildWarChampions(IReadOnlyList<NetworkGuildWarChampion> guildWarChampions, bool isRemove)
		{
			throw null;
		}

		private void RemoveInvalidGuildFromSearch(string guildId)
		{
			throw null;
		}

		private UniTask SetGuildInfoAsync(CancellationToken token)
		{
			throw null;
		}

		private UniTask ClearGuildData(CancellationToken token)
		{
			throw null;
		}

		private UniTask KickedAsync(CancellationToken token)
		{
			throw null;
		}

		private UniTask<(IDataModelArenaPlayer, NetworkGuildInfo)> LoadArenaPlayerInfo(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool isShowPreloader, CancellationToken token)
		{
			throw null;
		}

		private UniTask<(IDataModelArenaPlayer, NetworkGuildInfo)> LoadArenaPlayerInfo(NetworkGuildWarChampion champion, NetworkGuildInfo guildInfo, bool attackDeck, bool isShowPreloader, CancellationToken token)
		{
			throw null;
		}

		private UniTask LoadGuildInfo(string guildId, bool isShowPreloader, bool isDisableSendWars, CancellationToken token)
		{
			throw null;
		}

		private void OnUpdateGuildInfo(IEventBase eventBase)
		{
			throw null;
		}

		private void GuildChangedInvoke(NetworkGuildInfo guildInfo, GuildChangeStatsType type = GuildChangeStatsType.None)
		{
			throw null;
		}

		private void GuildBossesValidateDamages()
		{
			throw null;
		}

		private void GuildBossesChangedInvoke()
		{
			throw null;
		}

		private void OnGuildInfoUpdatedInvoke()
		{
			throw null;
		}

		private void GuildWarsChangedInvoke()
		{
			throw null;
		}

		private void ArenaPlayerChangedInvoke(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase)
		{
			throw null;
		}

		private void OmArenaPlayerLeave(IEventBase eventBase)
		{
			throw null;
		}

		private UniTask TimeOutRemoveFragmentsHelp(CancellationToken token)
		{
			throw null;
		}

		private void OnReceivedChannelMessage(IEventBase eventBase)
		{
			throw null;
		}

		private GuildRole GetUserGuildRole(string userId)
		{
			throw null;
		}

		private UniTask JoinGuildInfoAsync(NetworkGuildInfo guildInfo, CancellationToken token)
		{
			throw null;
		}

		private void UpdateGuild(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		private void UpdatePlayersCache(Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)> playersCache, NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		private void UpdateArenaPlayer(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		private void OnPlayerIsBannedChanged()
		{
			throw null;
		}

		private void OnTimerUpdated()
		{
			throw null;
		}

		private void CheckTutorialAutoChampions()
		{
			throw null;
		}

		private void GuildWarsValidate()
		{
			throw null;
		}

		public FeatureGuilds()
		{
			throw null;
		}

		private bool <get_GuildRole>b__88_0(NetworkUserInfo u)
		{
			throw null;
		}

		private bool <GuildJoinRequest>b__122_0(NetworkUserInfo u)
		{
			throw null;
		}

		private bool <OnUpdateGuildInfo>b__178_0(NetworkUserInfo u)
		{
			throw null;
		}
	}
	public class FeatureGuildBoss : FeatureBase, IFeatureGuildBoss, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <ChestClaim>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<(IDataModelGuildBossChest, IReadOnlyList<IDataModelItem>)> <>t__builder;

			public FeatureGuildBoss <>4__this;

			public IConfigGuildBoss bossConfig;

			public IConfigGuildBossDifficulty guildBossDifficulty;

			public CancellationToken token;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask<DataRequestGuildBossChestClaim>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetTopUsers>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<UserDamageInfo>> <>t__builder;

			public FeatureGuildBoss <>4__this;

			public IConfigGuildBoss guildBoss;

			public IConfigGuildBossDifficulty guildBossDifficulty;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultGuildBossUsersDamage>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildBossesStateChangedAsync>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildBoss <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestGuildBossesStateChanged>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SendDamage>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<long> <>t__builder;

			public FeatureGuildBoss <>4__this;

			public IConfigGuildBoss guildBoss;

			public IConfigGuildBossDifficulty guildBossDifficulty;

			public long damage;

			public CancellationToken token;

			private int <revision>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultGuildBossAddDamage>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnGuildBossesStateChanged;

		private Action<ConfigEnums.GuildBossType, ConfigEnums.GuildBossDifficulty> m_OnGuildBossChestClaimed;

		private IFeatureGuilds _featureGuilds;

		private IFeatureTimer _featureTimer;

		private IFeatureDecks _featureDecks;

		private INetworkBackendGuildsApi _backendGuildsApi;

		public event Action OnGuildBossesStateChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<ConfigEnums.GuildBossType, ConfigEnums.GuildBossDifficulty> OnGuildBossChestClaimed
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public bool IsSupportGuilds()
		{
			throw null;
		}

		public List<NetworkGuildBossRevision> GetRevisions()
		{
			throw null;
		}

		public int GetRevision(IConfigGuildBoss bossConfig)
		{
			throw null;
		}

		public bool IsActiveState(IConfigGuildBoss bossConfig)
		{
			throw null;
		}

		public bool IsOpenState(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		public TimeSpan GetTimerTimeSpan()
		{
			throw null;
		}

		public TimeSpan GetTimerTimeSpan(IConfigGuildBoss bossConfig)
		{
			throw null;
		}

		public IConfigGuildBoss GetActiveGuildBoss()
		{
			throw null;
		}

		public long GetReceivedDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		public long GetUserDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		public int GetChestCount(IConfigGuildBoss bossConfig)
		{
			throw null;
		}

		public int GetAlerts()
		{
			throw null;
		}

		public string GetChestActive(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		public bool CheckEnergy()
		{
			throw null;
		}

		public int GetEnergyCost()
		{
			throw null;
		}

		public bool IsAlreadyAttacked(string cardId)
		{
			throw null;
		}

		public bool CheckAlreadyAttacked()
		{
			throw null;
		}

		public bool IsAlreadyAttacked(int deckIndex)
		{
			throw null;
		}

		public UniTask<(IDataModelGuildBossChest, IReadOnlyList<IDataModelItem>)> ChestClaim(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token)
		{
			throw null;
		}

		public UniTask<long> SendDamage(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, long damage, CancellationToken token)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<UserDamageInfo>> GetTopUsers(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token)
		{
			throw null;
		}

		public bool IsUnlockedShow()
		{
			throw null;
		}

		public void SetUnlockedShow()
		{
			throw null;
		}

		public bool IsAlert()
		{
			throw null;
		}

		public void DisableAlert()
		{
			throw null;
		}

		public int GetAttackedCount(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		public NetworkGuildBossDifficultyUserAttackedLast GetUserAttackedLast(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		private int GetStartCircleSeconds(IConfigGuildBoss bossConfig)
		{
			throw null;
		}

		private void OnTimerUpdated()
		{
			throw null;
		}

		private List<(ConfigEnums.GuildBossType, int, bool, List<(ConfigEnums.GuildBossDifficulty, bool)>)> GetBossesState()
		{
			throw null;
		}

		private void CheckGuildBossesState()
		{
			throw null;
		}

		private UniTask GuildBossesStateChangedAsync(CancellationToken token)
		{
			throw null;
		}

		public FeatureGuildBoss()
		{
			throw null;
		}

		private bool <GetTimerTimeSpan>b__16_0(IConfigGuildBoss b)
		{
			throw null;
		}

		private bool <CheckAlreadyAttacked>b__27_0(IDeckCard c)
		{
			throw null;
		}

		private bool <IsAlreadyAttacked>b__28_0(IDeckCard c)
		{
			throw null;
		}
	}
	public class CandidateNextChatCursor
	{
		private readonly List<IApiChannelMessage> _messages;

		public IReadOnlyList<IApiChannelMessage> Messages
		{
			get
			{
				throw null;
			}
		}

		public string CacheableCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public CandidateNextChatCursor()
		{
			throw null;
		}

		public CandidateNextChatCursor(IEnumerable<IApiChannelMessage> messages, string cacheableCursor)
		{
			throw null;
		}

		public CandidateNextChatCursor(IEnumerable<IApiChannelMessage> messages)
		{
			throw null;
		}

		public CandidateNextChatCursor(CandidateNextChatCursor otherCandidateNextChatCursor, int limit)
		{
			throw null;
		}

		public void AddMessage(IApiChannelMessage message)
		{
			throw null;
		}

		public void RemoveMessages(IEnumerable<IApiChannelMessage> removeMessages)
		{
			throw null;
		}

		public void InsertToBeginMessages(IEnumerable<IApiChannelMessage> addMessages)
		{
			throw null;
		}
	}
	public abstract class BaseChatMessage : IBaseChatMessage
	{
		private IApiChannelMessage _message;

		private long _createTimeTicks;

		public IApiChannelMessage Message
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessage MessageInfo
		{
			get
			{
				throw null;
			}
		}

		public long CreateTimeTicks
		{
			get
			{
				throw null;
			}
		}

		protected BaseChatMessage(IApiChannelMessage message, NetworkChatMessage messageInfo)
		{
			throw null;
		}

		public virtual void UpdateMessage(IApiChannelMessage newMessage)
		{
			throw null;
		}

		public virtual bool IsNeedRemoveMessageAfterUpdate()
		{
			throw null;
		}

		private void SetMessage(IApiChannelMessage message)
		{
			throw null;
		}
	}
	public class ChatLoadingFake : BaseChatMessage, IChatLoadingFake, IBaseChatMessage
	{
		public ChatLoadingFake()
		{
			throw null;
		}
	}
	public class ChatMessage : BaseChatMessage, IChatMessage, IBaseChatMessage
	{
		public NetworkUserInfo UserInfo
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ChatMessage(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo)
		{
			throw null;
		}

		public void UpdateUserInfo(NetworkUserInfo userInfo)
		{
			throw null;
		}
	}
	public class ChatMessageAnnouncement : BaseChatMessage, IChatMessageAnnouncement, IBaseChatMessage
	{
		public NetworkChatMessageContentGuildAnnouncement ContentGuildAnnouncement
		{
			get
			{
				throw null;
			}
		}

		public ChatMessageAnnouncement(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentGuildAnnouncement contentGuildAnnouncement)
		{
			throw null;
		}
	}
	public class ChatMessageFragmentsRequest : ChatMessage, IChatMessageFragmentsRequest, IChatMessage, IBaseChatMessage
	{
		private NetworkChatMessageContentFragmentRequest _contentFragmentRequest;

		public bool IsDonationLimit
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public NetworkChatMessageContentFragmentRequest ContentFragmentRequest
		{
			get
			{
				throw null;
			}
		}

		public ChatMessageFragmentsRequest(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo, NetworkChatMessageContentFragmentRequest contentFragmentsRequest)
		{
			throw null;
		}

		public override void UpdateMessage(IApiChannelMessage newMessage)
		{
			throw null;
		}

		public override bool IsNeedRemoveMessageAfterUpdate()
		{
			throw null;
		}

		private void UpdateDonationLimit()
		{
			throw null;
		}
	}
	public class ChatMessageGuildCreate : BaseChatMessage
	{
		public ChatMessageGuildCreate(IApiChannelMessage message, NetworkChatMessage messageInfo)
		{
			throw null;
		}
	}
	public class ChatMessageGuildEdit : BaseChatMessage, IChatMessageGuildEdit, IBaseChatMessage
	{
		public NetworkChatMessageContentGuildEdit ContentGuildEdit
		{
			get
			{
				throw null;
			}
		}

		public ChatMessageGuildEdit(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentGuildEdit contentGuildEdit)
		{
			throw null;
		}
	}
	public class ChatMessageInfo : BaseChatMessage
	{
		public ChatMessageInfo(IApiChannelMessage message, NetworkChatMessage messageInfo)
		{
			throw null;
		}
	}
	public class ChatMessageInitiator : BaseChatMessage, IChatMessageInitiator, IBaseChatMessage
	{
		public NetworkChatMessageContentInitiator ContentInitiator
		{
			get
			{
				throw null;
			}
		}

		public ChatMessageInitiator(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentInitiator contentInitiator)
		{
			throw null;
		}
	}
	public class ChatMessageJoinRequest : ChatMessage, IChatMessageJoinRequest, IChatMessage, IBaseChatMessage
	{
		public NetworkChatMessageContentJoinRequest ContentJoinRequest
		{
			get
			{
				throw null;
			}
		}

		public ChatMessageJoinRequest(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo, NetworkChatMessageContentJoinRequest contentJoinRequest)
		{
			throw null;
		}
	}
	public class ChatMessageText : ChatMessage, IChatMessageText, IChatMessage, IBaseChatMessage
	{
		public string MessageText
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ChatMessageText(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContent contentMessage)
		{
			throw null;
		}

		public override void UpdateMessage(IApiChannelMessage newMessage)
		{
			throw null;
		}
	}
	public class ChatMessageTransfer : BaseChatMessage, IChatMessageTransfer, IBaseChatMessage
	{
		public NetworkChatMessageContentTransfer ContentTransfer
		{
			get
			{
				throw null;
			}
		}

		public ChatMessageTransfer(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentTransfer contentTransfer)
		{
			throw null;
		}
	}
	public class ChatNewMessagesLabel : BaseChatMessage, IChatNewMessagesLabel, IBaseChatMessage
	{
		public ChatNewMessagesLabel()
		{
			throw null;
		}
	}
	public class FeatureGuildChat : FeatureBase, IFeatureGuildChat, IFeature, IFeatureUpdate
	{
		private sealed class <>c__DisplayClass65_0
		{
			public INetworkRealtimeSubsystem realtimeSubsystem;

			public <>c__DisplayClass65_0()
			{
				throw null;
			}

			internal bool <StartChatInternalAsync>b__0()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckToClearCursor>d__66 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IError error;

			public CancellationToken token;

			private UniTask<DataRequestGuildChatSetCursor>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetMessagesAsync>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkResultListChannelMessages> <>t__builder;

			public FeatureGuildChat <>4__this;

			public CancellationToken token;

			public bool isNext;

			public bool isSetDirty;

			private CancellationTokenSource <sourceManual>5__2;

			private CancellationTokenSource <sourceCombined>5__3;

			private UniTask<NetworkResultListChannelMessages>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetMessagesInternalAsync>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkResultListChannelMessages> <>t__builder;

			public FeatureGuildChat <>4__this;

			public bool isNext;

			public CancellationToken token;

			public bool isSetDirty;

			private bool <isUseNextCursor>5__2;

			private NetworkRequestBase2<NetworkResultListChannelMessages> <requestMessages>5__3;

			private UniTask<NetworkRequestBase2<NetworkResultListChannelMessages>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Restart>d__99 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildChat <>4__this;

			private CancellationToken <token>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SaveLastReadMessageAsync>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildChat <>4__this;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultListChannelMessages>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private UniTask<DataRequestGuildChatSetCursor>.Awaiter <>u__3;

			private UniTask<DataRequestGuildChatSetLastReadMessage>.Awaiter <>u__4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SaveLastReadMessageReplacedAsync>d__92 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildChat <>4__this;

			public CancellationToken token;

			private CancellationTokenSource <sourceManual>5__2;

			private CancellationTokenSource <sourceCombined>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartChatAsync>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildChat <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartChatInternalAsync>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildChat <>4__this;

			public CancellationToken token;

			private <>c__DisplayClass65_0 <>8__1;

			private NetworkResultListChannelMessages <requestMessages>5__2;

			private UniTask<NetworkGuildInfo>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private UniTask<NetworkRequestBase2<NetworkResultJoinChat>>.Awaiter <>u__3;

			private UniTask<NetworkResultListChannelMessages>.Awaiter <>u__4;

			private UniTask<DataRequestGuildChatSetCursor>.Awaiter <>u__5;

			private UniTask<NetworkRequestBase2<NetworkResultListChannelMessages>>.Awaiter <>u__6;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WriteTextMessage>d__72 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildChat <>4__this;

			public CancellationToken token;

			public string message;

			private UniTask.Awaiter <>u__1;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__2;

			private UniTask<DataRequestGuildChatSetSentMessagesCount>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const int ChatProtocol = 1;

		public const int ChatProtocolLegacy = -1;

		private Action m_OnWorkChatChanged;

		private Action m_OnMessagesChanged;

		private Action m_OnUsersChanged;

		private Action m_OnLastReadMessageChanged;

		private IFeatureGuilds _featureGuilds;

		private IFeatureTimer _featureTimer;

		private IFeatureArena _featureArena;

		private DataFeatureRank _dataFeatureRank;

		private INetworkBackendGuildsApi _backendGuildsApi;

		private bool _isWorkChat;

		private bool _isGetAllMessages;

		private bool _forward;

		private bool _isBackForwardOverride;

		private string _channelId;

		private readonly List<BaseChatMessage> _messages;

		private readonly List<BaseChatMessage> _onlyMessages;

		private readonly List<BaseChatMessage> _newMessages;

		private readonly List<BaseChatMessage> _oldMessages;

		private string _prevCursor;

		private string _nextCursor;

		private string _oldPrevCursor;

		private readonly Queue<INetworkEventReceivedChannelMessage> _eventReceivedChannelMessages;

		private bool _isDirtyMessages;

		private readonly Dictionary<string, IUserPresence> _users;

		private bool _isDirtyUsers;

		private bool _isCleaning;

		private ChatNewMessagesLabel _newMessagesLabel;

		private readonly List<CandidateNextChatCursor> _candidatesNextChatCursor;

		private readonly List<CandidateNextChatCursor> _newCandidatesNextChatCursor;

		private UniTask _startChatInternalAsync;

		private UniTask _saveLastReadMessageAsync;

		private int _lastReadMessageIndex;

		private string _lastReadMessageId;

		private long _lastReadMessageCreateTime;

		private NetworkResultListChannelMessages _newMessagesRequest;

		private CancellationTokenSource _connectTokenSourceManual;

		private CancellationTokenSource _connectTokenSourceCombined;

		private CancellationTokenSource _getMessagesSourceManual;

		private CancellationTokenSource _saveTokenSourceManual;

		public bool IsWorkChat
		{
			get
			{
				throw null;
			}
		}

		public CancellationToken Token
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IBaseChatMessage> Messages
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, IUserPresence> Users
		{
			get
			{
				throw null;
			}
		}

		public event Action OnWorkChatChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnMessagesChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnUsersChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnLastReadMessageChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public string GetPrevCursor()
		{
			throw null;
		}

		public string GetNextCursor()
		{
			throw null;
		}

		public bool IsAutoLoadPrev()
		{
			throw null;
		}

		public bool IsAutoLoadNext()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public bool IsSupportGuilds()
		{
			throw null;
		}

		public UniTask StartChatAsync(CancellationToken token)
		{
			throw null;
		}

		private UniTask StartChatInternalAsync(CancellationToken token)
		{
			throw null;
		}

		public UniTask CheckToClearCursor(IError error, CancellationToken token)
		{
			throw null;
		}

		public UniTask<NetworkResultListChannelMessages> GetMessagesAsync(bool isNext, bool isSetDirty, CancellationToken token)
		{
			throw null;
		}

		private UniTask<NetworkResultListChannelMessages> GetMessagesInternalAsync(bool isNext, bool isSetDirty, CancellationToken token)
		{
			throw null;
		}

		private void CheckMergeOldMessages()
		{
			throw null;
		}

		public IChatNewMessagesLabel UpdateNewMessagesLabel()
		{
			throw null;
		}

		public bool SaveLastReadMessage(string lastReadMessageId, ref long lastReadMessageCreateTime)
		{
			throw null;
		}

		public UniTask WriteTextMessage(string message, CancellationToken token)
		{
			throw null;
		}

		public int GetNewCount(string lastReadMessageId)
		{
			throw null;
		}

		public void TransitionToNewMessages()
		{
			throw null;
		}

		public void TransitionToNewMessagesEnd()
		{
			throw null;
		}

		public int GetFragmentRequestsCount(IBaseChatMessage visibleElement, bool isUp)
		{
			throw null;
		}

		public void CheckGuildFragments(NetworkGuildData guildData)
		{
			throw null;
		}

		public int GetJoinRequestCount()
		{
			throw null;
		}

		public void OnUpdate(float deltaTime)
		{
			throw null;
		}

		private void OnSocketConnected()
		{
			throw null;
		}

		private void OnSocketClosed()
		{
			throw null;
		}

		private void Kill()
		{
			throw null;
		}

		private void Clear()
		{
			throw null;
		}

		private void OnReceivedChannelMessage(IEventBase eventBase)
		{
			throw null;
		}

		private void OnReceivedChannelPresence(IEventBase eventBase)
		{
			throw null;
		}

		private void AddUsers(IEnumerable<IUserPresence> users)
		{
			throw null;
		}

		private void UpdateMessage(int index, BaseChatMessage chatMessage, IApiChannelMessage message)
		{
			throw null;
		}

		private void UpdateJoinRequest(BaseChatMessage baseMessage, NetworkChatMessage messageInfo)
		{
			throw null;
		}

		private void RemoveMessage(int index, BaseChatMessage chatMessage)
		{
			throw null;
		}

		private void AddMessage(IApiChannelMessage message, int index = -1, bool isSetDirty = true, bool isMainList = true)
		{
			throw null;
		}

		private void AddMessageInLastCandidateNextChatCursor(List<CandidateNextChatCursor> candidates, IApiChannelMessage message)
		{
			throw null;
		}

		private UniTask SaveLastReadMessageReplacedAsync(CancellationToken token)
		{
			throw null;
		}

		private UniTask SaveLastReadMessageAsync(CancellationToken token)
		{
			throw null;
		}

		private void CheckFragmentsHelp(BaseChatMessage message)
		{
			throw null;
		}

		private void OnRoleChanged(bool isPromoted)
		{
			throw null;
		}

		private void OnGuildChanged(NetworkGuildInfo guildInfo)
		{
			throw null;
		}

		private void UpdateUserInfo(NetworkUserInfo userInfo)
		{
			throw null;
		}

		private void UpdateUserInfo(List<BaseChatMessage> messages, NetworkUserInfo userInfo)
		{
			throw null;
		}

		private UniTask Restart()
		{
			throw null;
		}

		public FeatureGuildChat()
		{
			throw null;
		}

		private bool <StartChatAsync>b__64_0()
		{
			throw null;
		}

		private void <SaveLastReadMessage>b__71_1(DataRequestGuildChatSetLastReadMessage _)
		{
			throw null;
		}

		private bool <WriteTextMessage>b__72_0()
		{
			throw null;
		}

		private void <RemoveMessage>b__89_0(DataRequestGuildChatSetLastReadMessage _)
		{
			throw null;
		}

		private bool <Restart>b__99_0()
		{
			throw null;
		}
	}
	public class FeatureGuildWar : FeatureBase, IFeatureGuildWar, IFeature
	{
		private sealed class <>c__DisplayClass112_0
		{
			public DateTime utcTime;

			public TimeSpan rewardTime;

			public FeatureGuildWar <>4__this;

			public <>c__DisplayClass112_0()
			{
				throw null;
			}

			internal bool <HandleDailyRewards>b__0(NetworkGuildWarInfo wi)
			{
				throw null;
			}

			internal bool <HandleDailyRewards>b__1(NetworkGuildWarInfo warInfo)
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckDailyReward>d__95 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public CancellationToken token;

			private DataRequestGuildWarClaimDailyRewards <request>5__2;

			private UniTask<DataRequestGuildWarClaimDailyRewards>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckWeeklyReward>d__96 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureGuildWar <>4__this;

			public bool isAddRewards;

			private IDataModelGuildWarSeasonReward <reward>5__2;

			private NetworkGuildWarMetadataLeaderboard <leaderboard>5__3;

			private DataRequestGuildWarClaimWeeklyRewards <request>5__4;

			private UniTask<DataRequestGuildWarClaimWeeklyRewards>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClaimWeeklyReward>d__97 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public NetworkGuildWarMetadataLeaderboard leaderboard;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <FillDecks>d__101 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IEnumerable<NetworkGuildWarChampion> champions;

			public bool attackDeck;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultDecksGet>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <FillDecks>d__114 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IEnumerable<NetworkGuildWarChampion> championsAttack;

			public IEnumerable<NetworkGuildWarChampion> championsDefend;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultDecksGet>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <FillDecks>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IReadOnlyList<IGuildWarBastionInfo> bastionInfos;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultDecksGet>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetGuildLeaderboard>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<NetworkGuildWarLeaderboard>> <>t__builder;

			public FeatureGuildWar <>4__this;

			public int week;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultGetGuildLeaderboard>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildWarBattleBegan>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkGuildWarAction> <>t__builder;

			public FeatureGuildWar <>4__this;

			public string userIdAttacker;

			public string userIdDefender;

			public string userDeckIdAttacker;

			public string userDeckIdDefender;

			public int userDpAttacker;

			public int userDpDefender;

			public int position;

			public int battleStartDpDefender;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildWarBattleComplete>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> <>t__builder;

			public FeatureGuildWar <>4__this;

			public NetworkGuildWarAction guildWarAction;

			public string defenderDeckId;

			public List<string> defenderKilledCards;

			public int cardsCount;

			public int pointsAll;

			public CancellationToken token;

			private NetworkRequestBase2<NetworkResultGuildWarBattleResult> <requestGuildWarBattleComplete>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildWarBattleEmpty>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<NetworkGuildWarAction>> <>t__builder;

			public FeatureGuildWar <>4__this;

			public string wardId;

			public CancellationToken token;

			private List<NetworkGuildWarAction> <sendActions>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildWarGodBattleBegan>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkGuildWarAction> <>t__builder;

			public FeatureGuildWar <>4__this;

			public string userIdAttacker;

			public string userIdDefender;

			public string userDeckIdAttacker;

			public string userDeckIdDefender;

			public int userDpAttacker;

			public int userDpDefender;

			public int position;

			public int battleStartDpDefender;

			public int userAltarHpDefender;

			public int battleStartAltarHpDefender;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildWarGodBattleComplete>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>> <>t__builder;

			public FeatureGuildWar <>4__this;

			public NetworkGuildWarAction guildWarAction;

			public string defendDeckId;

			public int pointsAll;

			public int altarDamageReceived;

			public CancellationToken token;

			private NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> <requestGuildWarBattleComplete>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GuildWarsStateChangedAsync>d__110 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public NetworkGuildWarInfo currentWar;

			public CancellationToken token;

			private UniTask<DataRequestGuildWarChanged>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <HandleDailyRewards>d__112 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public CancellationToken token;

			private <>c__DisplayClass112_0 <>8__1;

			private UniTask<DataRequestGuildWarUpdateDailyRewards>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <HandleWeeklyRewards>d__113 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public CancellationToken token;

			private UniTask<DataRequestGuildWarUpdateWeeklyRewards>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnGuildWarsChangedAsync>d__111 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OpenChampionsPopUpAsync>d__115 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public string warId;

			public string guildId;

			public bool isPlanningState;

			public CancellationToken token;

			private bool <roleAction>5__2;

			private bool <isWar>5__3;

			private (int, int) <score>5__4;

			private List<NetworkGuildWarChampion> <champions>5__5;

			private NetworkGuildInfo <guildInfo>5__6;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OpenGuildWarTopWarriorsPopUpAsync>d__116 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public string warId;

			public CancellationToken token;

			private bool <isCurrentWar>5__2;

			private IEnumerable<NetworkGuildWarChampion> <championsAttack>5__3;

			private IEnumerable<NetworkGuildWarChampion> <championsDefend>5__4;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SelectDeck>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureGuildWar <>4__this;

			public ConfigEnums.GuildWarPosition warPosition;

			public int slot;

			public int deckIndex;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateChampions>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureGuildWar <>4__this;

			public List<string> userIds;

			public bool autoChampions;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnDailyRewardsChanged;

		private IFeatureGuilds _featureGuilds;

		private IFeatureTimer _featureTimer;

		private IFeatureDecks _featureDecks;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureAlerts _featureAlerts;

		private IFeatureGodsDecks _featureGodsDecks;

		private ILocalization _localization;

		private DataFeatureGuildWar _dataFeatureGuildWar;

		private DataFeatureCardsStats _dataFeatureCardsStats;

		private INetworkBackendGuildsApi _backendGuildsApi;

		private readonly Dictionary<string, (IEnumerable<NetworkGuildWarChampion>, IEnumerable<NetworkGuildWarChampion>)> _championsCache;

		public NetworkGuildWarAction CurrentBattleWarAction
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkGuildWarChampion DefenderChampion
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<IDataModelCard> TestFightCards
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public event Action OnDailyRewardsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public string GetLeagueName(ConfigEnums.GuildWarLeague league)
		{
			throw null;
		}

		public string GetCastlePositionName(ConfigEnums.GuildWarPosition bastion)
		{
			throw null;
		}

		public bool IsAvailableGuildWars()
		{
			throw null;
		}

		public bool IsGuildWarsOld()
		{
			throw null;
		}

		public int GetAllPointsFromSlot(string warId)
		{
			throw null;
		}

		public int GetCapturePointsFromBastion(string warId, ConfigEnums.GuildWarPosition position)
		{
			throw null;
		}

		private float GetPointsFactor(string warId)
		{
			throw null;
		}

		public UniTask<NetworkGuildWarAction> GuildWarBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, CancellationToken token)
		{
			throw null;
		}

		public UniTask<NetworkGuildWarAction> GuildWarGodBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, CancellationToken token)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<NetworkGuildWarAction>> GuildWarBattleEmpty(string wardId, CancellationToken token)
		{
			throw null;
		}

		public UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> GuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<string> defenderKilledCards, int cardsCount, int pointsAll, CancellationToken token)
		{
			throw null;
		}

		public UniTask<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>> GuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defendDeckId, int pointsAll, int altarDamageReceived, CancellationToken token)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<NetworkGuildWarLeaderboard>> GetGuildLeaderboard(int week, CancellationToken token)
		{
			throw null;
		}

		public NetworkGuildWarInfo GetGuildWarInfo(string warId)
		{
			throw null;
		}

		public string GetWarEndTimeString(string warId)
		{
			throw null;
		}

		public string GetNextWarStartTimeString()
		{
			throw null;
		}

		public string GetPreviousWeekDateString()
		{
			throw null;
		}

		public DateTime GetNextWarStartTime()
		{
			throw null;
		}

		public IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId)
		{
			throw null;
		}

		private IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		private (int, int) GetGuildWarScore(string warId, string guildId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public (int, int) GetGuildWarScore(string warId)
		{
			throw null;
		}

		public int GetGuildWarBastionScore(string warId, ConfigEnums.GuildWarPosition bastion, bool isOffense)
		{
			throw null;
		}

		private Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopAttackers(string warId, string guildId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopAttackers(string warId)
		{
			throw null;
		}

		private Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopDefenders(string warId, string guildId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopDefenders(string warId)
		{
			throw null;
		}

		public (BigNumber, int) CalculateUserDecksPower(NetworkUserInfo userInfo)
		{
			throw null;
		}

		public UniTask UpdateChampions(List<string> userIds, bool autoChampions, CancellationToken token)
		{
			throw null;
		}

		private bool IsCurrentWar(NetworkGuildWarInfo warInfo, bool isCheckEmptyWar = true)
		{
			throw null;
		}

		public bool IsCurrentWar(string warId)
		{
			throw null;
		}

		public string GetGuildWarLogPopUpTitle(NetworkGuildWarInfo warInfo)
		{
			throw null;
		}

		public string GetGuildWarStartDateString(NetworkGuildWarInfo warInfo)
		{
			throw null;
		}

		public NetworkGuildInfo GetEnemyGuildInfo(string guildId)
		{
			throw null;
		}

		public NetworkGuildInfo GetEnemyGuildInfoAtUserId(string userId)
		{
			throw null;
		}

		public IReadOnlyList<GuildWarDay> GetCurrentWeek()
		{
			throw null;
		}

		public IReadOnlyList<GuildWarDay> GetPreviousWeek()
		{
			throw null;
		}

		public NetworkGuildWarInfo GetCurrentWar(bool isCheckEmptyWar = true)
		{
			throw null;
		}

		public NetworkGuildWarInfo GetWar(DateTime timeUtc)
		{
			throw null;
		}

		public bool IsInWar()
		{
			throw null;
		}

		private IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId)
		{
			throw null;
		}

		public IEnumerable<NetworkGuildWarChampion> GetAllChampions(string warId, string guildId)
		{
			throw null;
		}

		public IEnumerable<NetworkGuildWarChampion> GetPlanedActiveChampions()
		{
			throw null;
		}

		public IEnumerable<NetworkGuildWarChampion> GetPlanedAllChampions()
		{
			throw null;
		}

		public NetworkGuildWarChampion GetPlanedSelfChampion()
		{
			throw null;
		}

		public NetworkGuildWarChampion GetSelfChampion(string warId)
		{
			throw null;
		}

		public NetworkGuildWarChampion GetCurrentSelfChampion()
		{
			throw null;
		}

		public void OpenGuildWarInfoPopUp(ConfigEnums.GuildWarLeague league = ConfigEnums.GuildWarLeague.None, bool showRules = false)
		{
			throw null;
		}

		public void OpenGuildWarLogPopUp(string warId)
		{
			throw null;
		}

		public void OpenGuildWarTopWarriorsPopUp(string warId)
		{
			throw null;
		}

		public void OpenChampionsPopUp(string warId, string guildId, bool isPlanningState)
		{
			throw null;
		}

		public bool IsLockMapLocation(ConfigEnums.GuildWarPosition warPosition, IEnumerable<NetworkGuildWarAction> actions)
		{
			throw null;
		}

		public bool IsCaptureBastionBattleEmpty(string warId, int position)
		{
			throw null;
		}

		public UniTask FillDecks(IReadOnlyList<IGuildWarBastionInfo> bastionInfos, CancellationToken token)
		{
			throw null;
		}

		public int ConvertPosition(ConfigEnums.GuildWarPosition warPosition, int deckIndex)
		{
			throw null;
		}

		public (ConfigEnums.GuildWarPosition, int) ConvertPosition(int position)
		{
			throw null;
		}

		public UniTask<bool> SelectDeck(ConfigEnums.GuildWarPosition warPosition, int deckIndex, int slot, CancellationToken token)
		{
			throw null;
		}

		public bool IsCurrentWarChampion(string userId)
		{
			throw null;
		}

		public IReadOnlyList<IGuildWarBastionInfo> GetBastionInfos(string warId, IConfigGuildWarMapLocation locationConfig, bool isDefense, IReadOnlyList<IGuildWarBastionInfo> lastData)
		{
			throw null;
		}

		public NetworkGuildWarChampion GetChampion(string warId, string userId)
		{
			throw null;
		}

		private NetworkGuildWarChampion GetChampion(string warId, string userId, NetworkGuildWars guildWars)
		{
			throw null;
		}

		public IReadOnlyList<IGuildWarBastionInfo> GetBastionInfosNextWar(IConfigGuildWarMapLocation locationConfig, IReadOnlyList<IGuildWarBastionInfo> lastData)
		{
			throw null;
		}

		public bool IsInFightAction(NetworkGuildWarAction action)
		{
			throw null;
		}

		public void SetDisableNewWarAlert()
		{
			throw null;
		}

		public int GetGuildWarsRewardsAlert()
		{
			throw null;
		}

		public bool IsDailyReward(string warId)
		{
			throw null;
		}

		public UniTask CheckDailyReward(CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> CheckWeeklyReward(bool isAddRewards)
		{
			throw null;
		}

		public UniTask ClaimWeeklyReward(NetworkGuildWarMetadataLeaderboard leaderboard, IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}

		public (int, int) CalculateDeckPower(NetworkUserInfo userInfo, bool isGodSlot)
		{
			throw null;
		}

		public (int, int) CalculateAltarHealth(NetworkUserInfo userInfo)
		{
			throw null;
		}

		public string GetGuildWarDayOfWeekString(string dayOfWeek)
		{
			throw null;
		}

		public UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> champions, bool attackDeck, CancellationToken token)
		{
			throw null;
		}

		public bool IsDefenderDead(NetworkGuildWarAction action)
		{
			throw null;
		}

		private bool IsCaptureBastionBattleEmpty(IConfigGuildWarMapLocation locationConfig, string warId, int emptySlots)
		{
			throw null;
		}

		private int CalculateWarCompleteActions(string warId, IConfigGuildWarMapLocation locationConfig)
		{
			throw null;
		}

		private IReadOnlyList<GuildWarDay> GetWeek(DateTime monday)
		{
			throw null;
		}

		private bool IsSupportGuilds()
		{
			throw null;
		}

		private void OnGuildLeave()
		{
			throw null;
		}

		private void ClearCache()
		{
			throw null;
		}

		private void OnTimerUpdated()
		{
			throw null;
		}

		private UniTask GuildWarsStateChangedAsync(NetworkGuildWarInfo currentWar, CancellationToken token)
		{
			throw null;
		}

		private UniTask OnGuildWarsChangedAsync(CancellationToken token)
		{
			throw null;
		}

		private UniTask HandleDailyRewards(CancellationToken token)
		{
			throw null;
		}

		private UniTask HandleWeeklyRewards(CancellationToken token)
		{
			throw null;
		}

		private UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> championsAttack, IEnumerable<NetworkGuildWarChampion> championsDefend, CancellationToken token)
		{
			throw null;
		}

		private UniTask OpenChampionsPopUpAsync(string warId, string guildId, bool isPlanningState, CancellationToken token)
		{
			throw null;
		}

		private UniTask OpenGuildWarTopWarriorsPopUpAsync(string warId, CancellationToken token)
		{
			throw null;
		}

		public bool IsAlreadyAttacked(IDeckCard deckCard)
		{
			throw null;
		}

		public bool IsAlreadyAttacked(int deckIndex, ConfigEnums.DeckType deckType)
		{
			throw null;
		}

		public bool CheckEnergy()
		{
			throw null;
		}

		public bool CheckAlreadyAttacked()
		{
			throw null;
		}

		public int GetFilledDecksCount()
		{
			throw null;
		}

		public DateTime GetTime()
		{
			throw null;
		}

		public DateTime GetCurrentMonday(DateTime currentDate)
		{
			throw null;
		}

		private void OnGuildWarDailyRewardsChanged()
		{
			throw null;
		}

		private bool CheckVersion()
		{
			throw null;
		}

		private long GetNextWarStartTimeTicks()
		{
			throw null;
		}

		public FeatureGuildWar()
		{
			throw null;
		}

		private bool <GetPlanedSelfChampion>b__73_0(NetworkGuildWarChampion c)
		{
			throw null;
		}

		private bool <IsLockMapLocation>b__80_0(NetworkGuildWarAction a)
		{
			throw null;
		}
	}
	public class GuildWarBastionInfo : IGuildWarBastionInfo
	{
		public NetworkGuildWarAction Action
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildWarChampion Champion
		{
			get
			{
				throw null;
			}
		}

		public string DeckId
		{
			get
			{
				throw null;
			}
		}

		public int DeckIndex
		{
			get
			{
				throw null;
			}
		}

		public int SumAttackPoints
		{
			get
			{
				throw null;
			}
		}

		public GuildWarBastionInfo(NetworkGuildWarAction action, NetworkGuildWarChampion champion, string deckId, int deckIndex, int sumAttackPoints)
		{
			throw null;
		}

		public GuildWarBastionInfo(NetworkGuildWarChampion champion, string deckId, int deckIndex)
		{
			throw null;
		}
	}
	public class FeatureLiveOps : FeatureBase, IFeatureLiveOps, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <AsyncStartedPopUpShowed>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public FeatureLiveOps <>4__this;

			public string id;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckToClaimSummonGuaranteedCard>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLiveOps <>4__this;

			public CancellationToken token;

			private IEnumerator<KeyValuePair<string, IDataModelLiveOps>> <>7__wrap1;

			private IConfigLiveOpsEvent <liveOpsConfig>5__3;

			private SummonLiveOpsClaimRewardRequest <request>5__4;

			private UniTask<SummonLiveOpsClaimRewardRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <EndedPopUpClaimRewards>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string id;

			public CancellationToken token;

			public FeatureLiveOps <>4__this;

			private UniTask<DataRequestLiveOpsEndedPopup>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <EndedPopUpEmptyRewards>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLiveOps <>4__this;

			public string id;

			private UniTask<DataRequestLiveOpsEndedEmptyPopup>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnLiveOpsEndedAsync>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLiveOps <>4__this;

			public IDataEventLiveOpsEnded eventLiveOpsEnded;

			public CancellationToken token;

			private int <position>5__2;

			private int <points>5__3;

			private IConfigLiveOpsEvent <eventConfig>5__4;

			private bool <isDefaultPurchased>5__5;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask<DataRequestLiveOpsEnd>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryUpdateLeaderboard>d__99 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public CancellationToken token;

			public FeatureLiveOps <>4__this;

			public string liveOpsId;

			public bool isLocalBoard;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateLeaderboard>d__100 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public CancellationToken token;

			public bool isLocalBoard;

			public string liveOpsId;

			public bool wasEnded;

			public FeatureLiveOps <>4__this;

			private bool <isSuccess>5__2;

			private Dictionary<string, List<ILiveOpsEntity>> <entriesByEventId>5__3;

			private UniTask<DataLiveOpsRequest>.Awaiter <>u__1;

			private UniTask<NetworkRequestBase2<NetworkResultLiveOps>>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnLiveOpsRefresh;

		private Action<string> m_OnLiveOpsStatusChanged;

		private Action<string> m_OnLiveOpsScoreChanged;

		private readonly Dictionary<string, List<ILiveOpsEntity>> _entries;

		private readonly Dictionary<string, int> _liveOpsGroups;

		private readonly HashSet<string> _endedLiveOpsIds;

		private IFeatureTimer _featureTimer;

		private IFeatureDecks _featureDecks;

		private IFeatureArena _featureArena;

		private IFeatureResources _featureResources;

		private IFeaturePlayer _featurePlayer;

		private IFeatureSubscribe _featureSubscribe;

		private IFeatureBattlePass _featureBattlePass;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureShopPacks _featureShopPacks;

		private IFeatureTrophyRoad _featureTrophyRoad;

		private IFeatureSeason _featureSeason;

		private IFeatureSummon _featureSummon;

		private IFeatureIAP _featureIAP;

		private ILocalization _localization;

		private DataFeatureLiveOps _dataFeatureLiveOps;

		private DataFeatureRank _dataFeatureRank;

		private const int FREQUENTLY_UPDATE_SECONDS_THRESHOLD = 120;

		private const int UPDATE_LEADERBOARD_DELAY = 5000;

		private const int UPDATE_LOCAL_LEADERBOARD_DELAY = 1000;

		private UniTask _updateLeaderboardDelayTask;

		private const string LocalizeKey = "Windows.Event.";

		public bool IsLocked
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, List<IDataModelMission>> LiveOpsMissions
		{
			get
			{
				throw null;
			}
		}

		public event Action OnLiveOpsRefresh
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnLiveOpsStatusChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string> OnLiveOpsScoreChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void OnInvokeLiveOpsScoreChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void OnInvokeLiveOpsRefresh(IEventBase eventBase)
		{
			throw null;
		}

		private void OnInvokeLiveOpsStatusChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void OnLiveOpsEnded(IEventBase eventBase)
		{
			throw null;
		}

		private UniTask OnLiveOpsEndedAsync(IDataEventLiveOpsEnded eventLiveOpsEnded, CancellationToken token)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetEventConfig(string eventId)
		{
			throw null;
		}

		public IConfigLiveOpsGroup GetEventGroup(string eventId)
		{
			throw null;
		}

		public IReadOnlyList<string> GetLiveOpsIdsByGroupId(string groupId)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetActiveLiveOpsEventByType(ConfigEnums.LiveOpsEventType eventType)
		{
			throw null;
		}

		public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(ConfigEnums.LiveOpsEventType eventType)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetActiveBattlePassEvent()
		{
			throw null;
		}

		public bool IsAvailableEvent(string eventId)
		{
			throw null;
		}

		public bool IsEventActiveAndAvailable(string eventId)
		{
			throw null;
		}

		public LiveOpsStatus GetLiveOpsStatus(string id)
		{
			throw null;
		}

		public ConfigEnums.LiveOpsEventType GetLiveOpsEventType(string id)
		{
			throw null;
		}

		public bool IsGodsEvent(string id)
		{
			throw null;
		}

		public DateTime GetEventEndTime(IConfigLiveOpsEvent eventConfig)
		{
			throw null;
		}

		public DateTime GetEventEndTime(string eventId)
		{
			throw null;
		}

		public string GetLastTime(string id)
		{
			throw null;
		}

		public string GetListSpriteName(string id)
		{
			throw null;
		}

		public string GetPopupSpriteName(string id)
		{
			throw null;
		}

		public string GetLocalizationKey(string id)
		{
			throw null;
		}

		public void StartedPopUpShowed(string id)
		{
			throw null;
		}

		private UniTask AsyncStartedPopUpShowed(string id, CancellationToken token)
		{
			throw null;
		}

		public UniTask EndedPopUpClaimRewards(string id, CancellationToken token)
		{
			throw null;
		}

		public UniTask EndedPopUpEmptyRewards(string id, CancellationToken token)
		{
			throw null;
		}

		public string GetLiveOpsLabel1(string id)
		{
			throw null;
		}

		public string GetLiveOpsLabel2(string id)
		{
			throw null;
		}

		public string GetLiveOpsDescription(string id)
		{
			throw null;
		}

		public string GetLiveOpsAnnouncementTitle(string id)
		{
			throw null;
		}

		public int GetLeaderboardPosition(string id)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetAllRewards(string id)
		{
			throw null;
		}

		public void GoToEvent(string id)
		{
			throw null;
		}

		public void OpenLiveOpsShop(IConfigLiveOpsEvent eventConfig)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetShopEventConfig(IConfigLiveOpsEvent eventConfig)
		{
			throw null;
		}

		public IReadOnlyList<IConfigLiveOpsGroup> GetLiveOpsGroups()
		{
			throw null;
		}

		public string GetEventIconName()
		{
			throw null;
		}

		public bool IsEventGroupActiveAndUnlocked(string groupId)
		{
			throw null;
		}

		public bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup group)
		{
			throw null;
		}

		public bool IsRegularGroup(IConfigLiveOpsGroup group)
		{
			throw null;
		}

		public string GetLiveOpsPointsIcon(string id)
		{
			throw null;
		}

		public Color GetBackListImageColor(string id)
		{
			throw null;
		}

		public int GetEventAlertCount(string eventId)
		{
			throw null;
		}

		public int GetAlertCount()
		{
			throw null;
		}

		public int GetGroupAlertCount(string groupId)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, DataTypes.MissionType missionType)
		{
			throw null;
		}

		public string GetPostLeaderboardTime(string id)
		{
			throw null;
		}

		public string GetAnnouncementTime(string id)
		{
			throw null;
		}

		public LiveOpsLockStatus GetLiveOpsLockStatus(string id)
		{
			throw null;
		}

		public void DisableNewAlert(string eventId)
		{
			throw null;
		}

		public void DisableAnnouncedAlert(string eventId)
		{
			throw null;
		}

		public bool NeedSyncDataFrequently()
		{
			throw null;
		}

		public IConfigLiveOpsLeaderboard GetLeaderboardLoot(IReadOnlyList<IConfigLiveOpsLeaderboard> liveOpsLeaderboardsConfig, int position)
		{
			throw null;
		}

		public string GetActiveSummonLiveOps(string summonType, ConfigEnums.LiveOpsEventType type)
		{
			throw null;
		}

		public UniTask CheckToClaimSummonGuaranteedCard(CancellationToken token)
		{
			throw null;
		}

		public IDataModelItem GetReward(string eventId)
		{
			throw null;
		}

		public int GetPoints(string eventId)
		{
			throw null;
		}

		public long GetUpdateTime(string eventId)
		{
			throw null;
		}

		public (ConfigEnums.LiveOpsEventType, string) GetMainMenuSummonAlertStatus()
		{
			throw null;
		}

		public (ConfigEnums.LiveOpsEventType, string) GetAlertStatus(string summonType)
		{
			throw null;
		}

		public UniTask<bool> TryUpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> UpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token, bool wasEnded = false)
		{
			throw null;
		}

		public IReadOnlyList<ILiveOpsEntity> GetLeaderboardEntries(string liveOpsId)
		{
			throw null;
		}

		public ILiveOpsEntity GetSelfLeaderboardEntry(string id)
		{
			throw null;
		}

		public int GetLiveOpsLeaderboardGroup(string id)
		{
			throw null;
		}

		public void OpenStartedPopUp(string id, bool iiShowedCheaterDetected)
		{
			throw null;
		}

		public bool TryGetLiveOpsCurrency(string groupId, out ConfigEnums.ResourceType currency)
		{
			throw null;
		}

		private bool IsLockedByNewbieFeature(IConfigLiveOpsEvent checkConfig)
		{
			throw null;
		}

		public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEvents(Func<IConfigLiveOpsEvent, bool> condition)
		{
			throw null;
		}

		public IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, bool> condition)
		{
			throw null;
		}

		private IEnumerable<ILiveOpsEntity> SortEntries(IEnumerable<ILiveOpsEntity> entries)
		{
			throw null;
		}

		private DateTime GetShopRefreshTime(string eventId)
		{
			throw null;
		}

		private int GetShopAlert(IConfigLiveOpsEvent liveOpsConfig)
		{
			throw null;
		}

		private int GetFeaturedSummonAlert(IConfigLiveOpsEvent liveOpsConfig)
		{
			throw null;
		}

		private bool IsNeedAnnouncementLetter(string eventId)
		{
			throw null;
		}

		public FeatureLiveOps()
		{
			throw null;
		}

		private bool <GetEventIconName>b__75_0(IConfigLiveOpsGroup group)
		{
			throw null;
		}
	}
	public class Localization : ILocalization
	{
		[StructLayout((LayoutKind)3)]
		private struct <LocalizationLoad>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public Localization <>4__this;

			public string bundleName;

			public CancellationToken token;

			private AsyncOperationHandle<StringTable> <asyncOperationHandle>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private TableReference _localizationTable;

		private LocalizationSheet _builtInLocalizationSheet;

		private Action m_LocalizationChanged;

		private readonly Dictionary<string, Dictionary<string, ILocalizationLanguageData>> _dictionary;

		private readonly ILogger _logger;

		private StringTable _stringTable;

		public string Language
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public event Action LocalizationChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public Localization(TableReference localizationTable, LocalizationSheet builtInLocalizationSheet)
		{
			throw null;
		}

		private void OverrideSystemLanguage(string language, bool notify)
		{
			throw null;
		}

		private void AutoLanguage()
		{
			throw null;
		}

		public UniTask LocalizationLoad(string bundleName, CancellationToken token)
		{
			throw null;
		}

		public bool IsHaveLocalize(string keys)
		{
			throw null;
		}

		public string Localize(string localizationKey)
		{
			throw null;
		}

		public string Localize(string localizationKey, object[] args)
		{
			throw null;
		}

		private void OnDestroy()
		{
			throw null;
		}

		public void LocalizationRelease()
		{
			throw null;
		}

		public LocalizationValidationResult ValidateSimple(IEnumerable<string> keys)
		{
			throw null;
		}

		public void InitBuiltInLocalization()
		{
			throw null;
		}

		private void AddLocalizationSheet(ILocalizationSheet localizationSheet)
		{
			throw null;
		}
	}
	public class LocalizationBootstrap : MonoBehaviour
	{
		private TableReference _localizationTable;

		private LocalizationSheet _builtInLocalizationSheet;

		private ILocalization _localization;

		private void Awake()
		{
			throw null;
		}

		private ILocalization CreateLocalization()
		{
			throw null;
		}

		public ILocalization GetLocalization()
		{
			throw null;
		}

		public LocalizationBootstrap()
		{
			throw null;
		}
	}
	public sealed class FeatureLogin : FeatureBase, IFeatureLogin, IFeature
	{
		private sealed class <>c__DisplayClass45_0
		{
			public (IAuthProvider, NetworkContext) selected;

			public <>c__DisplayClass45_0()
			{
				throw null;
			}

			internal bool <Select>b__1(AuthProvider providerCheck)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass47_0
		{
			public ConfigEnums.LoginProviderType type;

			public <>c__DisplayClass47_0()
			{
				throw null;
			}

			internal bool <Link>b__0(AuthProvider providerCheck)
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass48_0
		{
			public ConfigEnums.LoginProviderType providerType;

			public <>c__DisplayClass48_0()
			{
				throw null;
			}

			internal bool <UnLink>b__0(AuthProvider providerCheck)
			{
				throw null;
			}

			internal bool <UnLink>b__1(NetworkPlayer.PlayerCredentials credentials)
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckPlayFab>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLogin <>4__this;

			public CancellationToken cancellationToken;

			private AuthProvider <providerMain>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<string>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckPlayFab>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public AuthProvider providerMain;

			public string authToken;

			public FeatureLogin <>4__this;

			public CancellationToken cancellationToken;

			public NetworkContext context;

			private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CreateEmptyPlayFabLink>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkContext nakamaContext;

			public CancellationToken cancellationToken;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CreateNewAccount>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLogin <>4__this;

			public CancellationToken cancellationToken;

			private NetworkContext <currentContext>5__2;

			private string <nakamaBackendLinkId>5__3;

			private string <nakamaBackendLinkToken>5__4;

			private NetworkRequestBase2<NetworkResultLogin> <playFabLoginResult>5__5;

			private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter <>u__1;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Link>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ConfigEnums.LoginProviderType type;

			public FeatureLogin <>4__this;

			public CancellationToken cancellationToken;

			private <>c__DisplayClass47_0 <>8__1;

			private AuthProvider <providerLink>5__2;

			private AuthProvider <providerMain>5__3;

			private NetworkContext <currentContext>5__4;

			private NetworkRequestBase2<NetworkResultLogin> <nakamaLoginResult>5__5;

			private UniTask.Awaiter <>u__1;

			private INetwork <>7__wrap5;

			private NetworkBackendApi <>7__wrap6;

			private ConfigEnums.LoginProviderType <>7__wrap7;

			private UniTask<string>.Awaiter <>u__2;

			private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter <>u__3;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Login>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkResultLogin> <>t__builder;

			public FeatureLogin <>4__this;

			public LoadBalancerSession loadBalancerSession;

			public CancellationToken cancellationToken;

			private AuthProvider <providerMain>5__2;

			private string <authToken>5__3;

			private UniTask.Awaiter <>u__1;

			private UniTask<string>.Awaiter <>u__2;

			private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoginNakama>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<NetworkRequestBase2<NetworkResultLogin>> <>t__builder;

			public FeatureLogin <>4__this;

			public CancellationToken token;

			private AuthProvider <providerMain>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<string>.Awaiter <>u__2;

			private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnLoading>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureLogin <>4__this;

			public CancellationToken cancellationToken;

			private AuthProvider <providerMain>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<string>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RelinkAuth>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ConfigEnums.LoginProviderType providerType;

			public string token;

			public NetworkContext contextFrom;

			public NetworkContext contextTo;

			public CancellationToken cancellationToken;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Select>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public (IAuthProvider, NetworkContext) selected;

			public FeatureLogin <>4__this;

			public CancellationToken cancellationToken;

			public ConfigEnums.LoginSourceType source;

			public (IAuthProvider, NetworkContext) rejected;

			private <>c__DisplayClass45_0 <>8__1;

			private AuthProvider <providerMain>5__2;

			private AuthProvider <providerSelected>5__3;

			private NetworkContext <selectedContext>5__4;

			private UniTask.Awaiter <>u__1;

			private NetworkContext <currentContext>5__5;

			private ConfigEnums.LoginProviderType <>7__wrap5;

			private UniTask<string>.Awaiter <>u__2;

			private NetworkRequestBase2<NetworkResultLogin> <nakamaLoginResult>5__7;

			private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter <>u__3;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__4;

			private string <linkToken>5__8;

			private INetwork <>7__wrap8;

			private NetworkBackendApi <>7__wrap9;

			private object <>7__wrap10;

			private int <>7__wrap11;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryLinkCurrentDeviceId>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IAuthProvider provider;

			public CancellationToken cancellationToken;

			public NetworkContext context;

			private string <deviceId>5__2;

			private string <authToken>5__3;

			private string <key>5__4;

			private int <valueCheck>5__5;

			private NetworkRequestBase2<NetworkResultEmpty> <request>5__6;

			private UniTask<string>.Awaiter <>u__1;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnLink>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ConfigEnums.LoginProviderType providerType;

			public FeatureLogin <>4__this;

			public CancellationToken cancellationToken;

			private <>c__DisplayClass48_0 <>8__1;

			private AuthProvider <providerUnLink>5__2;

			private UniTask.Awaiter <>u__1;

			private NetworkRequestBase2<NetworkResultLogin> <playFabCheck>5__3;

			private UniTask<NetworkRequestBase2<NetworkResultLogin>>.Awaiter <>u__2;

			private INetwork <>7__wrap3;

			private NetworkBackendApi <>7__wrap4;

			private ConfigEnums.LoginProviderType <>7__wrap5;

			private UniTask<string>.Awaiter <>u__3;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static ILogger _logger;

		private AccountLoginButtonWindow _accountLoginButton;

		private readonly List<AuthProvider> _providers;

		private Action<ConfigEnums.LoginSourceType, IAuthProvider> m_OnLogin;

		private Action<ConfigEnums.LoginSourceType, IAuthProvider> m_OnLogout;

		private Action<ConfigEnums.LoginSourceType, (IAuthProvider, NetworkContext), (IAuthProvider, NetworkContext)> m_OnConflict;

		private Action<ConfigEnums.LoginSourceType, IAuthProvider, ConfigEnums.LoginErrorType> m_OnError;

		private Action m_OnPreloaderShow;

		private Action m_OnPreloaderHide;

		public LoadBalancerSession LoadBalancerSession
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private static ConfigEnums.LoginProviderType SecondProvider
		{
			get
			{
				throw null;
			}
		}

		private static ConfigEnums.LoginProviderType CrossProvider
		{
			get
			{
				throw null;
			}
		}

		public NetworkResultLogin LoginResult
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public IAuthProvider LoginProvider
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public event Action<ConfigEnums.LoginSourceType, IAuthProvider> OnLogin
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<ConfigEnums.LoginSourceType, IAuthProvider> OnLogout
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<ConfigEnums.LoginSourceType, (IAuthProvider, NetworkContext), (IAuthProvider, NetworkContext)> OnConflict
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<ConfigEnums.LoginSourceType, IAuthProvider, ConfigEnums.LoginErrorType> OnError
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnPreloaderShow
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnPreloaderHide
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public FeatureLogin()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void InvokeOnLogin(IEventBase eventBase)
		{
			throw null;
		}

		public void InvokeOnLogout(ConfigEnums.LoginSourceType sourceType, IAuthProvider providerType)
		{
			throw null;
		}

		internal void InvokeOnConflict(ConfigEnums.LoginSourceType type, (IAuthProvider, NetworkContext) current, (IAuthProvider, NetworkContext) alternative)
		{
			throw null;
		}

		internal void InvokeOnError(ConfigEnums.LoginSourceType type, IAuthProvider provider, ConfigEnums.LoginErrorType errorType)
		{
			throw null;
		}

		public void InvokeOnPreloaderShow()
		{
			throw null;
		}

		internal void InvokeOnPreloaderHide()
		{
			throw null;
		}

		private void LoginSuccess(IAuthProvider provider, NetworkResultLogin resultLogin)
		{
			throw null;
		}

		public bool IsLinked(ConfigEnums.LoginProviderType providerType)
		{
			throw null;
		}

		public UniTask<string> GetDeviceId(CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask<NetworkRequestBase2<NetworkResultLogin>> LoginNakama(CancellationToken token)
		{
			throw null;
		}

		public UniTask<NetworkResultLogin> Login(LoadBalancerSession loadBalancerSession, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask CheckPlayFab(CancellationToken cancellationToken)
		{
			throw null;
		}

		private static UniTask RelinkAuth(ConfigEnums.LoginProviderType providerType, string token, NetworkContext contextFrom, NetworkContext contextTo, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask Select(ConfigEnums.LoginSourceType source, (IAuthProvider, NetworkContext) selected, (IAuthProvider, NetworkContext) rejected, CancellationToken cancellationToken)
		{
			throw null;
		}

		public void Cancel(ConfigEnums.LoginProviderType type)
		{
			throw null;
		}

		public UniTask Link(ConfigEnums.LoginProviderType type, ConfigEnums.LoginSourceType source, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask UnLink(ConfigEnums.LoginProviderType providerType, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask CreateNewAccount(CancellationToken cancellationToken)
		{
			throw null;
		}

		public void TryShowLoginButton()
		{
			throw null;
		}

		public void HideLoginButton()
		{
			throw null;
		}

		public UniTask OnLoading(CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask TryLinkCurrentDeviceId(IAuthProvider provider, NetworkContext context, CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask CheckPlayFab(NetworkContext context, AuthProvider providerMain, string authToken, CancellationToken cancellationToken)
		{
			throw null;
		}

		private static UniTask CreateEmptyPlayFabLink(NetworkContext nakamaContext, CancellationToken cancellationToken)
		{
			throw null;
		}

		private void Reconnect()
		{
			throw null;
		}

		private void DeleteSaveDataFolder()
		{
			throw null;
		}

		private void <TryShowLoginButton>g__LoginAction|50_0()
		{
			throw null;
		}
	}
	internal abstract class AuthProvider : IAuthProvider
	{
		public abstract ConfigEnums.LoginProviderType Type { get; }

		public bool IsMain
		{
			get
			{
				throw null;
			}
		}

		public string LastToken
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public virtual string Icon
		{
			get
			{
				throw null;
			}
		}

		public abstract bool IsInit { get; }

		public abstract bool IsAuth { get; }

		public NetworkError Error
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public virtual bool IsCanceled
		{
			get
			{
				throw null;
			}
		}

		public Dictionary<string, object> AnalyticsValue
		{
			get
			{
				throw null;
			}
		}

		public abstract UniTask<string> GetToken(CancellationToken cancellationToken);

		public abstract void Init(bool force);

		public abstract UniTask Auth(bool force, CancellationToken token);

		internal virtual void Logout()
		{
			throw null;
		}

		internal virtual void Cancel()
		{
			throw null;
		}

		internal void Accept()
		{
			throw null;
		}

		public bool HasLinked(NetworkPlayer accountInfo)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		protected AuthProvider()
		{
			throw null;
		}
	}
	internal sealed class AuthProviderAppleSignIn : AuthProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <Auth>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public AuthProviderAppleSignIn <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetToken>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public AuthProviderAppleSignIn <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Init>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public AuthProviderAppleSignIn <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private bool _isInit;

		private bool _isAuth;

		private string _token;

		public override ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
		}

		public override bool IsInit
		{
			get
			{
				throw null;
			}
		}

		public override bool IsAuth
		{
			get
			{
				throw null;
			}
		}

		public override void Init(bool force)
		{
			throw null;
		}

		internal override void Logout()
		{
			throw null;
		}

		public override UniTask Auth(bool force, CancellationToken cancellationToken)
		{
			throw null;
		}

		public override UniTask<string> GetToken(CancellationToken cancellationToken)
		{
			throw null;
		}

		public AuthProviderAppleSignIn()
		{
			throw null;
		}
	}
	internal sealed class AuthProviderCustom : AuthProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <GetToken>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public AuthProviderCustom <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override bool IsInit
		{
			get
			{
				throw null;
			}
		}

		public override bool IsAuth
		{
			get
			{
				throw null;
			}
		}

		public override string Icon
		{
			get
			{
				throw null;
			}
		}

		public override ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
		}

		public override void Init(bool force)
		{
			throw null;
		}

		public override UniTask Auth(bool force, CancellationToken token)
		{
			throw null;
		}

		internal override void Logout()
		{
			throw null;
		}

		internal override void Cancel()
		{
			throw null;
		}

		public override UniTask<string> GetToken(CancellationToken cancellationToken)
		{
			throw null;
		}

		public AuthProviderCustom()
		{
			throw null;
		}
	}
	internal class AuthProviderDeviceAndroid : AuthProvider, IDeviceIdAuthProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <GetToken>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public AuthProviderDeviceAndroid <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const string DEVICE_ID_KEY = "DEVICE_ID";

		public override bool IsInit
		{
			get
			{
				throw null;
			}
		}

		public override bool IsAuth
		{
			get
			{
				throw null;
			}
		}

		public string DeviceId
		{
			get
			{
				throw null;
			}
		}

		public override string Icon
		{
			get
			{
				throw null;
			}
		}

		public override ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
		}

		public override void Init(bool force)
		{
			throw null;
		}

		public override UniTask Auth(bool force, CancellationToken token)
		{
			throw null;
		}

		internal override void Logout()
		{
			throw null;
		}

		internal override void Cancel()
		{
			throw null;
		}

		public override UniTask<string> GetToken(CancellationToken cancellationToken)
		{
			throw null;
		}

		public AuthProviderDeviceAndroid()
		{
			throw null;
		}
	}
	internal sealed class AuthProviderDeviceIOS : AuthProvider, IDeviceIdAuthProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <GetToken>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public AuthProviderDeviceIOS <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override bool IsInit
		{
			get
			{
				throw null;
			}
		}

		public override bool IsAuth
		{
			get
			{
				throw null;
			}
		}

		public string DeviceId
		{
			get
			{
				throw null;
			}
		}

		public override string Icon
		{
			get
			{
				throw null;
			}
		}

		public override ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
		}

		public override void Init(bool force)
		{
			throw null;
		}

		public override UniTask Auth(bool force, CancellationToken token)
		{
			throw null;
		}

		public override UniTask<string> GetToken(CancellationToken cancellationToken)
		{
			throw null;
		}

		internal override void Logout()
		{
			throw null;
		}

		internal override void Cancel()
		{
			throw null;
		}

		public AuthProviderDeviceIOS()
		{
			throw null;
		}
	}
	internal sealed class AuthProviderFacebook : AuthProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <Auth>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public AuthProviderFacebook <>4__this;

			public bool force;

			private UniTask<(int, Facebook.Unity.ILoginResult, NetworkError)>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetToken>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public AuthProviderFacebook <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Init>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public AuthProviderFacebook <>4__this;

			public bool force;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private bool _isInit;

		private bool _isAuth;

		private string _token;

		public override bool IsInit
		{
			get
			{
				throw null;
			}
		}

		public override bool IsAuth
		{
			get
			{
				throw null;
			}
		}

		public override ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
		}

		public override UniTask<string> GetToken(CancellationToken cancellationToken)
		{
			throw null;
		}

		public override void Init(bool force)
		{
			throw null;
		}

		public override UniTask Auth(bool force, CancellationToken token)
		{
			throw null;
		}

		internal override void Logout()
		{
			throw null;
		}

		public AuthProviderFacebook()
		{
			throw null;
		}
	}
	internal sealed class AuthProviderGooglePlay : AuthProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <Auth>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public AuthProviderGooglePlay <>4__this;

			private UniTask<(int, GooglePlayGames.BasicApi.SignInStatus, NetworkError)>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetToken>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public CancellationToken cancellationToken;

			public AuthProviderGooglePlay <>4__this;

			private UniTask<(int, string, NetworkError)>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Init>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public AuthProviderGooglePlay <>4__this;

			public bool force;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private bool _isInit;

		private bool _isAuth;

		public override bool IsInit
		{
			get
			{
				throw null;
			}
		}

		public override bool IsAuth
		{
			get
			{
				throw null;
			}
		}

		public override ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
		}

		public override void Init(bool force)
		{
			throw null;
		}

		public override UniTask Auth(bool force, CancellationToken token)
		{
			throw null;
		}

		public override UniTask<string> GetToken(CancellationToken cancellationToken)
		{
			throw null;
		}

		internal override void Logout()
		{
			throw null;
		}

		public AuthProviderGooglePlay()
		{
			throw null;
		}
	}
	public interface IDeviceIdAuthProvider
	{
		string DeviceId { get; }
	}
	public class FeatureMail : FeatureBase, IFeatureMail, IFeature
	{
		private sealed class <>c__DisplayClass32_0
		{
			public HashSet<string> idsToDelete;

			public <>c__DisplayClass32_0()
			{
				throw null;
			}

			internal void <ReadNewMail>b__0(NetworkMail m)
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClaimRewards>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public IReadOnlyList<IDataModelLetter> letters;

			public CancellationToken token;

			public FeatureMail <>4__this;

			private ClaimRewardLettersRequest <request>5__2;

			private IReadOnlyList<IDataModelItem> <rewards>5__3;

			private UniTask<ClaimRewardLettersRequest>.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CleanupBackendMail>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public HashSet<string> ids;

			public CancellationToken token;

			private INetworkBackendMailApi <mailBackend>5__2;

			private int <limit>5__3;

			private int <n>5__4;

			private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CreateLetterWithGems>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public string letterId;

			public int gems;

			public int coins;

			public string dynamicId;

			public string source;

			public FeatureMail <>4__this;

			private UniTask<CreateDynamicLetterRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadBackendMail>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<List<NetworkMail>> <>t__builder;

			public CancellationToken token;

			private UniTask<NetworkRequestBase2<NetworkMailResponse>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadMailConfig>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureMail <>4__this;

			public CancellationToken token;

			public MailConfig mailConfig;

			public Version migrateVersion;

			private List<NetworkMail> <allBackendMail>5__2;

			private UniTask<List<NetworkMail>>.Awaiter <>u__1;

			private UniTask<LoadMailConfigRequest>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ReadNewMail>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureMail <>4__this;

			public CancellationToken token;

			private <>c__DisplayClass32_0 <>8__1;

			public MailConfig mailConfig;

			private List<NetworkMail> <allBackendMail>5__2;

			private UniTask<List<NetworkMail>>.Awaiter <>u__1;

			private UniTask<DataRequestArenaCheckMailDefense>.Awaiter <>u__2;

			private UniTask<bool>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const float CHECK_MAIL_DELAY = 60f;

		private DateTime _nextCheckMail;

		private IFeatureTimer _featureTimer;

		private IFeatureFragmentSummon _featureFragmentSummon;

		private IFeatureRewards _featureRewards;

		private IFeatureGuilds _featureGuilds;

		private IFeatureDecks _featureDecks;

		private IFeatureCardSkins _featureCardSkins;

		private DataFeatureMail _dataFeatureMail;

		private IBaseWindow _lastWindowBeforeLootOverflowToMail;

		private IDataEventLootOverflowToMail _eventLootOverflowToMail;

		private bool _isHoldEventLootOverflowToMail;

		private Action<IDataModelLetter> m_OnLetterChanged;

		private Action m_OnLettersChanged;

		public event Action<IDataModelLetter> OnLetterChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnLettersChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnLetterChanged(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeOnLettersChanged()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void OnLootOverflowToMail(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeLootOverflowToMail(IDataEventLootOverflowToMail eventLootOverflowToMail)
		{
			throw null;
		}

		private void OnLootOverflow(IEventBase eventBase)
		{
			throw null;
		}

		private UniTask<List<NetworkMail>> LoadBackendMail(CancellationToken token)
		{
			throw null;
		}

		private List<MailLetterConfig> ParseMailboxMails(List<NetworkMail> allMail, MailConfig mailConfig)
		{
			throw null;
		}

		public HashSet<string> BackendMailIdsOfDisabledMailTypes(MailConfig mailConfig, List<NetworkMail> allBackendMail)
		{
			throw null;
		}

		public IEnumerable<NetworkMail> SelectSystemMessages(IEnumerable<NetworkMail> mails)
		{
			throw null;
		}

		public HashSet<string> BackendMailIdsOfMailsDeletedFromMailbox(List<NetworkMail> allBackendMail)
		{
			throw null;
		}

		public UniTask CleanupBackendMail(HashSet<string> ids, CancellationToken token)
		{
			throw null;
		}

		public UniTask LoadMailConfig(MailConfig mailConfig, Version migrateVersion, CancellationToken token)
		{
			throw null;
		}

		public UniTask ReadNewMail(MailConfig mailConfig, CancellationToken token)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelLetter> GetLetters()
		{
			throw null;
		}

		public void ShowPriorityLetters()
		{
			throw null;
		}

		public bool IsLetterValid(IDataModelLetter dataLetter, DateTime? time = null)
		{
			throw null;
		}

		public string GetLetterTitle(IDataModelLetter dataLetter)
		{
			throw null;
		}

		public string GetLetterText(IDataModelLetter dataLetter)
		{
			throw null;
		}

		public string GetLetterButtonText(IDataModelLetter dataLetter)
		{
			throw null;
		}

		public void Read(IDataModelLetter dataLetter)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<IDataModelItem>> ClaimRewards(IReadOnlyList<IDataModelLetter> letters, CancellationToken token)
		{
			throw null;
		}

		public void DeleteAllRead()
		{
			throw null;
		}

		public bool SetHoldEventLootOverflowToMail(bool isHold)
		{
			throw null;
		}

		public bool IsWaitReactLootOverflowToMail()
		{
			throw null;
		}

		public int GetAlertCount()
		{
			throw null;
		}

		public void RemoveNewBadgeLetters()
		{
			throw null;
		}

		public UniTask<bool> CreateLetterWithGems(int gems, int coins, string letterId, string dynamicId, string source)
		{
			throw null;
		}

		public bool IsLetterLootValid(IReadOnlyList<IDataModelItem> letterLoot)
		{
			throw null;
		}

		public FeatureMail()
		{
			throw null;
		}
	}
	public class FeatureMarket : FeatureBase, IFeatureMarket, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <PurchaseReward>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public Action onComplete;

			public int id;

			private UniTask<PurchaseMarketItemRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<int> m_OnSlotPurchase;

		private Action m_OnLootRefresh;

		public int GetRefreshPrice
		{
			get
			{
				throw null;
			}
		}

		public TimeSpan GetRefreshTime
		{
			get
			{
				throw null;
			}
		}

		public bool IsCanBuyRefresh
		{
			get
			{
				throw null;
			}
		}

		public int SlotsCount
		{
			get
			{
				throw null;
			}
		}

		public event Action<int> OnSlotPurchase
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnLootRefresh
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void OnSlotPurchased(IEventBase eventBase)
		{
			throw null;
		}

		private void OnLootRefreshed()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void OnOpen()
		{
			throw null;
		}

		public void RefreshLoot(Action onComplete = null)
		{
			throw null;
		}

		public void PurchaseSlot(Action onComplete = null)
		{
			throw null;
		}

		public UniTask PurchaseReward(int id, Action onComplete = null)
		{
			throw null;
		}

		public IConfigMarketSlot GetUnlockSlotPrice()
		{
			throw null;
		}

		public bool IsLock(int id)
		{
			throw null;
		}

		public bool IsPurchased(int id)
		{
			throw null;
		}

		public bool IsCanUnlock(int id)
		{
			throw null;
		}

		public IDataModelItem GetSlotItem(int id)
		{
			throw null;
		}

		public int GetPriceItem(int id)
		{
			throw null;
		}

		public bool IsCanBuyItem(int id)
		{
			throw null;
		}

		public bool IsCanBuySlot(int id)
		{
			throw null;
		}

		public bool IsHaseResourceToBuy(int id)
		{
			throw null;
		}

		public int GetFirstLockSlotId()
		{
			throw null;
		}

		public FeatureMarket()
		{
			throw null;
		}
	}
	public class BattlePuzzlesFakeMission : IDataModelMission
	{
		private IReadOnlyList<IDataModelItem> _reward;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public int Tier
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.MissionType Type
		{
			get
			{
				throw null;
			}
		}

		public MissionTrigger Trigger
		{
			get
			{
				throw null;
			}
		}

		public IConfigMission Config
		{
			get
			{
				throw null;
			}
		}

		public bool IsAvailable
		{
			get
			{
				throw null;
			}
		}

		public bool IsCollected
		{
			get
			{
				throw null;
			}
		}

		public bool IsComplete
		{
			get
			{
				throw null;
			}
		}

		public bool IsLocked
		{
			get
			{
				throw null;
			}
		}

		public int ValueCurrent
		{
			get
			{
				throw null;
			}
		}

		public int TargetValue
		{
			get
			{
				throw null;
			}
		}

		public IDataModelMission PrevMission
		{
			get
			{
				throw null;
			}
		}

		public void CheckIsAvailable(IDataRootModelMissions missions)
		{
			throw null;
		}

		IReadOnlyList<IDataModelItem> IDataModelMission.GetReward(IGameRandom random)
		{
			throw null;
		}

		public void ClearRewardCache()
		{
			throw null;
		}

		public BattlePuzzlesFakeMission(bool isComplete, int valueCurrent, int targetValue, IReadOnlyList<IDataModelItem> reward)
		{
			throw null;
		}
	}
	public class FeatureMiniGames : FeatureBase, IFeatureMiniGames, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <CompleteMiniGame>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IMinigameLogs logs;

			public FeatureMiniGames <>4__this;

			public IReadOnlyList<IDataModelItem> loot;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <DefeatMiniGame>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public IMinigameLogs logs;

			public IConfigMiniGame gameConfig;

			public CancellationToken token;

			public FeatureMiniGames <>4__this;

			private WindowDataDefeatMiniGame <windowData>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<bool> m_OnComplete;

		private IFeatureCampaign _featureCampaign;

		public MiniGameMode Mode
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsLoadingGame
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelMission> BattlePuzzlesMissions
		{
			get
			{
				throw null;
			}
		}

		public int AvailableBattlePuzzles
		{
			get
			{
				throw null;
			}
		}

		public IConfigBattlePuzzle NextBattlePuzzles
		{
			get
			{
				throw null;
			}
		}

		public bool IsTutorialFingerBattlePuzzle
		{
			get
			{
				throw null;
			}
		}

		public bool IsBattlePuzzlesActive
		{
			get
			{
				throw null;
			}
		}

		public event Action<bool> OnComplete
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetReward(IConfigMiniGame configMiniGame)
		{
			throw null;
		}

		public void PlayMiniGame(MiniGameMode mode, bool isLoading, bool isTutorial)
		{
			throw null;
		}

		public UniTask CompleteMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token)
		{
			throw null;
		}

		public UniTask CompleteMiniGame(IReadOnlyList<IDataModelItem> loot, IMinigameLogs logs, CancellationToken token)
		{
			throw null;
		}

		public UniTask<bool> DefeatMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token)
		{
			throw null;
		}

		public void LeaveMiniGame()
		{
			throw null;
		}

		public FeatureMiniGames()
		{
			throw null;
		}
	}
	public class FeatureMissions : FeatureBase, IFeatureMissions, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <CheatCompleteMission>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string missionId;

			public CancellationToken token;

			private UniTask<MissionCheatCompleteRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private sealed class <GetMissionsById>d__26 : IEnumerable<IDataModelMission>, IEnumerable, IEnumerator<IDataModelMission>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IDataModelMission <>2__current;

			private int <>l__initialThreadId;

			private IEnumerable<string> missionsId;

			public IEnumerable<string> <>3__missionsId;

			public FeatureMissions <>4__this;

			private IEnumerator<string> <>7__wrap1;

			IDataModelMission IEnumerator<IDataModelMission>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetMissionsById>d__26(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IDataModelMission> IEnumerable<IDataModelMission>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <MissionsClaim>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public IReadOnlyCollection<IDataModelMission> missions;

			public FeatureMissions <>4__this;

			public CancellationToken token;

			public int coinsFactor;

			public bool isRewardFromAd;

			private int <lootRandomSeed>5__2;

			private MissionClaimRequest <request>5__3;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask<MissionClaimRequest>.Awaiter <>u__2;

			private UniTask.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureGuilds _featureGuilds;

		private IFeaturePlayer _featurePlayer;

		private DataFeatureMissions _dataFeatureMissions;

		private Action m_OnMissionsChanged;

		private Action<IConfigMission> m_OnMissionCompleted;

		public IEnumerable<IDataModelMission> NotClaimedMissions
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<IDataModelMission> NotCompleteMissions
		{
			get
			{
				throw null;
			}
		}

		public event Action OnMissionsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<IConfigMission> OnMissionCompleted
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public void MissionCompleted(IEventBase eventBase)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<IDataModelItem>> MissionClaim(DataTypes.MissionType group, string missionId, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<IDataModelItem>> MissionsClaim(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1)
		{
			throw null;
		}

		public UniTask CheatCompleteMission(DataTypes.MissionType group, string missionId, CancellationToken token)
		{
			throw null;
		}

		public IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, bool> predicate)
		{
			throw null;
		}

		public IDataModelMission GetMission(Func<IDataModelMission, bool> predicate)
		{
			throw null;
		}

		public bool IsMissionLock(DataTypes.MissionType type)
		{
			throw null;
		}

		public void MissionRefresh()
		{
			throw null;
		}

		private void InvokeOnMissionsChanged()
		{
			throw null;
		}

		public int GetUnclaimedMissionsCount(DataTypes.MissionType missionType)
		{
			throw null;
		}

		public bool HasUnclaimedMissions(DataTypes.MissionType missionType)
		{
			throw null;
		}

		private IEnumerable<IDataModelMission> GetMissionsById(IEnumerable<string> missionsId)
		{
			throw null;
		}

		public FeatureMissions()
		{
			throw null;
		}
	}
	public class FeatureMoneyBox : FeatureBase, IFeatureMoneyBox, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <ShowIncrementMoneyBoxPopUp>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public bool isIncrease;

			public FeatureMoneyBox <>4__this;

			public IWidget widget;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IFeatureOffers _featureOffers;

		private int _increment;

		public int Amount
		{
			get
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public bool IsActive()
		{
			throw null;
		}

		public MoneyBoxProgressData GetProgressData()
		{
			throw null;
		}

		public UniTask ShowIncrementMoneyBoxPopUp(bool isIncrease, IWidget widget)
		{
			throw null;
		}

		public void ShowMoneyBoxOffer()
		{
			throw null;
		}

		public IEventTime GetEventTimer()
		{
			throw null;
		}

		private MoneyBoxProgressData GetProgressData(IOfferConfig offerConfig)
		{
			throw null;
		}

		private (IOfferConfig, IDataOfferActive) GetMoneyBoxOfferData()
		{
			throw null;
		}

		private void OnMoneyBoxChanged(IEventBase e)
		{
			throw null;
		}

		public FeatureMoneyBox()
		{
			throw null;
		}
	}
	public class FeatureCustomOfferBehaviour : FeatureBase
	{
		private IFeatureOffers _featureOffers;

		private IFeatureSubscribe _featureSubscribe;

		public override void OnInitialized()
		{
			throw null;
		}

		public void ShowOfferPopUp(IDataOfferActive offer, ConfigEnums.WindowOpenWhen condition)
		{
			throw null;
		}

		public bool IsActiveOffer(IDataOfferActive offer)
		{
			throw null;
		}

		public FeatureCustomOfferBehaviour()
		{
			throw null;
		}
	}
	public class FeatureOffers : FeatureBase, IFeatureOffers, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <BuyOffer>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDataOfferActive offer;

			private UniTask<OfferPurchaseRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RemoveFlashOffer>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IDataOfferActive offer;

			private UniTask<RemoveOfferRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IDataOfferActive _temp;

		private UniTask _showOffers;

		private bool _isShowOffersAtLogin;

		private IFeatureUnlock _featureUnlock;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureSeason _featureSeason;

		private IFeatureGuilds _featureGuilds;

		private IFeaturePlayer _featurePlayer;

		private IFeatureMissions _featureMissions;

		private IXPBoostFeature _xpBoostFeature;

		private FeatureCustomOfferBehaviour _featureCustomOfferBehaviour;

		private DataFeatureOffers _dataFeatureOffers;

		private DataFeatureRank _dataFeatureRank;

		private Action m_OnOffersChanged;

		private Action<string, IReadOnlyList<IDataModelItem>> m_OnBuyOffer;

		public IReadOnlyList<IDataOfferActive> AllOffers
		{
			get
			{
				throw null;
			}
		}

		public event Action OnOffersChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<string, IReadOnlyList<IDataModelItem>> OnBuyOffer
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnOffersChanged()
		{
			throw null;
		}

		private void InvokeOnBuyOffer(IEventBase eventBase)
		{
			throw null;
		}

		private void InvokeOnDayCircleChanged()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public UniTask ShowOffers(bool isLogin, DataTypes.OfferDisplayArea displayArea)
		{
			throw null;
		}

		public void ShowOfferPopUp(IDataOfferActive progress, DataTypes.SourceType source, bool isAutoOpen, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.OnClosePrevious)
		{
			throw null;
		}

		public void DisableAlert(string id, Action onComplete = null)
		{
			throw null;
		}

		public bool IsActiveOffer(IOfferConfig config, IDataOfferActive active)
		{
			throw null;
		}

		public bool CheckBuyOffer(IDataOfferActive offer)
		{
			throw null;
		}

		public UniTask BuyOffer(IDataOfferActive offer)
		{
			throw null;
		}

		public UniTask RemoveFlashOffer(IDataOfferActive offer)
		{
			throw null;
		}

		public IReadOnlyList<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false)
		{
			throw null;
		}

		public IReadOnlyList<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false)
		{
			throw null;
		}

		public IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig)
		{
			throw null;
		}

		public IOfferConfig GetHeadGroupOfferConfig(IOfferConfig offerConfig)
		{
			throw null;
		}

		public IReadOnlyList<IDataOfferActive> GetActiveOffers()
		{
			throw null;
		}

		public IEnumerable<IDataOfferActive> GetActiveCardSkinOffers()
		{
			throw null;
		}

		public bool IsActiveSkinOffer(IConfigCardSkin configCardSkin)
		{
			throw null;
		}

		public IReadOnlyList<IDataOfferActive> GetActiveAlertsNoPopUpOffers()
		{
			throw null;
		}

		public IDataOfferActive GetActiveGrowthFundOffer(DataTypes.OfferDisplayArea displayArea)
		{
			throw null;
		}

		public IReadOnlyList<IDataOfferActive> GetShopOffers()
		{
			throw null;
		}

		public IReadOnlyList<IDataOfferActive> GetMainMenuIconOffers()
		{
			throw null;
		}

		public IReadOnlyList<IDataOfferActive> GetGuildLobbyIconOffers()
		{
			throw null;
		}

		public IEnumerable<IDataSegment> GetPlayerSegments(Func<IDataSegment, bool> predicate)
		{
			throw null;
		}

		private bool GetCalendarClaimAlert(IDataOfferActive offer)
		{
			throw null;
		}

		public int GetCalendarClaimAlerts()
		{
			throw null;
		}

		public IReadOnlyList<IDataOfferActive> GetActiveAlertsProgressNoPopUpOffers()
		{
			throw null;
		}

		public bool IsAlertEnable(IDataOfferActive offer)
		{
			throw null;
		}

		public DateTime GetLoginCalendarRewardNextTime()
		{
			throw null;
		}

		public TimeSpan GetLoginCalendarRewardNextLeftTime()
		{
			throw null;
		}

		public IDataOfferActive GetLoginCalendarOfferAvailable(IDataOfferActive offer)
		{
			throw null;
		}

		public void SetEquipmentsAsMultiSelectAttributes(IReadOnlyList<IDataModelItem> items)
		{
			throw null;
		}

		public void SetEquipmentsAsRandomSecondaryAttributes(IReadOnlyList<IDataModelItem> items)
		{
			throw null;
		}

		private void OnShowOfferRequest(bool isLogin, DataTypes.OfferDisplayArea displayArea, ShowOffersResult result)
		{
			throw null;
		}

		private void ShowTowerPopUps(bool isLogin)
		{
			throw null;
		}

		private void ShowGuildPopUps()
		{
			throw null;
		}

		private void ShowLiveOpsStartPopUps(ShowOffersResult result)
		{
			throw null;
		}

		private void ShowSeasonNewWeekPopUps(ShowOffersResult result)
		{
			throw null;
		}

		private static void ShowLiveOpsEndPopUps(ShowOffersResult result)
		{
			throw null;
		}

		private void ShowOffer(IReadOnlyList<(IDataOfferActive, bool)> showQueue, bool isLogin, List<DataTypes.CurrencyType> types)
		{
			throw null;
		}

		private void TryShowTower()
		{
			throw null;
		}

		private void DayCircleChanged()
		{
			throw null;
		}

		private void ShowUnlockFeature(ConfigEnums.LockFeature feature)
		{
			throw null;
		}

		private void ShowOfferPopUpInternal(IDataOfferActive progress, DataTypes.SourceType source, bool isAutoOpen, ConfigEnums.WindowOpenWhen condition)
		{
			throw null;
		}

		public FeatureOffers()
		{
			throw null;
		}

		private bool <GetPlayerSegments>b__45_0(IDataSegment segment)
		{
			throw null;
		}
	}
	public static class OffersCustomBehaviour
	{
		public const string SUBSCRIPTION_PROMO = "subscription_custom_offer_behaviour";
	}
	public class FeaturePackage : FeatureBase, IFeaturePackage, IFeature
	{
		public bool HasPackageIcon(string packageID)
		{
			throw null;
		}

		public string GetPackageIconName(string packageID, bool packInfo = false)
		{
			throw null;
		}

		public string GetPackageAdditionalIconName(string packageID)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetLootPackage(string packageID)
		{
			throw null;
		}

		public string GetName(string id)
		{
			throw null;
		}

		public string GetSubtitle(string id)
		{
			throw null;
		}

		public string GetDescription(string id)
		{
			throw null;
		}

		public Color GetBackColor(string id)
		{
			throw null;
		}

		public FeaturePackage()
		{
			throw null;
		}
	}
	public class FeatureGemMine : FeatureBase, IFeatureGemMine, IFeature
	{
		private Action m_OnUpgraded;

		private IFeatureTimer _featureTimer;

		public event Action OnUpgraded
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnUpgraded()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public int GetLevel()
		{
			throw null;
		}

		public int GetMaxLevel()
		{
			throw null;
		}

		public TimeSpan GetRegenTime()
		{
			throw null;
		}

		public TimeSpan GetRegenTimeAfterUpgrade()
		{
			throw null;
		}

		public TimeSpan GetLeftTimeForGem()
		{
			throw null;
		}

		public int GetGemMineCount()
		{
			throw null;
		}

		public int GetCapacity()
		{
			throw null;
		}

		public int GetCapacityAfterUpgrade()
		{
			throw null;
		}

		public bool CheckUpgrade()
		{
			throw null;
		}

		public int GetUpgradePrice()
		{
			throw null;
		}

		public void Upgrade()
		{
			throw null;
		}

		public void Collect()
		{
			throw null;
		}

		public FeatureGemMine()
		{
			throw null;
		}
	}
	public class FeatureSparringPit : FeatureBase, IFeatureSparringPit, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <LevelUpCardInSlot>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureSparringPit <>4__this;

			public int slotIndex;

			public IDeckCard card;

			private UniTask<LevelUpCardInSparringPitRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpgradeSlot>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public int slotIndex;

			public FeatureSparringPit <>4__this;

			private UniTask<UpgradeSlotSparringPitRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnUpgraded;

		private Action m_OnCardsChanged;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureTimer _featureTimer;

		private DataFeatureSparringPit _dataFeatureSparringPit;

		public event Action OnUpgraded
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action OnCardsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnCardsChanged()
		{
			throw null;
		}

		private void InvokeOneUpgraded()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public int GetSlotCount()
		{
			throw null;
		}

		public bool IsSlotUpgradeLocked(int slotIndex)
		{
			throw null;
		}

		public IDeckCard GetSlotCard(int slotIndex)
		{
			throw null;
		}

		private int GetSlotExp(int slotIndex, IDeckCard card)
		{
			throw null;
		}

		public float GetCardProgress(IDeckCard card)
		{
			throw null;
		}

		public float GetSlotProgress(int slotIndex, IDeckCard card, out bool isLevelUpState)
		{
			throw null;
		}

		public IDataModelSparringPitSlot GetSlot(int slotIndex)
		{
			throw null;
		}

		public TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card)
		{
			throw null;
		}

		public bool CheckSlotUpgrade(int slotIndex)
		{
			throw null;
		}

		public int GetSlotUpgradePrice(int slotIndex)
		{
			throw null;
		}

		public int GetSlotMaxLevel()
		{
			throw null;
		}

		public int GetSlotSpeed(int slotIndex, IDeckCard card)
		{
			throw null;
		}

		public int GetSlotSpeedAfterUpgrade(int slotIndex, IDeckCard card)
		{
			throw null;
		}

		public UniTask UpgradeSlot(int slotIndex)
		{
			throw null;
		}

		public UniTask LevelUpCardInSlot(int slotIndex, IDeckCard card)
		{
			throw null;
		}

		public void EquipUnEquipCardInSlot(int slotIndex, IDeckCard card, Action callBack)
		{
			throw null;
		}

		public bool IsEquipCardAnySlot(IDeckCard card)
		{
			throw null;
		}

		public int GetAlertCount()
		{
			throw null;
		}

		public void SendStartAnalytics()
		{
			throw null;
		}

		public FeatureSparringPit()
		{
			throw null;
		}
	}
	public class FeatureSeason : FeatureBase, IFeatureSeason, IFeature
	{
		private Action m_OnTimerUpdated;

		private IUI _ui;

		private IConfig _config;

		private IAssets _assets;

		private ILocalization _localization;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureTrophyRoad _featureTrophyRoad;

		private IFeatureTimer _featureTimer;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureSummon _featureSummon;

		private SeasonPlayerDataModel _playerDataModel;

		private ISeasonConfigProvider _configProvider;

		private bool _isInitialized;

		private DataFeatureSeason _dataFeatureSeason;

		private Dictionary<string, int> _shownNewWeekPopUps
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public event Action OnTimerUpdated
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public void OpenSeasonTrophyRoadWindow(string seasonId)
		{
			throw null;
		}

		public bool OpenSeasonTrophyRoadInfo(string seasonId, string trophyRoadId)
		{
			throw null;
		}

		public void OpenSeasonBattlePassWindow(string seasonId)
		{
			throw null;
		}

		public void OpenSeasonSummonWindow(string seasonId)
		{
			throw null;
		}

		public void OpenSeasonEventHubWindow(string seasonId)
		{
			throw null;
		}

		public void OpenSeasonPromoWindow(string seasonId)
		{
			throw null;
		}

		public void OpenSeasonPromoWindow(string seasonId, int order, ConfigEnums.WindowOpenWhen condition)
		{
			throw null;
		}

		public string GetTimerText(string seasonId)
		{
			throw null;
		}

		public IConfigSeason GetSeasonConfig(string seasonId)
		{
			throw null;
		}

		public void OpenCardInfo(IConfigCard cardConfig)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek)
		{
			throw null;
		}

		public bool IsSeasonActiveAndUnlocked(string eventId)
		{
			throw null;
		}

		public void OpenSeasonNewWeekPopUp(string seasonId)
		{
			throw null;
		}

		private SeasonNewWeekWindowData GetSeasonNewWeekPopUpData(string seasonId)
		{
			throw null;
		}

		private bool IsNewWeekPopUpAvailable(string seasonId)
		{
			throw null;
		}

		public int? GetCurrentWeek(string seasonId)
		{
			throw null;
		}

		private void UpdateTimer()
		{
			throw null;
		}

		private IConfigLiveOpsEvent GetActiveSeasonEventConfig(string seasonId, ConfigEnums.LiveOpsEventType eventType)
		{
			throw null;
		}

		private SeasonWindowData GetSeasonWindowData(string seasonId)
		{
			throw null;
		}

		private Dictionary<string, int> GetNewWeekPopUpSavedData()
		{
			throw null;
		}

		private void SaveNewWeekPopUpSavedData()
		{
			throw null;
		}

		public FeatureSeason()
		{
			throw null;
		}

		private bool <GetActiveSeasonEventConfig>b__39_0(IConfigLiveOpsEvent config)
		{
			throw null;
		}
	}
	public class LocalSeasonConfigProvider : ISeasonConfigProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <GetSeasonConfigAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IConfigSeason> <>t__builder;

			private AsyncOperationHandle<IConfigSeason> <op>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string LocalSeasonTextConfig = "LocalSeasonTextConfig";

		private readonly IConfig _config;

		private readonly IFeatureLiveOps _featureLiveOps;

		private readonly DataFeatureSeason _dataFeatureSeason;

		private readonly Dictionary<string, List<IConfigLiveOpsEvent>> _seasonIdToSeasonEvents;

		public LocalSeasonConfigProvider(IConfig config, DataFeatureSeason dataFeatureSeason)
		{
			throw null;
		}

		public List<IConfigLiveOpsEvent> GetSeasonConfigs()
		{
			throw null;
		}

		public UniTask<IConfigSeason> GetSeasonConfigAsync(string seasonId)
		{
			throw null;
		}

		public IReadOnlyList<IConfigLiveOpsEvent> GetSeasonEventsConfigsByType(string seasonId, ConfigEnums.LiveOpsEventType eventType)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetSeasonConfig(string seasonId)
		{
			throw null;
		}

		private void InitIdToSeasonEventsDictionary()
		{
			throw null;
		}

		public IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek)
		{
			throw null;
		}

		private IReadOnlyList<IConfigCard> GetCards(string[] cardIds, int currentWeek, ISeasonCardSchedule schedule)
		{
			throw null;
		}
	}
	public class SeasonPlayerDataModel : ISeasonPlayerDataModel
	{
		private readonly IData _data;

		private readonly ISeasonConfigProvider _configProvider;

		public SeasonPlayerDataModel(IData data, ISeasonConfigProvider configProvider)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelLiveOps> GetActiveSeasonEvents()
		{
			throw null;
		}

		public Dictionary<string, int> GetNewWeekPopUpSavedData()
		{
			throw null;
		}

		public void SaveNewWeekPopUpSavedData(Dictionary<string, int> shownNewWeekPopUps)
		{
			throw null;
		}
	}
	public class SentryOptionConfiguration : SentryOptionsConfiguration
	{
		public override void Configure(SentryUnityOptions options)
		{
			throw null;
		}

		public SentryOptionConfiguration()
		{
			throw null;
		}
	}
	public class FeatureSettings : FeatureBase, IFeatureSettings, IFeature
	{
		private Action m_OnFastSacrificeSettingsChanged;

		private int _battleSpeed;

		private int _autoBattleSpeed;

		public int BattleSpeed
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int AutoBattleSpeed
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsBattleAutoplayEnable
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCard3Stars
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCardWithEquipments
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowPossibleUseCardInFuse
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCardWithFoil
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsUsingFastSacrificeRareCards
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsUsingFastSacrificeEpicCards
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsPriorityFastSacrificeBrews
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCardTrait
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool DontShowSacrificeCardSkins
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int EquipmentUpgradeOption
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public event Action OnFastSacrificeSettingsChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public FeatureSettings()
		{
			throw null;
		}

		private void <set_IsUsingFastSacrificeRareCards>b__29_0(DataRequestSetIsUsingFastSacrificeRareCards _)
		{
			throw null;
		}

		private void <set_IsUsingFastSacrificeEpicCards>b__32_0(DataRequestSetIsUsingFastSacrificeEpicCards _)
		{
			throw null;
		}

		private void <set_IsPriorityFastSacrificeBrews>b__35_0(DataRequestSetIsPriorityFastSacrificeBrews _)
		{
			throw null;
		}
	}
	public class FeatureShopPacks : FeatureBase, IFeatureShopPacks, IFeature
	{
		private sealed class <MultiplyLoot>d__52 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IDataModelItem <>2__current;

			private int <>l__initialThreadId;

			private IReadOnlyList<IDataModelItem> loot;

			public IReadOnlyList<IDataModelItem> <>3__loot;

			private int factor;

			public int <>3__factor;

			private IEnumerator<IDataModelItem> <>7__wrap1;

			private IDataModelItem <dataModelItem>5__3;

			private DataModelItem <duplicate>5__4;

			private int <i>5__5;

			IDataModelItem IEnumerator<IDataModelItem>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <MultiplyLoot>d__52(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IDataModelItem> IEnumerable<IDataModelItem>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnPurchaseButtonClick>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public Action onComplete;

			public FeatureShopPacks <>4__this;

			public string id;

			public bool isAdReward;

			public CancellationToken token;

			private PurchaseShopRewardRequest <request>5__2;

			private UniTask<PurchaseShopRewardRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnPurchaseButtonClick>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> <>t__builder;

			public FeatureShopPacks <>4__this;

			public string id;

			public int amount;

			public CancellationToken token;

			private PurchaseShopRewardRequest <request>5__2;

			private UniTask<PurchaseShopRewardRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnPurchaseButtonClick>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public Action onComplete;

			public FeatureShopPacks <>4__this;

			public string id;

			public CancellationToken token;

			private UniTask<PurchaseShopRewardRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <PurchaseIapPack>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureShopPacks <>4__this;

			public string packId;

			public CancellationToken token;

			private UniTask<PurchaseResult>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<string> m_OnPackPurchase;

		private Action<ConfigEnums.ShopTabs> m_OnTabChanged;

		private IFeaturePackage _featurePackage;

		private IFeatureIAP _featureIAP;

		private DataFeatureResources _dataFeatureResources;

		public event Action<string> OnPackPurchase
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<ConfigEnums.ShopTabs> OnTabChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void InvokeOnPackPurchase(IEventBase eventBase)
		{
			throw null;
		}

		public Dictionary<ConfigEnums.ShopTabs, Dictionary<string, List<IConfigShopPack>>> GetPacksInfoTabs(string shopId = null)
		{
			throw null;
		}

		public void TabChanged(string shopId, ConfigEnums.ShopTabs tabs)
		{
			throw null;
		}

		public bool IsConfirmPurchaseWindow(string packId)
		{
			throw null;
		}

		public UniTask<bool> PurchaseIapPack(string packId, CancellationToken token)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<IDataModelItem>> OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, bool isAdReward = false)
		{
			throw null;
		}

		public UniTask<IReadOnlyList<IDataModelItem>> OnPurchaseButtonClick(string id, int amount, CancellationToken token)
		{
			throw null;
		}

		public UniTask OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, string source)
		{
			throw null;
		}

		public bool IsContainsCardSkinItem(string shopId, IConfigCardSkin cardSkin)
		{
			throw null;
		}

		public bool IsCanShow(string id)
		{
			throw null;
		}

		public bool IsLocked(string id)
		{
			throw null;
		}

		public bool IsStock(string id)
		{
			throw null;
		}

		public bool IsFull(string id)
		{
			throw null;
		}

		public int GetDiscount(string id)
		{
			throw null;
		}

		public bool IsHasResourceToBuy(string id, int amount = 1)
		{
			throw null;
		}

		public bool HasTagImage(string id)
		{
			throw null;
		}

		public bool HasIcon(string id)
		{
			throw null;
		}

		public string GetTagImageName(string id)
		{
			throw null;
		}

		public bool HasPackageIcon(string id)
		{
			throw null;
		}

		public string GetPacksImageName(string id, bool packInfo = false)
		{
			throw null;
		}

		public string GetPacksDescription(string id)
		{
			throw null;
		}

		public string GetLocalizedNameCategory(string category)
		{
			throw null;
		}

		public Color GetBackColor(string id)
		{
			throw null;
		}

		public string GetLocalizeLabel(string id)
		{
			throw null;
		}

		public string GetLocalizeSubtitle(string id)
		{
			throw null;
		}

		public string GetPrice(string id, int count = 1)
		{
			throw null;
		}

		public int GetResourcePrice(string id)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetLoot(string id, int amount = 1)
		{
			throw null;
		}

		public IGameItemGroup GetGameItemGroup(string id)
		{
			throw null;
		}

		public TimeSpan GetCooldownTimer(string id)
		{
			throw null;
		}

		public bool IsShowLootText(string id)
		{
			throw null;
		}

		public string GetLootText(string id)
		{
			throw null;
		}

		public bool IsNeedShowRefreshText(string id)
		{
			throw null;
		}

		public string GetRefreshText(string id, IDataModelShopPack modelShopPack)
		{
			throw null;
		}

		public int GetAllCountAlerts()
		{
			throw null;
		}

		public int GetCountAlerts(ConfigEnums.ShopTabs tab)
		{
			throw null;
		}

		public bool IsHasFreeTab(ConfigEnums.ShopTabs tab)
		{
			throw null;
		}

		public bool IsHaseFree(string id)
		{
			throw null;
		}

		public ShopPackState GetState(string packId)
		{
			throw null;
		}

		private IReadOnlyList<IDataModelItem> GetLoot(IConfigShopPack packageConfig)
		{
			throw null;
		}

		private IReadOnlyList<IDataModelItem> SubscriptionBoostLoot(IReadOnlyList<IDataModelItem> loot)
		{
			throw null;
		}

		private IEnumerable<IDataModelItem> MultiplyLoot(IReadOnlyList<IDataModelItem> loot, int factor)
		{
			throw null;
		}

		public FeatureShopPacks()
		{
			throw null;
		}
	}
	public class FeatureSubscribe : FeatureBase, IFeatureSubscribe, IFeature
	{
		private sealed class <GetActiveSubscriptions>d__31 : IEnumerable<IConfigSubscription>, IEnumerable, IEnumerator<IConfigSubscription>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IConfigSubscription <>2__current;

			private int <>l__initialThreadId;

			public FeatureSubscribe <>4__this;

			private IEnumerator<string> <>7__wrap1;

			IConfigSubscription IEnumerator<IConfigSubscription>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetActiveSubscriptions>d__31(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IConfigSubscription> IEnumerable<IConfigSubscription>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private sealed class <GetAllSubscriptionProducts>d__32 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			public FeatureSubscribe <>4__this;

			private IEnumerator<IConfigSubscription> <>7__wrap1;

			private IConfigSubscription <subscription>5__3;

			string IEnumerator<string>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetAllSubscriptionProducts>d__32(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <PurchaseSubscribe>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public FeatureSubscribe <>4__this;

			public string purchaseId;

			private bool <isSubscribe>5__2;

			private CancellationToken <token>5__3;

			private PurchaseResult <result>5__4;

			private UniTask<PurchaseResult>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RestoreSubscribe>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureSubscribe <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ServerSubscriptionData>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public FeatureSubscribe <>4__this;

			private string <error>5__2;

			private UniTask<NetworkRequestBase2<NetworkResultSubscriptions>>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnSubscribeChanged;

		private readonly HashSet<string> _networkSubscriptions;

		private IFeatureIAP _featureIAP;

		private IFeatureApplication _featureApplication;

		private Dictionary<string, IConfigSubscription> _subscriptionByProductIdMap;

		private List<IConfigSubscription> _subscriptions;

		private bool _isActiveSubscriptionDirty;

		private IConfigSubscription _activeSubscription;

		private Dictionary<string, IConfigSubscription> SubscriptionByProductIdMap
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigSubscription> Subscriptions
		{
			get
			{
				throw null;
			}
		}

		public bool IsSubscribe
		{
			get
			{
				throw null;
			}
		}

		public bool IsCanceled
		{
			get
			{
				throw null;
			}
		}

		public event Action OnSubscribeChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public void Initialize()
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public void UpdateSubscriptionState()
		{
			throw null;
		}

		public void RestoreSubscribe()
		{
			throw null;
		}

		public UniTask<bool> PurchaseSubscribe(string purchaseId)
		{
			throw null;
		}

		public void CancelSubscribe()
		{
			throw null;
		}

		public bool TryGetSubscriptionConfigByProductId(string productId, out IConfigSubscription configSubscription)
		{
			throw null;
		}

		public bool TryGetActiveSubscription(out IConfigSubscription configSubscription)
		{
			throw null;
		}

		public bool IsSubscriptionActive(string subscriptionId)
		{
			throw null;
		}

		public void OpenSubscriptionSelector(ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately)
		{
			throw null;
		}

		public void OpenSubscriptionSelector(string subscriptionId, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately)
		{
			throw null;
		}

		public int GetActivePurchaseOption(IConfigSubscription configSubscription)
		{
			throw null;
		}

		private UniTask RestoreSubscribe(CancellationToken token)
		{
			throw null;
		}

		private IEnumerable<IConfigSubscription> GetActiveSubscriptions()
		{
			throw null;
		}

		private IEnumerable<string> GetAllSubscriptionProducts()
		{
			throw null;
		}

		private void UpdateStatistic()
		{
			throw null;
		}

		private void ClearRewardCache()
		{
			throw null;
		}

		private void SetSubscriptionPlayerData(IConfigSubscription activeSubscription)
		{
			throw null;
		}

		private bool TryGetActiveSubscriptionFromPlayerData(out IConfigSubscription configSubscription)
		{
			throw null;
		}

		private UniTask ServerSubscriptionData(CancellationToken token)
		{
			throw null;
		}

		public FeatureSubscribe()
		{
			throw null;
		}

		private bool <ServerSubscriptionData>b__37_0()
		{
			throw null;
		}
	}
	public class FeatureSummon : FeatureBase, IFeatureSummon, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <SendRequest>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureSummon <>4__this;

			public SummonCardRequest request;

			private int <summonCounter>5__2;

			private UniTask<SummonCardRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<IDataEventSummon> m_OnSummon;

		private UniTask _summonTask;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureResources _featureResources;

		private DataFeatureSummon _dataFeatureSummon;

		private Dictionary<string, Dictionary<ConfigEnums.SummonRarityType, float>> _cachedRawDropChances;

		public bool Is3DChip
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool CanPurchaseChipsViaGems
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public event Action<IDataEventSummon> OnSummon
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		private void InvokeOnSummon(IEventBase eventBase)
		{
			throw null;
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void OnRemoteConfigUpdated(SayKitRemoteConfig config)
		{
			throw null;
		}

		public string GetRarityStringColor(ConfigEnums.RarityType rarity)
		{
			throw null;
		}

		public IDataSummonPanelConfig GetSummonPanelConfig(string summonType)
		{
			throw null;
		}

		public IDataSummonItem GetSummonItem(string summonType, ConfigEnums.SummonRarityType rarity)
		{
			throw null;
		}

		public IBaseWindow OpenSummonWindow(int tabIndex = 0, string tab = "")
		{
			throw null;
		}

		public void Summon(string summonType, int amount, bool isChips = false, bool isRewardAd = false)
		{
			throw null;
		}

		public string GetSummonChipCurrency(string summonType)
		{
			throw null;
		}

		public int GetChipPrice(string summonType)
		{
			throw null;
		}

		public int GetSummonPrice(string summonType)
		{
			throw null;
		}

		public int GetSummonPrice10(string summonType)
		{
			throw null;
		}

		public int GetSummonPriceCustom(string summonType, int summonCount)
		{
			throw null;
		}

		public bool CheckSummonPrice(string summonType, bool isPriceGem, int amount)
		{
			throw null;
		}

		public bool CheckSummonPrice10(string summonType)
		{
			throw null;
		}

		public bool CheckSummonChipPrice(string summonType, int amount)
		{
			throw null;
		}

		public IReadOnlyList<IDataSummonCard> GetPossibleCards(string summonType)
		{
			throw null;
		}

		public Dictionary<ConfigEnums.SummonRarityType, float> GetSummonDropRates(string summonType)
		{
			throw null;
		}

		private IReadOnlyList<float> CalculateChances(string summonType, ConfigEnums.SummonRarityType[] rarities)
		{
			throw null;
		}

		public string GetRarityName(ConfigEnums.SummonRarityType rarity)
		{
			throw null;
		}

		public IReadOnlyDictionary<ConfigEnums.SummonRarityType, float> GetRawSummonDropRates(string summonType)
		{
			throw null;
		}

		public Dictionary<ConfigEnums.SummonRarityType, float> GetMultipliedSummonDropRates(string summonType)
		{
			throw null;
		}

		public ConfigEnums.RarityType GetRarityType(ConfigEnums.SummonRarityType summonRarityType)
		{
			throw null;
		}

		private UniTask SendRequest(SummonCardRequest request)
		{
			throw null;
		}

		public FeatureSummon()
		{
			throw null;
		}

		private void <OnInitialized>b__17_0()
		{
			throw null;
		}

		internal static float <GetRawSummonDropRates>g__GetBaseChance|37_4(IDataSummonItem summonItem)
		{
			throw null;
		}
	}
	public static class EmailSupport
	{
		public static void SendEmail(string mailKey = null, string mailValue = null)
		{
			throw null;
		}

		private static string GetMailUrl(string mailKey = null, string mailValue = null)
		{
			throw null;
		}

		private static string GetSupportStringBody(string mailKey = null, string mailValue = null)
		{
			throw null;
		}

		private static string EscapeURL(string url)
		{
			throw null;
		}
	}
	public class FeatureSupport : FeatureBase, IFeatureSupport, IFeature, IHelpshiftEventsListener
	{
		[StructLayout((LayoutKind)3)]
		private struct <CheckUnreadMessageProcess>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureSupport <>4__this;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private bool _isLoggedIn;

		private HelpshiftSdk _helpshift;

		private Action m_OnNewMessageCounterChanged;

		public int NewMessageCounter
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public event Action OnNewMessageCounterChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public void ShowSupport(string reason = null, string description = null)
		{
			throw null;
		}

		public void Initialize()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		private void RegisterPushToken(string notificationToken)
		{
			throw null;
		}

		private void HelpshiftSdkSetPushToken()
		{
			throw null;
		}

		private void HelpshiftSdkLogin()
		{
			throw null;
		}

		private void HelpshiftSdkInit()
		{
			throw null;
		}

		private Dictionary<string, object> GetLocalApiConfig(string reason)
		{
			throw null;
		}

		private Dictionary<string, string> GetCustomMetadata()
		{
			throw null;
		}

		private Dictionary<string, object> GetCustomIssueFields(string reason)
		{
			throw null;
		}

		private string GetHelpshiftLocale(string gameLanguage)
		{
			throw null;
		}

		private UniTask CheckUnreadMessageProcess()
		{
			throw null;
		}

		void IHelpshiftEventsListener.HandleHelpshiftEvent(string eventName, Dictionary<string, object> eventData)
		{
			throw null;
		}

		void IHelpshiftEventsListener.AuthenticationFailedForUser(HelpshiftAuthenticationFailureReason reason)
		{
			throw null;
		}

		public FeatureSupport()
		{
			throw null;
		}
	}
	public class HelpshiftInstaller : MonoBehaviour
	{
		private const string HelpshiftDomainName = "blackdeck.helpshift.com";

		private const string HelpshiftAppId = "blackdeck_platform_20230830135155592-d797cb4a22e3750";

		public static HelpshiftSdk HelpshiftSdk
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private void Awake()
		{
			throw null;
		}

		private Dictionary<string, object> GetHelpshiftConfig()
		{
			throw null;
		}

		public HelpshiftInstaller()
		{
			throw null;
		}
	}
	internal sealed class FeatureTower : FeatureBase, IFeatureTower, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <InitializeFields>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTower <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ShowConnectedLootPopUp>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTower <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WaitAllRewards>d__96 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTower <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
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
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int CurrentTowerProgress
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsCanPlay
		{
			get
			{
				throw null;
			}
		}

		public int TowerStartProgress
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int LastTowerProgress
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int StartTowerFloor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int StartTowerKills
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int StartTowerMax
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int CurrentTowerFloor
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int TowerMaxFloor
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int StartCheckPoint
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int LastKills
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private bool IsMimicRandom
		{
			get
			{
				throw null;
			}
		}

		private bool IsUseChestOrGoldFirstPosition
		{
			get
			{
				throw null;
			}
		}

		private bool CageAndTwoMonoliths
		{
			get
			{
				throw null;
			}
		}

		public bool RewardWindowShown
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public UniTask InitializeFields(CancellationToken token)
		{
			throw null;
		}

		public int ProgressToTowerFloor(int inProgress)
		{
			throw null;
		}

		public int TowerFloorToProgress(int floor)
		{
			throw null;
		}

		public void OnTowerLevelWillStart(int towerFloor)
		{
			throw null;
		}

		private int CalculateLastTowerProgress()
		{
			throw null;
		}

		public void AddTowerEnemyKill()
		{
			throw null;
		}

		public List<ITowerCardID> CardIdsOnCheckpoint(int checkPointID, bool canGenerateBoss = true)
		{
			throw null;
		}

		public IEventTowerCheckPoint GetCheckPoint(int num)
		{
			throw null;
		}

		public int GetCardCategory(string inId)
		{
			throw null;
		}

		public IEventTowerFloor GetEventTowerFloor(int num)
		{
			throw null;
		}

		public int GetCardTowerLevel(int checkPointId, int floorNum, string cardId)
		{
			throw null;
		}

		public void SetGeneratedReward(IDataModelTowerLoot inRewards)
		{
			throw null;
		}

		public void SetupNewTowerEvent()
		{
			throw null;
		}

		public void SetStartEnemyDeck(IEnumerable<IBattleCard> inDeck)
		{
			throw null;
		}

		public List<IDeckCard> GetTowerDeckCards(bool generateNew)
		{
			throw null;
		}

		public void OnEnemyCardAddedOnField(ref IBattleCard card)
		{
			throw null;
		}

		public void OnCardDestroyed(IBattleCard card, CancellationToken token)
		{
			throw null;
		}

		public TowerFinishBattleRequest CreateFinishRequest(int checkPoint)
		{
			throw null;
		}

		public TowerCheckpointClearedRequest CreateCheckpointClearedRequest(int checkPoint)
		{
			throw null;
		}

		public List<IDataModelItem> GetChestFinalReward()
		{
			throw null;
		}

		public UniTask ShowConnectedLootPopUp(CancellationToken token)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelItem> GetAllLoot()
		{
			throw null;
		}

		private bool GenerateFirstPosition(ref List<int> pos)
		{
			throw null;
		}

		private void GenerateSecondPosition(ref List<int> pos, bool useChestOrGold)
		{
			throw null;
		}

		public void OnCloseRewardWindow()
		{
			throw null;
		}

		private void GoldRewardOrChestDestroyed(ref IBattleCard card, CancellationToken token)
		{
			throw null;
		}

		private UniTask WaitAllRewards()
		{
			throw null;
		}

		private void GenerateCheckPointLoot()
		{
			throw null;
		}

		private int GetNumberOfUnitsOnFloor(int floor)
		{
			throw null;
		}

		private IEnumerable<string> GetIdsWithBucketShift(int bucketShift, ConfigEnums.CardTypes cardType)
		{
			throw null;
		}

		private IDeckCard GetCageEnemy()
		{
			throw null;
		}

		private List<IDeckCard> GetCageEnemies(int count)
		{
			throw null;
		}

		private IDeckCard GetRewardOrEnemy(bool isReward)
		{
			throw null;
		}

		private int RandomZeroToInt(int maxCount)
		{
			throw null;
		}

		private bool IsGoldReward(string cardId)
		{
			throw null;
		}

		private bool IsGoldChest(string cardId)
		{
			throw null;
		}

		public FeatureTower()
		{
			throw null;
		}

		private void <CreateCheckpointClearedRequest>b__83_0(TowerCheckpointClearedRequest r)
		{
			throw null;
		}
	}
	public sealed class TowerData
	{
		public int TowerMaxProgress
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int LastTowerProgress
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public TowerData()
		{
			throw null;
		}
	}
	public class TownHallFeature : FeatureBase, IFeatureTownHall, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <UpgradeTownHall>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public TownHallFeature <>4__this;

			public ConfigEnums.FractionType fractionType;

			public bool altPrice;

			private UniTask<TownHallUpgradeRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<ConfigEnums.FractionType> m_OnTownHallUpgraded;

		private DataFeatureRank _dataFeatureRank;

		private DataFeatureTownHall _dataFeatureTownHall;

		public event Action<ConfigEnums.FractionType> OnTownHallUpgraded
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public bool IsLock()
		{
			throw null;
		}

		private void InvokeOnTownHallUpgraded(IEventBase eventBase)
		{
			throw null;
		}

		public UniTask UpgradeTownHall(ConfigEnums.FractionType fractionType, bool altPrice)
		{
			throw null;
		}

		public int GetCurrentLevel(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public int GetCurrentBonus(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public bool IsMaxLevel(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public int GetNextLevelBonus(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public string GetUpgradePriceString(ConfigEnums.FractionType fractionType, bool altPrice)
		{
			throw null;
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetUpgradePrice(ConfigEnums.FractionType fractionType, bool altPrice)
		{
			throw null;
		}

		public int GetAlertsCount()
		{
			throw null;
		}

		private ConfigEnums.ResourceType GetResourceForLeague(DataTypes.Leagues league)
		{
			throw null;
		}

		private int GetMedalConversionRate(ConfigEnums.ResourceType from, ConfigEnums.ResourceType to)
		{
			throw null;
		}

		public bool IsCanBuyUpgrade(ConfigEnums.FractionType fractionType, bool altPrice)
		{
			throw null;
		}

		public bool IsCanShowAltPrice(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public ConfigEnums.ResourceType GetResourceTypeForUpgrade(ConfigEnums.FractionType fractionType)
		{
			throw null;
		}

		public TownHallFeature()
		{
			throw null;
		}

		private bool <IsCanBuyUpgrade>b__19_0(KeyValuePair<ConfigEnums.ResourceType, int> kp)
		{
			throw null;
		}
	}
	public class FeatureTrophyRoad : FeatureBase, IFeatureTrophyRoad, IFeature, ILocalizable
	{
		[StructLayout((LayoutKind)3)]
		private struct <ClaimBonusRewards>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTrophyRoad <>4__this;

			public string trophyRoadId;

			private UniTask<DataTrophyRoadClaimBonusRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClaimReward>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTrophyRoad <>4__this;

			public IDataModelMission reward;

			public CancellationToken token;

			private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <PrepareConfigs>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTrophyRoad <>4__this;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<string> m_OnScoreChanged;

		private IUI _ui;

		private IData _data;

		private IAssets _assets;

		private ILocalization _localization;

		private IFeatureLiveOps _featureLiveOps;

		private IFeatureRewards _featureRewards;

		private IFeatureMissions _featureMissions;

		private IFeaturePlayer _featurePlayer;

		private IFeatureTimer _featureTimer;

		private DataFeatureTrophyRoad _dataFeatureTrophyRoad;

		private ITrophyRoadPlayerDataModel _playerDataModel;

		private ITrophyRoadConfigProvider _configProvider;

		private bool _isInitialized;

		private const string TooltipsLocalizeKey = "PopUps.TrophyRoad.FindPopUp";

		private const string TimerLocalizeKey = "Windows.TrophyRoad.Timer.Text";

		private const string AlternativeTimerLocalizeKey = "Windows.TrophyRoad.Timer.AlternativeText";

		private const string RewardLocalizeKey = "PopUps.TrophyRoad.ClaimRewardPopUp";

		private const string CollectedLocalizeKey = "PopUps.TrophyRoad.CollectedReward";

		private Dictionary<string, IConfigLiveOpsEvent> ProgressCurrencyToConfigMap
		{
			get
			{
				throw null;
			}
		}

		private static string CollectedRewardInfoKey
		{
			get
			{
				throw null;
			}
		}

		private static string CollectedRewardLabelKey
		{
			get
			{
				throw null;
			}
		}

		private static string RewardPopUpTitleKey
		{
			get
			{
				throw null;
			}
		}

		private static string FindPopUpInfoKey
		{
			get
			{
				throw null;
			}
		}

		private static string FindPopUpLabelKey
		{
			get
			{
				throw null;
			}
		}

		public event Action<string> OnScoreChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public LocalizationValidationResult ValidateLocalizations(ILocalization localization)
		{
			throw null;
		}

		public UniTask ClaimBonusRewards(string trophyRoadId, CancellationToken token)
		{
			throw null;
		}

		public UniTask ClaimReward(IDataModelMission reward, CancellationToken token)
		{
			throw null;
		}

		public string GetLastTimeText(string trophyRoadId)
		{
			throw null;
		}

		public string GetAlternativeTimeText(string trophyRoadId)
		{
			throw null;
		}

		public int GetHoursToEnd(string trophyRoadId)
		{
			throw null;
		}

		public string GetTrophyRoadBySoftCurrency(string softCurrencyId)
		{
			throw null;
		}

		public void OpenWindow(string trophyRoadId, Action onInfoButtonClick, Action onShopButtonClick, IConfigLiveOpsEvent shopEventConfig)
		{
			throw null;
		}

		public void ShowBonusRewardPopUp(string trophyRoadId)
		{
			throw null;
		}

		public void ShowTransitionPopUp(string trophyRoadId)
		{
			throw null;
		}

		public void ShowCollectedPopUp(string trophyRoadId, RectTransform rectTransform)
		{
			throw null;
		}

		public void ShowLootPopUp(string trophyRoadId, IDataModelItem loot, int index)
		{
			throw null;
		}

		public float GetEventProgress(string trophyRoadId)
		{
			throw null;
		}

		public IReadOnlyList<IDataModelMission> GetRewardMissions(string trophyRoadId)
		{
			throw null;
		}

		public int GetRewardLevel(string trophyRoadId, string rewardId)
		{
			throw null;
		}

		public IDataModelMission GetNextRewardMission(string trophyRoadId)
		{
			throw null;
		}

		public int GetNextLevel(string trophyRoadId)
		{
			throw null;
		}

		public bool IsCompleted(string trophyRoadId)
		{
			throw null;
		}

		public int GetBonusRewardsCount(string trophyRoadId)
		{
			throw null;
		}

		public List<IDataModelMission> GetUncompletedSpecialRewardMissions(string trophyRoadId)
		{
			throw null;
		}

		public int GetAlertCount(string trophyRoadId)
		{
			throw null;
		}

		public List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs()
		{
			throw null;
		}

		private IReadOnlyList<IDataModelMission> GetUncollectedMissions(string trophyRoadId)
		{
			throw null;
		}

		private int GetPointsToComplete(string trophyRoadId)
		{
			throw null;
		}

		private IDataModelMission GetBonusLevel(string trophyRoadId)
		{
			throw null;
		}

		private int GetEventPoints(string trophyRoadId)
		{
			throw null;
		}

		private int GetBonusMissionIndex(string trophyRoadId)
		{
			throw null;
		}

		private void OnSoftCurrencyChanged(IEventBase baseEvent)
		{
			throw null;
		}

		private void OnMissionComplete(IEventBase baseEvent)
		{
			throw null;
		}

		private void OnMissionStatusChanged(IEventBase baseEvent)
		{
			throw null;
		}

		private void OnMissionStatusChanged(DataModelMission missionModel)
		{
			throw null;
		}

		private void OnMissionStatusChanged(IConfigMission missionConfig)
		{
			throw null;
		}

		private UniTask PrepareConfigs()
		{
			throw null;
		}

		public FeatureTrophyRoad()
		{
			throw null;
		}

		private void <ClaimBonusRewards>b__36_0()
		{
			throw null;
		}
	}
	public class LocalTrophyRoadConfigProvider : ITrophyRoadConfigProvider
	{
		[StructLayout((LayoutKind)3)]
		private struct <GetTrophyRoadConfigAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IConfigTrophyRoad> <>t__builder;

			private AsyncOperationHandle<IConfigTrophyRoad> <op>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string LocalTrophyRoadTextConfig = "LocalTrophyRoadTextConfig";

		private IConfig _config;

		private ILocalization _localization;

		private IFeatureLiveOps _featureLiveOps;

		public LocalTrophyRoadConfigProvider(IConfig config, ILocalization localization)
		{
			throw null;
		}

		public List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs()
		{
			throw null;
		}

		public UniTask<IConfigTrophyRoad> GetTrophyRoadConfigAsync(string trophyRoadId)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetEventConfig(string trophyRoadId)
		{
			throw null;
		}

		public int GetRank(IDataPlayer playerData)
		{
			throw null;
		}

		public string Localize(string localizationKey)
		{
			throw null;
		}

		public string Localize(string localizationKey, object[] args)
		{
			throw null;
		}
	}
	public class TrophyRoadPlayerDataModel : ITrophyRoadPlayerDataModel
	{
		[StructLayout((LayoutKind)3)]
		private struct <ClaimBonusRequestAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<DataTrophyRoadClaimBonusRequest> <>t__builder;

			public TrophyRoadPlayerDataModel <>4__this;

			public DataTrophyRoadClaimBonusRequest request;

			private UniTask<DataTrophyRoadClaimBonusRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateRequestAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<DataTrophyRoadUpdateRequest> <>t__builder;

			public TrophyRoadPlayerDataModel <>4__this;

			public DataTrophyRoadUpdateRequest request;

			private UniTask<DataTrophyRoadUpdateRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IData _data;

		private ITrophyRoadConfigProvider _configProvider;

		private IFeatureMissions _featureMissions;

		public TrophyRoadPlayerDataModel(IData data, ITrophyRoadConfigProvider configProvider)
		{
			throw null;
		}

		public IDataModelMission GetMissionData(string missionId)
		{
			throw null;
		}

		public int GetEventPoints(string trophyRoadId)
		{
			throw null;
		}

		public int GetBonusRewardsCount(string trophyRoadId)
		{
			throw null;
		}

		public UniTask<DataTrophyRoadUpdateRequest> UpdateRequestAsync(DataTrophyRoadUpdateRequest request)
		{
			throw null;
		}

		public UniTask<DataTrophyRoadClaimBonusRequest> ClaimBonusRequestAsync(DataTrophyRoadClaimBonusRequest request)
		{
			throw null;
		}
	}
	public class TutorialCustomConditionCardClassesUnlock : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionCardClassesUnlock()
		{
			throw null;
		}
	}
	public class TutorialCustomConditionCardFoil : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionCardFoil()
		{
			throw null;
		}
	}
	public class TutorialCustomConditionCardLevelCap : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionCardLevelCap()
		{
			throw null;
		}
	}
	public class TutorialCustomConditionCardSkins : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionCardSkins()
		{
			throw null;
		}
	}
	public class TutorialCustomConditionCardTrait : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionCardTrait()
		{
			throw null;
		}
	}
	public class TutorialCustomConditionDungeonFactionsAvailable : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionDungeonFactionsAvailable()
		{
			throw null;
		}
	}
	public class TutorialCustomConditionPromoteGod : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionPromoteGod()
		{
			throw null;
		}
	}
	public class TutorialCustomConditionSummonGods : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionSummonGods()
		{
			throw null;
		}
	}
	public class TutorialCustomConditionSummonIs3DChip : ITutorialCustomCondition
	{
		public TutorialStepCustomCondition Type
		{
			get
			{
				throw null;
			}
		}

		public bool CheckCondition()
		{
			throw null;
		}

		public TutorialCustomConditionSummonIs3DChip()
		{
			throw null;
		}
	}
	public class FeatureTutorialCustom : FeatureBase, IFeatureTutorialCustom, IFeature
	{
		private readonly Dictionary<TutorialStepCustomCondition, ITutorialCustomCondition> _customConditions;

		private readonly Dictionary<Type, ITutorialCustomLogic> _customLogics;

		public override void OnInitialized()
		{
			throw null;
		}

		private void InitConditions()
		{
			throw null;
		}

		private void InitLogics()
		{
			throw null;
		}

		public bool CheckCondition(TutorialStepCustomCondition condition)
		{
			throw null;
		}

		public void StartStep(IConfigTutorialCustomLogic logicConfig)
		{
			throw null;
		}

		public void CompleteStep(IConfigTutorialCustomLogic logicConfig)
		{
			throw null;
		}

		public FeatureTutorialCustom()
		{
			throw null;
		}
	}
	public abstract class TutorialCustomLogicBase<T> : ITutorialCustomLogic where T : IConfigTutorialCustomLogic
	{
		public Type ConfigType
		{
			get
			{
				throw null;
			}
		}

		public virtual void StartStep(T config)
		{
			throw null;
		}

		public virtual void CompleteStep(T config)
		{
			throw null;
		}

		void ITutorialCustomLogic.StartStep(IConfigTutorialCustomLogic config)
		{
			throw null;
		}

		void ITutorialCustomLogic.CompleteStep(IConfigTutorialCustomLogic config)
		{
			throw null;
		}

		protected TutorialCustomLogicBase()
		{
			throw null;
		}
	}
	public class TutorialCustomLogicCompleteStage : TutorialCustomLogicBase<ConfigTutorialCustomLogicCompleteStage>
	{
		public override void StartStep(ConfigTutorialCustomLogicCompleteStage config)
		{
			throw null;
		}

		public TutorialCustomLogicCompleteStage()
		{
			throw null;
		}
	}
	public class TutorialCustomLogicExitToMainMenu : TutorialCustomLogicBase<ConfigTutorialCustomLogicExitToMainMenu>
	{
		public override void CompleteStep(ConfigTutorialCustomLogicExitToMainMenu config)
		{
			throw null;
		}

		public TutorialCustomLogicExitToMainMenu()
		{
			throw null;
		}
	}
	public class TutorialCustomLogicReceiveEssence : TutorialCustomLogicBase<ConfigTutorialCustomLogicReceiveEssence>
	{
		public override void StartStep(ConfigTutorialCustomLogicReceiveEssence config)
		{
			throw null;
		}

		public TutorialCustomLogicReceiveEssence()
		{
			throw null;
		}
	}
	public class TutorialCustomLogicReceiveResources : TutorialCustomLogicBase<ConfigTutorialCustomLogicReceiveResources>
	{
		public override void StartStep(ConfigTutorialCustomLogicReceiveResources config)
		{
			throw null;
		}

		public TutorialCustomLogicReceiveResources()
		{
			throw null;
		}
	}
	public class TutorialCustomLogicTutorialStage20_EquipmentEquip : TutorialCustomLogicBase<ConfigTutorialCustomLogicTutorialStage20_EquipmentEquip>
	{
		public override void StartStep(ConfigTutorialCustomLogicTutorialStage20_EquipmentEquip config)
		{
			throw null;
		}

		public TutorialCustomLogicTutorialStage20_EquipmentEquip()
		{
			throw null;
		}
	}
	public sealed class FeatureTutorial : FeatureBase, IFeatureTutorial, IFeature, IFeatureLateUpdate
	{
		[StructLayout((LayoutKind)3)]
		private struct <CheatSkipTutorial>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IConfigTutorialStage beforeThis;

			public bool isOnlyMain;

			public FeatureTutorial <>4__this;

			public CancellationToken token;

			private UniTask<BlackDeck.Tutorial.DataRequestTutorialCheatComplete>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnClickBackground>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTutorial <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnClickItem>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTutorial <>4__this;

			public string id;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly ILogger Logger;

		private readonly List<FeatureTutorialStage> _stages;

		private FeatureTutorialStage _activeStage;

		private IFeatureApplication _featureApplication;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureMissions _featureMissions;

		private IFeaturePlayer _featurePlayer;

		private IFeatureGuilds _featureGuilds;

		private Action<IFeatureTutorialStage> m_OnStageStart;

		private Action<IFeatureTutorialStep> m_OnStepStart;

		private Action<IFeatureTutorialStage> m_OnStageComplete;

		public bool IsComplete
		{
			get
			{
				throw null;
			}
		}

		public bool IsCompleteMain
		{
			get
			{
				throw null;
			}
		}

		public bool IsCompleteFirstStage
		{
			get
			{
				throw null;
			}
		}

		public bool IsCompleteSecondStage
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.OverrideCardItemId OverrideCardItemId
		{
			get
			{
				throw null;
			}
		}

		public event Action<IFeatureTutorialStage> OnStageStart
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<IFeatureTutorialStep> OnStepStart
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public event Action<IFeatureTutorialStage> OnStageComplete
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public void Initialize(IReadOnlyList<IConfigTutorialStage> stages)
		{
			throw null;
		}

		public override void OnDispose()
		{
			throw null;
		}

		public bool IsCompleteStage(string stageName)
		{
			throw null;
		}

		public IFeatureTutorialStage GetStageThatCanRun(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null)
		{
			throw null;
		}

		public IFeatureTutorialStage StageTrigger(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null)
		{
			throw null;
		}

		public IFeatureTutorialStage StageActive()
		{
			throw null;
		}

		public void StageCancel()
		{
			throw null;
		}

		public void StageComplete()
		{
			throw null;
		}

		public UniTask OnClickBackground(CancellationToken token)
		{
			throw null;
		}

		public UniTask OnClickItem(string id, CancellationToken token)
		{
			throw null;
		}

		public UniTask CheatSkipTutorial(IConfigTutorialStage beforeThis, bool isOnlyMain, CancellationToken token)
		{
			throw null;
		}

		public bool IsNeedReturnToMainMenu()
		{
			throw null;
		}

		public void SetCompleteStage(string stageId)
		{
			throw null;
		}

		public void OnLateUpdate()
		{
			throw null;
		}

		private void StepStart(IFeatureTutorialStep step)
		{
			throw null;
		}

		private void OnGuildLeave()
		{
			throw null;
		}

		private void OnRoleChanged(bool isPromoted)
		{
			throw null;
		}

		public FeatureTutorial()
		{
			throw null;
		}

		static FeatureTutorial()
		{
			throw null;
		}
	}
	public abstract class FeatureTutorialBase<TConfig> where TConfig : IConfigTutorialBase
	{
		[StructLayout((LayoutKind)3)]
		private struct <Wait>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTutorialBase<TConfig> <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected readonly IFeatureApplication FeatureApplication;

		protected readonly IFeatureCardAbilityUpgrade FeatureCardAbilityUpgrade;

		protected readonly IFeatureGuilds FeatureGuilds;

		protected readonly IFeatureGuildWar FeatureGuildWar;

		protected readonly IFeatureDecks FeatureDecks;

		protected readonly IFeatureAutoEquipDeck FeatureAutoEquipDeck;

		protected readonly IFeatureCardCollection FeatureCardCollection;

		protected readonly IFeatureTutorialCustom FeatureTutorialCustom;

		protected readonly DataFeatureRank DataFeatureRank;

		public TConfig Config
		{
			get
			{
				throw null;
			}
		}

		public bool IsRunning
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsComplete
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		protected FeatureTutorialBase(TConfig config, bool isComplete)
		{
			throw null;
		}

		public virtual void Began()
		{
			throw null;
		}

		public virtual void Cancel()
		{
			throw null;
		}

		public virtual void Complete()
		{
			throw null;
		}

		public virtual bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStag, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards)
		{
			throw null;
		}

		public UniTask Wait(CancellationToken token)
		{
			throw null;
		}

		private bool <Wait>b__25_0()
		{
			throw null;
		}
	}
	public sealed class FeatureTutorialStage : FeatureTutorialBase<IConfigTutorialStage>, IFeatureTutorialStage
	{
		[StructLayout((LayoutKind)3)]
		private struct <OnClickBackground>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTutorialStage <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnClickItem>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTutorialStage <>4__this;

			public string itemId;

			public CancellationToken token;

			private IEnumerator<IConfigTutorialItem> <>7__wrap1;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnStepComplete>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTutorialStage <>4__this;

			public CancellationToken token;

			public bool skip;

			private TutorialPhase <phase>5__2;

			private int <turn>5__3;

			private int <battleStage>5__4;

			private int <rank>5__5;

			private int <lastStage>5__6;

			private string <claimedMission>5__7;

			private IEnumerable<IDataModelMission> <notClaimedMissions>5__8;

			private IEnumerable<IDataModelMission> <notCompleteMissions>5__9;

			private IReadOnlyList<IDeckCard> <cards>5__10;

			private FeatureTutorialStep <step>5__11;

			private bool <forceComplete>5__12;

			private FeatureTutorialStep <completeStep>5__13;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <PauseBattle>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public float secondsDelay;

			public CancellationToken token;

			public FeatureTutorialStage <>4__this;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StageTrigger>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public FeatureTutorialStage <>4__this;

			public TutorialPlace place;

			public TutorialPhase phase;

			public CancellationToken token;

			public bool isFirst;

			public int turn;

			public int battleStage;

			public int rank;

			public int lastStage;

			public string claimedMission;

			public bool isBanned;

			public IEnumerable<IDataModelMission> notClaimedMissions;

			public IEnumerable<IDataModelMission> notCompleteMissions;

			public IReadOnlyList<IDeckCard> playerCards;

			private UniTask.Awaiter <>u__1;

			private FeatureTutorialStep <step>5__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static Action<IFeatureTutorialStep> m_OnStepStart;

		private readonly List<FeatureTutorialStep> _steps;

		private FeatureTutorialStep _stepActive;

		private FeatureTutorialStep _stepWait;

		private IFeatureCardCollection _featureCardCollection;

		private IFeatureMissions _featureMissions;

		private IFeaturePlayer _featurePlayer;

		private IFeatureTutorialCustom _featureTutorialCustom;

		private float _timescalePrevious;

		private const float TIMESCALE_PAUSE = 0f;

		public IFeatureTutorialStep StepActive
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<FeatureTutorialStep> Steps
		{
			get
			{
				throw null;
			}
		}

		public bool IsMain
		{
			get
			{
				throw null;
			}
		}

		public bool IsStarted
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static event Action<IFeatureTutorialStep> OnStepStart
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public FeatureTutorialStage(IConfigTutorialStage stageConfig, bool isComplete)
		{
			throw null;
		}

		public override void Began()
		{
			throw null;
		}

		public override void Complete()
		{
			throw null;
		}

		public override void Cancel()
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		private List<TutorialItem> GetItems()
		{
			throw null;
		}

		public UniTask StageTrigger(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards, bool isFirst, CancellationToken token)
		{
			throw null;
		}

		private UniTask PauseBattle(float secondsDelay, CancellationToken token)
		{
			throw null;
		}

		public override bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards)
		{
			throw null;
		}

		public UniTask OnClickBackground(CancellationToken token)
		{
			throw null;
		}

		public UniTask OnClickItem(string itemId, CancellationToken token)
		{
			throw null;
		}

		public void CurrentStepComplete()
		{
			throw null;
		}

		private bool FirstStepCanRun(FeatureTutorialStep step, TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards)
		{
			throw null;
		}

		private UniTask OnStepComplete(bool skip, CancellationToken token)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}
	}
	public class FeatureTutorialStep : FeatureTutorialBase<IConfigTutorialStep>, IFeatureTutorialStep
	{
		private static readonly ILogger Logger;

		public bool LogicOnly
		{
			get
			{
				throw null;
			}
		}

		public FeatureTutorialStep(IConfigTutorialStep configStep, bool isComplete)
		{
			throw null;
		}

		public override bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		static FeatureTutorialStep()
		{
			throw null;
		}
	}
	public class FeatureWheelOfFortune : FeatureBase, IFeatureWheelOfFortune, IFeature
	{
		private DataFeatureRank _dataFeatureRank;

		public override void OnInitialized()
		{
			throw null;
		}

		public bool IsLock()
		{
			throw null;
		}

		public void ShowWheelOfFortunePopUp()
		{
			throw null;
		}

		public bool IsSilverSpinAvailable()
		{
			throw null;
		}

		public UniTask<DataRequestWheelOfFortuneSpin> Spin(bool isGoldSpin)
		{
			throw null;
		}

		public FeatureWheelOfFortune()
		{
			throw null;
		}
	}
	public class XPBoostFeature : FeatureBase, IXPBoostFeature, IFeature
	{
		[StructLayout((LayoutKind)3)]
		private struct <UseBoost>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public XPBoostFeature <>4__this;

			public int amount;

			public CancellationToken token;

			private UniTask<UseTemporaryResourceRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action<bool> m_OnStateChanged;

		private const int _activeBoostEndSoonTime = 12;

		private bool _isNeedResetShowTimer;

		private IFeatureTimer _featureTimer;

		private DataFeatureRank _dataFeatureRank;

		public bool IsActive
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsBoostEndSoon
		{
			get
			{
				throw null;
			}
		}

		public bool IsNeedResetShowTimer
		{
			get
			{
				throw null;
			}
		}

		public event Action<bool> OnStateChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public override void OnInitialized()
		{
			throw null;
		}

		public UniTask UseBoost(int amount, CancellationToken token)
		{
			throw null;
		}

		public string GetTimeLeft()
		{
			throw null;
		}

		public void CheckToActivate()
		{
			throw null;
		}

		public void ResetShowPopUpCooldown(bool isNeedReset = true)
		{
			throw null;
		}

		public bool IsNeedShowPopUp(DataTypes.OfferDisplayArea displayArea)
		{
			throw null;
		}

		private void UpdateState(bool newState)
		{
			throw null;
		}

		private void TimerUpdatedHandler()
		{
			throw null;
		}

		private void CheckToDeactivate()
		{
			throw null;
		}

		private bool CheckBoostEndSoon()
		{
			throw null;
		}

		private bool CheckShowPopUp()
		{
			throw null;
		}

		public XPBoostFeature()
		{
			throw null;
		}
	}
}
