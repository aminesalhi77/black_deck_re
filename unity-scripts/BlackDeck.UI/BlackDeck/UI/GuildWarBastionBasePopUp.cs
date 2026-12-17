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

public class GuildWarBastionBasePopUp : BaseWindowWithData<GuildWarBastionWindowData>, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRefreshBastionAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBastionBasePopUp _003C_003E4__this;

		public CancellationToken token;

		private bool _003CisOpenedSelf_003E5__2;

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
	protected TMP_Text positionText;

	[SerializeField]
	protected BastionPositionIcon bastionPositionIcon;

	[Space]
	[SerializeField]
	protected GuildWarBastionHeaderPanel headerPanel;

	[SerializeField]
	[Space]
	protected EffectScroll scroll;

	[SerializeField]
	protected RectTransform scrollContent;

	protected IFeatureGuildWar FeatureGuildWar;

	protected IFeatureGuilds FeatureGuilds;

	protected IConfigGuildWarMapLocation LocationConfig;

	protected bool IsBastionClosed;

	protected bool IsShowPreloader;

	protected readonly List<GuildWarBastionBasePlayerInfo> PlayerInfos;

	protected readonly string BastionLocKey;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void ResetElement()
	{
	}

	public override void OnBack()
	{
	}

	protected void CheckScroll()
	{
	}

	protected virtual void OnGuildWarsChanged()
	{
	}

	[AsyncStateMachine(typeof(_003CRefreshBastionAsync_003Ed__20))]
	protected UniTask RefreshBastionAsync(CancellationToken token)
	{
		return default;
	}

	protected virtual void RefreshBastion()
	{
	}
}
