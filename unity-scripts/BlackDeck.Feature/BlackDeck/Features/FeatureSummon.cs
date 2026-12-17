using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureSummon : FeatureBase, IFeatureSummon, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendRequest_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureSummon _003C_003E4__this;

		public SummonCardRequest request;

		private int _003CsummonCounter_003E5__2;

		private UniTask<SummonCardRequest>.Awaiter _003C_003Eu__1;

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

	[CompilerGenerated]
	private Action<IDataEventSummon> m_OnSummon;

	private UniTask _summonTask;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureResources _featureResources;

	private DataFeatureSummon _dataFeatureSummon;

	private Dictionary<string, Dictionary<ConfigEnums.SummonRarityType, float>> _cachedRawDropChances;

	public bool Is3DChip { get; private set; }

	public bool CanPurchaseChipsViaGems { get; private set; }

	public event Action<IDataEventSummon> OnSummon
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

	private void InvokeOnSummon(IEventBase eventBase)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void OnRemoteConfigUpdated(SayKitRemoteConfig? config)
	{
	}

	public string GetRarityStringColor(ConfigEnums.RarityType rarity)
	{
		return null;
	}

	public IDataSummonPanelConfig GetSummonPanelConfig(string summonType)
	{
		return null;
	}

	public IDataSummonItem GetSummonItem(string summonType, ConfigEnums.SummonRarityType rarity)
	{
		return null;
	}

	public IBaseWindow OpenSummonWindow(int tabIndex = 0, string tab = "")
	{
		return null;
	}

	public void Summon(string summonType, int amount, bool isChips = false, bool isRewardAd = false)
	{
	}

	public string GetSummonChipCurrency(string summonType)
	{
		return null;
	}

	public int GetChipPrice(string summonType)
	{
		return 0;
	}

	public int GetSummonPrice(string summonType)
	{
		return 0;
	}

	public int GetSummonPrice10(string summonType)
	{
		return 0;
	}

	public int GetSummonPriceCustom(string summonType, int summonCount)
	{
		return 0;
	}

	public bool CheckSummonPrice(string summonType, bool isPriceGem, int amount)
	{
		return false;
	}

	public bool CheckSummonPrice10(string summonType)
	{
		return false;
	}

	public bool CheckSummonChipPrice(string summonType, int amount)
	{
		return false;
	}

	public IReadOnlyList<IDataSummonCard> GetPossibleCards(string summonType)
	{
		return null;
	}

	public Dictionary<ConfigEnums.SummonRarityType, float> GetSummonDropRates(string summonType)
	{
		return null;
	}

	private IReadOnlyList<float> CalculateChances(string summonType, ConfigEnums.SummonRarityType[] rarities)
	{
		return null;
	}

	public string GetRarityName(ConfigEnums.SummonRarityType rarity)
	{
		return null;
	}

	public IReadOnlyDictionary<ConfigEnums.SummonRarityType, float> GetRawSummonDropRates(string summonType)
	{
		return null;
	}

	public Dictionary<ConfigEnums.SummonRarityType, float> GetMultipliedSummonDropRates(string summonType)
	{
		return null;
	}

	public ConfigEnums.RarityType GetRarityType(ConfigEnums.SummonRarityType summonRarityType)
	{
		return ConfigEnums.RarityType.None;
	}

	[AsyncStateMachine(typeof(_003CSendRequest_003Ed__40))]
	private UniTask SendRequest(SummonCardRequest request)
	{
		return default;
	}
}
