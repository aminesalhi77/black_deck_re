using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public abstract class BaseGuildListWindow : BaseWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateGuildsAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public BaseGuildListWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask<(bool resetOpen, bool resetLangTag)>.Awaiter _003C_003Eu__1;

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
	private TMP_InputField nameInput;

	[SerializeField]
	private FilterStateButton filterStateButton;

	[SerializeField]
	protected GuildFilterPopUp filterPopUp;

	[SerializeField]
	private GameObject filterEnabledState;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	protected GuildsLoadingDynamicScroll guildsLoadingDynamicScroll;

	[Space]
	[SerializeField]
	private GameObject activeSearchButtonState;

	[SerializeField]
	private GameObject inactiveSearchButtonState;

	[SerializeField]
	private TMP_Text minCharactersText;

	protected IFeatureGuilds FeatureGuilds;

	protected IFeatureAlerts FeatureAlerts;

	protected IFeaturePlayer FeaturePlayer;

	public bool IsUseFilters { get; private set; }

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnInputChanged()
	{
	}

	public void OnSearchTap()
	{
	}

	public void OnGuildFeaturesInfoTap()
	{
	}

	public void OnFilterButtonTap()
	{
	}

	private void OnFilterChanged(GuildFilterPopUp.FilterGuildType type, string language)
	{
	}

	private void OnFilterButtonRefresh()
	{
	}

	private void UpdateGuilds()
	{
	}

	private void OnGuildsChanged()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateGuildsAsync_003Ed__27))]
	private UniTaskVoid UpdateGuildsAsync(CancellationToken token)
	{
		return default;
	}

	private List<GuildPanelDynamic> GetSearchGuilds()
	{
		return null;
	}

	private void OnLoadingStart(bool isNext)
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private char OnGuildNameValidate(string input, int charIndex, char addedChar)
	{
		return '\0';
	}
}
