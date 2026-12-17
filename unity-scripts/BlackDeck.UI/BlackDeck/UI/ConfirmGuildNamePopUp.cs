using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ConfirmGuildNamePopUp : BaseWindowWithData<ConfirmGuildNameWindowData>, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSaveNameAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ConfirmGuildNamePopUp _003C_003E4__this;

		public CancellationToken token;

		private string _003CvalidatedName_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestChangeGuildName>.Awaiter _003C_003Eu__2;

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
	private TMP_Text confirmButtonText;

	[SerializeField]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private InputPanel nameInputPanel;

	[SerializeField]
	private TMP_Text nameMinCharactersText;

	[SerializeField]
	private GameObject nameCharactersLeftState;

	[SerializeField]
	private GameObject confirmButtonActiveState;

	[SerializeField]
	private GameObject confirmButtonDisabledState;

	private const string CONFIRM_FORMAT = "{0} <sprite name=Gem> {1}";

	private IFeatureGuilds _featureGuilds;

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

	public override void OnBack()
	{
	}

	public void OnCancelClicked()
	{
	}

	public void OnConfirmClicked()
	{
	}

	[AsyncStateMachine(typeof(_003CSaveNameAsync_003Ed__17))]
	private UniTaskVoid SaveNameAsync(CancellationToken token)
	{
		return default;
	}

	private void OnNameInputChanged()
	{
	}

	private char OnGuildNameValidate(string input, int charIndex, char addedChar)
	{
		return '\0';
	}
}
