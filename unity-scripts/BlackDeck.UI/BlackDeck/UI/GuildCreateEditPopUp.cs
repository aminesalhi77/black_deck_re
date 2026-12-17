using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildCreateEditPopUp : BaseWindowWithData<GuildInfoWindowData>, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCreateGuildAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public GuildCreateEditPopUp _003C_003E4__this;

		private UniTask<(NetworkGuildInfo, GuildJoinType)>.Awaiter _003C_003Eu__1;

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
	private struct _003CSaveAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public GuildCreateEditPopUp _003C_003E4__this;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestGuildChatSetGuildLastEditTicks>.Awaiter _003C_003Eu__2;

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
	private TMP_Text titleText;

	[SerializeField]
	private InputPanel nameInput;

	[SerializeField]
	private TMP_Text nameMinCharactersText;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private InputPanel descriptionInput;

	[SerializeField]
	private GuildIcon icon;

	[SerializeField]
	private IconElementSelector iconBackSelector;

	[SerializeField]
	private IconElementSelector iconFrontSelector;

	[SerializeField]
	private TabsPanel typeTabs;

	[SerializeField]
	private TMP_Text rankText;

	[SerializeField]
	private SwapStateButton prevRankButton;

	[SerializeField]
	private SwapStateButton nextRankButton;

	[SerializeField]
	private TMP_Text languageText;

	[SerializeField]
	private TMP_Text createText;

	[SerializeField]
	private GameObject nameInputState;

	[SerializeField]
	private GameObject nameStaticState;

	[SerializeField]
	private GameObject nameCharactersLeftState;

	[SerializeField]
	private GameObject createState;

	[SerializeField]
	private GameObject saveState;

	[SerializeField]
	private RectTransform saveButtonRect;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private IFeatureRank _featureRank;

	private NetworkGuildInfo _guildInfo;

	private int _rank;

	private int _minRank;

	private int _maxRank;

	private string _language;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	private new bool IsCreate => false;

	public override bool IsDataCanBeNull => false;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnCreateTap()
	{
	}

	public void OnSaveTap()
	{
	}

	public void OnPrevRankTap()
	{
	}

	public void OnNextRankTap()
	{
	}

	public void OnLanguageTap()
	{
	}

	public void OnEditNameTap()
	{
	}

	private void OnNameInputChanged()
	{
	}

	private char OnGuildNameValidate(string input, int charIndex, char addedChar)
	{
		return '\0';
	}

	private char OnGuildDescriptionValidate(string input, int charIndex, char addedChar)
	{
		return '\0';
	}

	[AsyncStateMachine(typeof(_003CCreateGuildAsync_003Ed__46))]
	private UniTaskVoid CreateGuildAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSaveAsync_003Ed__47))]
	private UniTaskVoid SaveAsync(CancellationToken token)
	{
		return default;
	}

	private bool IsAnyGuildFieldChanged()
	{
		return false;
	}

	private bool IsGuildInputValid(InputPanel inputPanel, TextInputType inputType)
	{
		return false;
	}

	private void IconRefresh()
	{
	}

	private void RankRefresh()
	{
	}

	private void LanguageRefresh()
	{
	}

	private void OnJoinLeaveGuild()
	{
	}
}
