using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class MainMenuOffersList : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayAnimationRandom_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public MainMenuOfferItem item;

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

	[SerializeField]
	private Transform itemsRoot;

	[Space]
	[SerializeField]
	private LeftMenuPanel dropDownMenuLogic;

	[SerializeField]
	private GameObject dropDownMenu;

	private IFeatureOffers _featureOffers;

	private IFeatureTutorial _featureTutorial;

	private readonly Dictionary<string, MainMenuOfferItem> _created;

	private List<string> _offers;

	private DataTypes.OfferDisplayArea _place;

	public override void OnCreate()
	{
	}

	public void Setup(DataTypes.OfferDisplayArea place)
	{
	}

	public override void ResetElement()
	{
	}

	private void Add(IDataOfferActive progress)
	{
	}

	[AsyncStateMachine(typeof(_003CPlayAnimationRandom_003Ed__12))]
	private UniTask PlayAnimationRandom(MainMenuOfferItem item, CancellationToken token)
	{
		return default;
	}

	private void UpdateActiveOffers()
	{
	}

	private void OnTutorialStageStart(IFeatureTutorialStage stage)
	{
	}
}
