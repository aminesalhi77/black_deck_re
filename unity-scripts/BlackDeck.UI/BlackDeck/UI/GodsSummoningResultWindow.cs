using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsSummoningResultWindow : BaseWindowWithData<GodsSummoningResultWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnSummon_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GodsSummoningResultWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask<IReadOnlyList<ISummonItem>>.Awaiter _003C_003Eu__1;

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
	private struct _003CSetupAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GodsSummoningResultWindow _003C_003E4__this;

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
	private DownloadImage backgroundImage;

	[Header("Controller")]
	[SerializeField]
	private RectTransform scrollContentRect;

	[SerializeField]
	private EffectScroll scrollRect;

	[SerializeField]
	[Space]
	private SummonButton summonButton;

	private readonly List<GodsSummonCardUI> _summonCards;

	private IFeatureGodsSummon _featureGodsSummon;

	private IFeatureTutorial _featureTutorial;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void Setup(IReadOnlyList<ISummonItem> summonItems)
	{
	}

	private void SetupSummonButton()
	{
	}

	public void SummonClick()
	{
	}

	[AsyncStateMachine(typeof(_003COnSummon_003Ed__15))]
	private UniTask OnSummon(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__16))]
	private UniTask SetupAsync(CancellationToken token)
	{
		return default;
	}
}
