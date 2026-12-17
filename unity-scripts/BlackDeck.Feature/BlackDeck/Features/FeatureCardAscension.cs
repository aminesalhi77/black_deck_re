using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureCardAscension : BaseFeatureCardUpgrade, IFeatureCardAscension, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCardAscension_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard targetCard;

		private UniTask<CardAscensionRequest>.Awaiter _003C_003Eu__1;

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
	private Action<IDataEventCardAscension> m_OnCardAscension;

	[CompilerGenerated]
	private Action<ConfigEnums.ResourceType, int> m_OnMixSouls;

	private static List<ConfigEnums.ResourceType> ascensionResourceTypes;

	private DataFeatureCardCollection _dataFeatureCardCollection;

	public event Action<IDataEventCardAscension> OnCardAscension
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

	public event Action<ConfigEnums.ResourceType, int> OnMixSouls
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

	private void InvokeOnCardAscension(IEventBase eventBase)
	{
	}

	private void InvokeOnMixSouls(IEventBase eventBase)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	[AsyncStateMachine(typeof(_003CCardAscension_003Ed__12))]
	public UniTask CardAscension(IDeckCard targetCard)
	{
		return default;
	}

	public IReadOnlyList<IResourcePrice> GetAscensionPrice(IDeckCard card)
	{
		return null;
	}

	public bool CheckAscensionPrice(IDeckCard card)
	{
		return false;
	}

	public IReadOnlyList<IResourceItem> GetAllAscensionResourceTypes()
	{
		return null;
	}

	public bool TryGetSoulPrevTier(ConfigEnums.ResourceType soul, out ConfigEnums.ResourceType outValue)
	{
		outValue = default;
		return false;
	}

	public bool TryGetSoulNextTier(ConfigEnums.ResourceType soul, out ConfigEnums.ResourceType outValue)
	{
		outValue = default;
		return false;
	}

	private int GetSoulMixSacrificeCount(int amount = 1)
	{
		return 0;
	}

	private ConfigEnums.ResourceType GetSoulMixPriceResourceType()
	{
		return ConfigEnums.ResourceType.Experience;
	}

	public int GetSoulMixPrice(ConfigEnums.ResourceType targetSoul, int amount)
	{
		return 0;
	}

	public bool CheckSoulMixPrice(ConfigEnums.ResourceType targetSoul, int amount)
	{
		return false;
	}

	public bool CheckSoulMixResources(ConfigEnums.ResourceType targetSoul, int amount)
	{
		return false;
	}

	public UniTask MixSouls(ConfigEnums.ResourceType targetSoul, int amount)
	{
		return default;
	}
}
