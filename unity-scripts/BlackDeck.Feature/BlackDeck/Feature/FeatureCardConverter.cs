using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using BlackDeck.Features;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Feature;

public class FeatureCardConverter : BaseFeatureCardUpgrade, IFeatureCardConverter, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CConvert_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<ICardBase> sacrifices;

		public FeatureCardConverter _003C_003E4__this;

		private UniTask<CardConverterRequest>.Awaiter _003C_003Eu__1;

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
	private Action<IDataEventCardConvert> m_OnCardConvert;

	private DataFeatureCardConverter _dataFeatureCardConverter;

	public event Action<IDataEventCardConvert> OnCardConvert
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

	private void InvokeOnCardConvert(IEventBase eventBase)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public IExpCard GetConverterResourceCard(int amount)
	{
		return null;
	}

	public List<ICardBase> GetAllSacrificeCards()
	{
		return null;
	}

	public ConfigEnums.ResourceType GetConverterResourceType()
	{
		return ConfigEnums.ResourceType.Experience;
	}

	public int GetConvertPrice(IReadOnlyList<ICardBase> sacrificeCards)
	{
		return 0;
	}

	public int GetConvertAmount(IReadOnlyList<ICardBase> sacrificeCards)
	{
		return 0;
	}

	public int GetConvertAmount(ICardBase card)
	{
		return 0;
	}

	public bool CheckConvertPrice(IReadOnlyList<ICardBase> sacrificeCards)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CConvert_003Ed__14))]
	public UniTask Convert(IReadOnlyList<ICardBase> sacrifices)
	{
		return default;
	}

	public int GetFoodConverterAlert()
	{
		return 0;
	}

	public IReadOnlyList<IConfigConverterItem> GetFoodConverterItems()
	{
		return null;
	}
}
