using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class MailWindow : BaseWindow, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnClaimAllTapAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public MailWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	private TopPanel topPanel;

	[SerializeField]
	private Transform lettersRoot;

	[SerializeField]
	private SwapStateButton claimAllButton;

	[SerializeField]
	private SwapStateButton deleteAllButton;

	[SerializeField]
	private GameObject emptyState;

	private IFeatureMail _featureMail;

	private IFeatureApplication _featureApplication;

	private IFeatureLiveOps _featureLiveOps;

	private IReadOnlyList<IDataModelLetter> _letters;

	private readonly List<LetterPanel> _panels;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void AfterClose()
	{
	}

	public void OnClaimAllTap()
	{
	}

	[AsyncStateMachine(typeof(_003COnClaimAllTapAsync_003Ed__19))]
	private UniTaskVoid OnClaimAllTapAsync(CancellationToken token)
	{
		return default;
	}

	public void OnDeleteAllTap()
	{
	}

	public void OnDiscordTap()
	{
	}

	private void UpdateLetters()
	{
	}

	public void OpenLetter(IDataModelLetter dataLetter)
	{
	}

	private void OnLetterChanged(IDataModelLetter dataLetter)
	{
	}

	private void UpdateButtons()
	{
	}
}
