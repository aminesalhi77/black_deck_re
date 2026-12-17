using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildLevelPopUp : BaseWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildLevelPopUp _003C_003E4__this;

		public int panelIndex;

		public bool isMaxLevel;

		private GuildLevelPanel _003Celement_003E5__2;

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
	[Space]
	private ScrollRect scrollRect;

	[Space]
	[SerializeField]
	private float scrollMoveTime;

	[Space]
	[SerializeField]
	private GameObject expPointerState;

	[SerializeField]
	private RectTransform expPointerRect;

	[SerializeField]
	private TMP_Text expPointerText;

	private readonly List<GuildLevelPanel> _panels;

	private IFeatureGuilds _featureGuilds;

	private const string ExpPointerFormat = "<sprite name=GuildExp> {0}";

	private Vector2 _scrollAnchorPos;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__13))]
	private UniTask SetupAsync(int panelIndex, bool isMaxLevel, CancellationToken token)
	{
		return default;
	}

	public override void Hide(bool animated = true)
	{
	}

	protected override void ResetWindow()
	{
	}

	private void PrepareDynamicControllers(int guildLevel, int guildExp, IOrderedEnumerable<IConfigGuildLevelData> sortedConfigs)
	{
	}
}
