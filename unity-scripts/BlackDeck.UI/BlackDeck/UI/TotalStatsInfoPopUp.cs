using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TotalStatsInfoPopUp : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheckScroll_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public EffectScroll scroll;

		public TotalStatsInfoPopUp _003C_003E4__this;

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

	[Space]
	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	[Space]
	private RectTransform contentPanelRect;

	[SerializeField]
	private EffectScroll statsPanelScroll;

	[SerializeField]
	private EffectScroll infoPanelScroll;

	[Space]
	[SerializeField]
	private TotalStatPanel titlePanel;

	[SerializeField]
	private TotalStatPanel baseStatPanel;

	[SerializeField]
	private TotalStatPanel artifactsStatPanel;

	[SerializeField]
	private TotalStatPanel townHallStatPanel;

	[SerializeField]
	private TotalStatPanel foilStatPanel;

	[SerializeField]
	private TotalStatPanel arenaStatPanel;

	[SerializeField]
	private TotalStatPanel traitsStatPanel;

	[SerializeField]
	private TotalStatPanel skinsStatPanel;

	[SerializeField]
	private TotalStatPanel totalStatPanel;

	[Space]
	[SerializeField]
	private Image lineImage;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardInfo _featureCardInfo;

	private IFeatureCardSkins _featureCardSkins;

	private IDeckCard _deckCard;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard)
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetupTraits()
	{
	}

	private void SetupSkins()
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	[AsyncStateMachine(typeof(_003CCheckScroll_003Ed__26))]
	private UniTask CheckScroll(EffectScroll scroll, CancellationToken token)
	{
		return default;
	}

	private void ResetScroll(EffectScroll scroll)
	{
	}

	private void OnCardDestroyed(string id)
	{
	}
}
