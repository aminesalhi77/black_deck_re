using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Features;

public sealed class FeatureCardSkins : FeatureBase, IFeatureCardSkins, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAltUpgradeCardSkin_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureCardSkins _003C_003E4__this;

		public IDeckCard deckCard;

		public string skinId;

		public CancellationToken token;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAssignCardSkin_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureCardSkins _003C_003E4__this;

		public IDeckCard deckCard;

		public string skinId;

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
	private struct _003CResetCardSkin_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureCardSkins _003C_003E4__this;

		public IDeckCard deckCard;

		public string skinId;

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
	private struct _003CSelectCardSkin_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureCardSkins _003C_003E4__this;

		public IDeckCard deckCard;

		public string skinId;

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
	private struct _003CSelectDefaultSkin_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureCardSkins _003C_003E4__this;

		public IDeckCard deckCard;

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
	private struct _003CUpgradeCardSkin_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureCardSkins _003C_003E4__this;

		public IDeckCard deckCard;

		public string skinId;

		public CancellationToken token;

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

	[CompilerGenerated]
	private Action? m_OnCardSkinChanged;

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

	public event Action? OnCardSkinChanged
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

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public override T GetFeatureConfigProvider<T>()
	{
		return null;
	}

	public IConfigCardSkin GetCardSkinConfig(IDataModelItem modelItem)
	{
		return null;
	}

	public void OpenCardSkinsWindow(IDeckCard deckCard)
	{
	}

	public void OpenAssignCardSkinPopup(IDeckCard deckCard, IConfigCardSkin cardSkin)
	{
	}

	public void OpenCardSkinInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin)
	{
	}

	public void OpenCardSkinInfoPopUp(string cardSkinId)
	{
	}

	public void OpenFindCardSkinPopUp(IConfigCardSkin cardSkin)
	{
	}

	public void OpenCardInfoPopUp(IDeckCard deckCard, CardInfoViewMode infoViewMode, ConfigEnums.CardInfoPage infoPage)
	{
	}

	public void OpenCardSkinsInspectPopUp(IDeckCard deckCard, ConfigEnums.CardSkinsInspectMode cardSkinsInspectMode)
	{
	}

	public void OpenCardBigIconPopUp(IDeckCard deckCard, bool isHideRewardState, bool isDefaultCardSprite)
	{
	}

	public void OpenCardSkinBigIconPopUp(IConfigCardSkin cardSkin)
	{
	}

	public void OpenResetCardSkinPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin)
	{
	}

	public void OpenCardSkinSacrificePopUp(IDeckCard deckCard, Action callback)
	{
	}

	public void OpenCardSkinLevelsInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState)
	{
	}

	public void ShowLockedSkinTooltip(RectTransform rect)
	{
	}

	public void ShowUnassignedSkinTooltip(RectTransform rect)
	{
	}

	public void ShowInfoCardSkinsTooltip(IConfigCardSkin configCardSkin, RectTransform rect)
	{
	}

	public void ShowInfoCardSkinsTooltip(string cardSkinId, RectTransform rect)
	{
	}

	private void ShowTransitionTooltipsWindow(ConfigEnums.ResourceType resource)
	{
	}

	public void SetLocalDontShowSacrificeCardSkins(bool value)
	{
	}

	[AsyncStateMachine(typeof(_003CSelectCardSkin_003Ed__38))]
	public UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSelectDefaultSkin_003Ed__39))]
	public UniTask SelectDefaultSkin(IDeckCard deckCard, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CAssignCardSkin_003Ed__40))]
	public UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpgradeCardSkin_003Ed__41))]
	public UniTask<bool> UpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CAltUpgradeCardSkin_003Ed__42))]
	public UniTask<bool> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CResetCardSkin_003Ed__43))]
	public UniTask<bool> ResetCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
	{
		return default;
	}

	public ConfigEnums.CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId)
	{
		return ConfigEnums.CardSkinState.None;
	}

	public string GetSelectedCardSkinId(IDeckCard deckCard)
	{
		return null;
	}

	public int GetAvailableSkinsCount(string skinId)
	{
		return 0;
	}

	public int GetCurrentSkinLevel(IDeckCard deckCard, string skinId)
	{
		return 0;
	}

	public int GetAttachedSkinsCount(IDeckCard deckCard)
	{
		return 0;
	}

	public List<NetworkPlayerDeckCardSkin> GetAttachedSkins(string cardId)
	{
		return null;
	}

	public IReadOnlyList<IConfigCardSkin> GetAttachedSkinsConfigs(IDeckCard deckCard)
	{
		return null;
	}

	public IReadOnlyDictionary<ConfigEnums.AbilityStatsType, float> GetAttachedSkinsStats(List<NetworkPlayerDeckCardSkin> cardSkins)
	{
		return null;
	}

	public IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> GetMaxDeckCardSkins(IDeckCard deckCard)
	{
		return null;
	}

	public bool IsAltSkinUpgradePrice(IDeckCard deckCard, string skinId)
	{
		return false;
	}

	public string GetSkinUpgradePriceString(IDeckCard deckCard, string skinId)
	{
		return null;
	}

	public string GetAltSkinUpgradePriceString(IDeckCard deckCard, string skinId)
	{
		return null;
	}

	public string GetSkinResetPriceString()
	{
		return null;
	}

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(IDeckCard deckCard, string skinId)
	{
		return null;
	}

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinsResetResources(IDeckCard deckCard)
	{
		return null;
	}

	public int GetMaxSkinLevel(string cardId, string skinId)
	{
		return 0;
	}

	public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int level)
	{
		return null;
	}

	public IConfigCardSkin GetCardSkinConfig(string skinId)
	{
		return null;
	}

	public IConfigCardSkin? TryGetCardSkinConfig(string? skinId)
	{
		return null;
	}

	public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(IDeckCard deckCard)
	{
		return null;
	}

	public IConfigCardSkin GetCardSkinConfig(IDeckCard deckCard, string skinId)
	{
		return null;
	}

	public Color GetSkinHangerColor(ConfigEnums.RarityType rarityType)
	{
		return default;
	}

	public Color GetSkinRarityColor(ConfigEnums.RarityType rarityType)
	{
		return default;
	}

	public string GetSkinRarityColorString(ConfigEnums.RarityType rarity)
	{
		return null;
	}

	public string GetSkinLocalizedTitle(string skinId)
	{
		return null;
	}

	public string GetSkinLocalizedName(string skinId)
	{
		return null;
	}

	public string GetCardSkinsLocalizedTitle(IDeckCard deckCard)
	{
		return null;
	}

	public bool IsCardSupportSkins(IDeckCard card)
	{
		return false;
	}

	public bool IsCardSkinsLocked()
	{
		return false;
	}

	public bool IsCardSkinsFeatureLocked()
	{
		return false;
	}

	public string FormatStatValue(float value, ConfigEnums.AbilityStatsType statType)
	{
		return null;
	}

	public bool IsUnAttachedSkins(IDeckCard deckCard)
	{
		return false;
	}

	public int GetAvatarSkinUnlockLevel()
	{
		return 0;
	}

	private void OnCardSkinChangedEvent(IEventBase baseEvent)
	{
	}

	private void OnCodexChanged()
	{
	}

	private void ShowInfoPopUp(string label, string body, RectTransform rect)
	{
	}

	private IConfigCardSkinUpgradeLevel GetNextSkinUpgradeConfig(IDeckCard deckCard, string skinId)
	{
		return null;
	}

	private IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetAltSkinUpgradePrice(IDeckCard deckCard, string skinId)
	{
		return null;
	}

	private IReadOnlyDictionary<ConfigEnums.ResourceType, int> CalculateAltSkinUpgradePrice(IDeckCard deckCard, string skinId)
	{
		return null;
	}

	private int GetUpgradeConversionRate(ConfigEnums.ResourceType from, ConfigEnums.ResourceType to, int rate)
	{
		return 0;
	}

	private IReadOnlyList<IConfigCardSkin> GetAvailableCardSkins(IDeckCard deckCard)
	{
		return null;
	}
}
