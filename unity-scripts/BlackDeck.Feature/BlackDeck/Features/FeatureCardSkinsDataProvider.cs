using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public sealed class FeatureCardSkinsDataProvider : IFeatureCardSkinsDataProvider
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAltUpgradeCardSkin_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IDeckCard deckCard;

		public string skinId;

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> price;

		public FeatureCardSkinsDataProvider _003C_003E4__this;

		public CancellationToken token;

		private DataRequestUpgradeCardSkin _003Crequest_003E5__2;

		private UniTask<DataRequestUpgradeCardSkin>.Awaiter _003C_003Eu__1;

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
	private struct _003CAssignCardSkin_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard deckCard;

		public string skinId;

		public FeatureCardSkinsDataProvider _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestAssignCardSkin>.Awaiter _003C_003Eu__1;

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
	private struct _003CResetCardSkin_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard deckCard;

		public string skinId;

		public int price;

		public ConfigEnums.ResourceType priceResource;

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> returnResources;

		public FeatureCardSkinsDataProvider _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestResetCardSkin>.Awaiter _003C_003Eu__1;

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
	private struct _003CSelectCardSkin_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard deckCard;

		public string skinId;

		public FeatureCardSkinsDataProvider _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestSelectCardSkin>.Awaiter _003C_003Eu__1;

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
	private struct _003CSelectDefaultCardSkin_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard deckCard;

		public FeatureCardSkinsDataProvider _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestSelectCardSkin>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpgradeCardSkin_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ConfigEnums.ResourceType resourceType;

		public int price;

		public IDeckCard deckCard;

		public string skinId;

		public FeatureCardSkinsDataProvider _003C_003E4__this;

		public CancellationToken token;

		private DataRequestUpgradeCardSkin _003Crequest_003E5__2;

		private UniTask<DataRequestUpgradeCardSkin>.Awaiter _003C_003Eu__1;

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

	private readonly IData _data;

	private readonly IFeatureCardSkinsConfigProvider _configProvider;

	public FeatureCardSkinsDataProvider(IData data, IFeatureCardSkinsConfigProvider configProvider)
	{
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

	public IReadOnlyList<IDataModelCardSkin> GetCardAttachedSkins(string cardId)
	{
		return null;
	}

	public bool HasResource(int price, ConfigEnums.ResourceType resourceType)
	{
		return false;
	}

	public int GetResourceCount(ConfigEnums.ResourceType resourceType)
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CAssignCardSkin_003Ed__10))]
	public UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSelectCardSkin_003Ed__11))]
	public UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSelectDefaultCardSkin_003Ed__12))]
	public UniTask SelectDefaultCardSkin(IDeckCard deckCard, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpgradeCardSkin_003Ed__13))]
	public UniTask<bool> UpgradeCardSkin(IDeckCard deckCard, string skinId, int price, ConfigEnums.ResourceType resourceType, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CAltUpgradeCardSkin_003Ed__14))]
	public UniTask<bool> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, IReadOnlyDictionary<ConfigEnums.ResourceType, int> price, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CResetCardSkin_003Ed__15))]
	public UniTask ResetCardSkin(IDeckCard deckCard, string skinId, int price, ConfigEnums.ResourceType priceResource, IReadOnlyDictionary<ConfigEnums.ResourceType, int> returnResources, CancellationToken token)
	{
		return default;
	}
}
