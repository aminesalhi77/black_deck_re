using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BlackDeck.Data;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TopPanel : MonoBehaviour, ITopPanel
{
	[CompilerGenerated]
	private sealed class _003CSelectInactiveTopBarItem_003Ed__59 : IEnumerable<UniversalTopBarItem>, IEnumerable, IEnumerator<UniversalTopBarItem>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UniversalTopBarItem _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TopPanel _003C_003E4__this;

		private int count;

		public int _003C_003E3__count;

		private int _003CstartIndex_003E5__2;

		private int _003Clength_003E5__3;

		private int _003Ci_003E5__4;

		UniversalTopBarItem IEnumerator<UniversalTopBarItem>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSelectInactiveTopBarItem_003Ed__59(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<UniversalTopBarItem> IEnumerable<UniversalTopBarItem>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[SerializeField]
	private TopPanelBarItem[] items;

	[SerializeField]
	private UniversalTopBarItem[] universalItems;

	[SerializeField]
	[Space]
	private GameObject gemBar;

	[SerializeField]
	[Space]
	private Transform staminaTransform;

	[SerializeField]
	private Transform staminaArenaTransform;

	[SerializeField]
	private Transform coinTransform;

	[SerializeField]
	private Transform gemsTransform;

	[SerializeField]
	private Transform gemsNoButtonTransform;

	[SerializeField]
	private Transform adTicketTransform;

	[SerializeField]
	private Transform essenceTransform;

	[SerializeField]
	private Transform classPointTransform;

	[SerializeField]
	private Transform cardLevelPointTransform;

	[SerializeField]
	private Transform foodR3Transform;

	[SerializeField]
	private Transform foodR4Transform;

	[SerializeField]
	private Transform foodR5Transform;

	[Space]
	[SerializeField]
	private TextMeshProUGUI rankText;

	[SerializeField]
	private DownloadImage rankPlayerIcon;

	[SerializeField]
	private GameObject rankPlayerNotification;

	[SerializeField]
	private CardShard cardShard;

	private IFeaturePlayer _featurePlayer;

	private IFeatureResources _featureResources;

	private IFeatureTimer _featureTimer;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureAlerts _featureAlerts;

	private IFeatureSubscribe _featureSubscribe;

	private DataFeatureResources _dataFeatureResources;

	private IDataPlayer _playerData;

	private IConfig _config;

	private IConfigCard _configCardShard;

	private const string MaterialsLocKey = "Info.Inventory.Materials.";

	private const string LabelLocKey = "Label";

	private bool isInit;

	public Transform GetGemsTransform => null;

	public Transform GetCoinsTransform => null;

	public Transform GetStaminaTransform => null;

	public Transform GetStaminaArenaTransform => null;

	public Transform GetAdTicketTransform => null;

	public Transform GetEssenceTransform => null;

	public Transform ClassPointTransform => null;

	public Transform CardLevelPointTransform => null;

	public Transform GetFoodR3Transform => null;

	public Transform GetFoodR4Transform => null;

	public Transform GetFoodR5Transform => null;

	public void Setup(params TopBarItem[] itemsType)
	{
	}

	public void SetupResources(params ConfigEnums.ResourceType[] resourceTypes)
	{
	}

	public void SetupSoftCurrency(params string[] softCurrency)
	{
	}

	[IteratorStateMachine(typeof(_003CSelectInactiveTopBarItem_003Ed__59))]
	private IEnumerable<UniversalTopBarItem> SelectInactiveTopBarItem(int count)
	{
		return null;
	}

	public void ResetElement()
	{
	}

	public bool IsItemVisible(TopBarItem type)
	{
		return false;
	}

	public void SetCardShard(IConfigCard configCard)
	{
	}

	private void Init()
	{
	}

	private void SetPlayerAvatar(int index)
	{
	}

	private void SetPlayerRank(int rank)
	{
	}

	private void SetPlayerNotification()
	{
	}

	private void ShowItems(params TopBarItem[] itemsType)
	{
	}

	private void HideAllItems(IEnumerable<BaseElement> itemCollection)
	{
	}

	private void UpdateValues()
	{
	}

	private void OnFragmentSummon(IConfigCard card)
	{
	}

	private string GetValueByType(TopBarItem type)
	{
		return null;
	}

	public void OnRankInfoClick()
	{
	}

	public void OnStaminaInfoClick()
	{
	}

	public void OnStaminaArenaInfoClick()
	{
	}

	public void OnItemInfoClick(TopPanelBarItem topPanelBarItem)
	{
	}

	public void OnCoinInfoClick()
	{
	}

	public void OnGemInfoClick()
	{
	}

	public void OnGemNoBTNInfoClick()
	{
	}

	public void OnArenaBronzeMedalBTNInfoClick()
	{
	}

	public void OnArenaSilverMedalBTNInfoClick()
	{
	}

	public void OnArenaGoldMedalBTNInfoClick()
	{
	}

	public void OnAdSkipTicketsBarClick()
	{
	}

	public void OnGuildCoinBarClick()
	{
	}

	public void OnGuildBossEnergyBarClick()
	{
	}

	public void OnGuildWarEnergyBarClick()
	{
	}

	public void OnShopButtonClick()
	{
	}

	public void OnCardShardButtonClick()
	{
	}

	public void OnGodsXPButtonClick()
	{
	}

	public void OnAltarsXPButtonClick()
	{
	}

	public void OnGodsSummonChipButtonClick()
	{
	}

	public void OnCardLevelPointButtonClick()
	{
	}

	public void OnStarDustButtonClick()
	{
	}

	public void OnDungeonsAllEnergyButtonClick()
	{
	}

	public void OnDungeonsFactionEnergyButtonClick()
	{
	}

	public void OnSkipTicketInfoClick()
	{
	}

	private void OpenInfo(string labelKey, string textKey, RectTransform position)
	{
	}

	private void OpenInfoWithTimer(string labelKey, string textKey, string timerKey, ConfigEnums.ResourceType resourceType, Func<TimeSpan> timeFunc, RectTransform position)
	{
	}
}
