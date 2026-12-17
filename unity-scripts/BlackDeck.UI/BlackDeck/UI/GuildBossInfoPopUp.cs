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

public class GuildBossInfoPopUp : BaseWindowWithData<GuildBossInfoWindowData>, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildBossInfoPopUp _003C_003E4__this;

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

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private GuildBossDifficulty guildBossDifficulty;

	[SerializeField]
	private FractionIcon fractionIcon;

	[SerializeField]
	private GuildBossInfo guildBossInfo;

	[SerializeField]
	private Transform skillRoot;

	[SerializeField]
	private EffectScroll scroll;

	private IFeatureCardCollection _featureCardCollection;

	private IConfigGuildBoss _bossConfig;

	private IConfigGuildBossDifficulty _bossDifficultConfig;

	private IDeckCard _deckCard;

	private readonly List<SkillPanel> _skillPanels;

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

	public void OnCardInfoTap()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__18))]
	private UniTask SetupAsync(CancellationToken token)
	{
		return default;
	}
}
