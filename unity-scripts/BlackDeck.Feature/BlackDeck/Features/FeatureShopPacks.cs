using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureShopPacks : FeatureBase, IFeatureShopPacks, IFeature
{
	[CompilerGenerated]
	private sealed class _003CMultiplyLoot_003Ed__52 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IDataModelItem _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IReadOnlyList<IDataModelItem> loot;

		public IReadOnlyList<IDataModelItem> _003C_003E3__loot;

		private int factor;

		public int _003C_003E3__factor;

		private IEnumerator<IDataModelItem> _003C_003E7__wrap1;

		private IDataModelItem _003CdataModelItem_003E5__3;

		private DataModelItem _003Cduplicate_003E5__4;

		private int _003Ci_003E5__5;

		IDataModelItem IEnumerator<IDataModelItem>.Current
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
		public _003CMultiplyLoot_003Ed__52(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IDataModelItem> IEnumerable<IDataModelItem>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnPurchaseButtonClick_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public Action onComplete;

		public FeatureShopPacks _003C_003E4__this;

		public string id;

		public bool isAdReward;

		public CancellationToken token;

		private PurchaseShopRewardRequest _003Crequest_003E5__2;

		private UniTask<PurchaseShopRewardRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003COnPurchaseButtonClick_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public FeatureShopPacks _003C_003E4__this;

		public string id;

		public int amount;

		public CancellationToken token;

		private PurchaseShopRewardRequest _003Crequest_003E5__2;

		private UniTask<PurchaseShopRewardRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003COnPurchaseButtonClick_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action onComplete;

		public FeatureShopPacks _003C_003E4__this;

		public string id;

		public CancellationToken token;

		private UniTask<PurchaseShopRewardRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CPurchaseIapPack_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureShopPacks _003C_003E4__this;

		public string packId;

		public CancellationToken token;

		private UniTask<PurchaseResult>.Awaiter _003C_003Eu__1;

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
	private Action<string> m_OnPackPurchase;

	[CompilerGenerated]
	private Action<ConfigEnums.ShopTabs> m_OnTabChanged;

	private IFeaturePackage _featurePackage;

	private IFeatureIAP _featureIAP;

	private DataFeatureResources _dataFeatureResources;

	public event Action<string> OnPackPurchase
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

	public event Action<ConfigEnums.ShopTabs> OnTabChanged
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

	private void InvokeOnPackPurchase(IEventBase eventBase)
	{
	}

	public Dictionary<ConfigEnums.ShopTabs, Dictionary<string, List<IConfigShopPack>>> GetPacksInfoTabs(string? shopId = null)
	{
		return null;
	}

	public void TabChanged(string shopId, ConfigEnums.ShopTabs tabs)
	{
	}

	public bool IsConfirmPurchaseWindow(string packId)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CPurchaseIapPack_003Ed__15))]
	public UniTask<bool> PurchaseIapPack(string packId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnPurchaseButtonClick_003Ed__16))]
	public UniTask<IReadOnlyList<IDataModelItem>> OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, bool isAdReward = false)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnPurchaseButtonClick_003Ed__17))]
	public UniTask<IReadOnlyList<IDataModelItem>> OnPurchaseButtonClick(string id, int amount, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnPurchaseButtonClick_003Ed__18))]
	public UniTask OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, string source)
	{
		return default;
	}

	public bool IsContainsCardSkinItem(string shopId, IConfigCardSkin cardSkin)
	{
		return false;
	}

	public bool IsCanShow(string id)
	{
		return false;
	}

	public bool IsLocked(string id)
	{
		return false;
	}

	public bool IsStock(string id)
	{
		return false;
	}

	public bool IsFull(string id)
	{
		return false;
	}

	public int GetDiscount(string id)
	{
		return 0;
	}

	public bool IsHasResourceToBuy(string id, int amount = 1)
	{
		return false;
	}

	public bool HasTagImage(string id)
	{
		return false;
	}

	public bool HasIcon(string id)
	{
		return false;
	}

	public string GetTagImageName(string id)
	{
		return null;
	}

	public bool HasPackageIcon(string id)
	{
		return false;
	}

	public string GetPacksImageName(string id, bool packInfo = false)
	{
		return null;
	}

	public string GetPacksDescription(string id)
	{
		return null;
	}

	public string GetLocalizedNameCategory(string category)
	{
		return null;
	}

	public Color GetBackColor(string id)
	{
		return default;
	}

	public string GetLocalizeLabel(string id)
	{
		return null;
	}

	public string GetLocalizeSubtitle(string id)
	{
		return null;
	}

	public string GetPrice(string id, int count = 1)
	{
		return null;
	}

	public int GetResourcePrice(string id)
	{
		return 0;
	}

	public IReadOnlyList<IDataModelItem> GetLoot(string id, int amount = 1)
	{
		return null;
	}

	public IGameItemGroup GetGameItemGroup(string id)
	{
		return null;
	}

	public TimeSpan GetCooldownTimer(string id)
	{
		return default;
	}

	public bool IsShowLootText(string id)
	{
		return false;
	}

	public string GetLootText(string id)
	{
		return null;
	}

	public bool IsNeedShowRefreshText(string id)
	{
		return false;
	}

	public string GetRefreshText(string id, IDataModelShopPack modelShopPack)
	{
		return null;
	}

	public int GetAllCountAlerts()
	{
		return 0;
	}

	public int GetCountAlerts(ConfigEnums.ShopTabs tab)
	{
		return 0;
	}

	public bool IsHasFreeTab(ConfigEnums.ShopTabs tab)
	{
		return false;
	}

	public bool IsHaseFree(string id)
	{
		return false;
	}

	public ShopPackState GetState(string packId)
	{
		return ShopPackState.Available;
	}

	private IReadOnlyList<IDataModelItem> GetLoot(IConfigShopPack packageConfig)
	{
		return null;
	}

	private IReadOnlyList<IDataModelItem> SubscriptionBoostLoot(IReadOnlyList<IDataModelItem> loot)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMultiplyLoot_003Ed__52))]
	private IEnumerable<IDataModelItem> MultiplyLoot(IReadOnlyList<IDataModelItem> loot, int factor)
	{
		return null;
	}
}
