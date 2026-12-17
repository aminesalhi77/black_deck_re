using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SkillInfoPopUp : InfoPopUp
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public SkillInfoPopUp _003C_003E4__this;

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
	private DownloadImage iconImage;

	[SerializeField]
	protected TMP_Text buffsText;

	[SerializeField]
	protected TMP_Text buffsScrollText;

	[SerializeField]
	private GameObject buffsState;

	[SerializeField]
	private GameObject buffsScrollState;

	[SerializeField]
	private EffectScroll buffsScroll;

	[SerializeField]
	private InfoTransformationCardPanel transformationCard;

	[SerializeField]
	private OpenTextInfo openTextInfo;

	[SerializeField]
	private RectTransform buffsTextRect;

	[SerializeField]
	private RectTransform buffsScrollTextRect;

	[SerializeField]
	private string levelInfoString;

	[SerializeField]
	private string activeInfoLevelString;

	[SerializeField]
	private string passiveInfoLevelString;

	[SerializeField]
	private string updateInfoLevelString;

	[SerializeField]
	private int buffsScrollMinHeight;

	[Space]
	[SerializeField]
	private GameObject skillRarityPanel;

	[SerializeField]
	private RarityLabelPanel rarityLabelPanel;

	[SerializeField]
	[Space]
	private CardClassSkillPanel cardClassSkillPanel;

	private IFeatureCardInfo _featureCardInfo;

	private IFeatureCardCollection _featureCardCollection;

	private IDeckCard _deckCard;

	private IConfigCard _transformCardConfig;

	private float _infoTextDefaultRightMargin;

	private readonly Vector3[] _corners;

	private bool _isScroll;

	private int _scrollCount;

	private int _scrollIndex;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, IConfigAbilityBase skillData, ConfigEnums.AbilitySlot slotType, int level, int levelUp, bool isOneLevel, bool isLocked, bool isForceFirstLevelUpdate, RectTransform rect)
	{
	}

	protected override void ResetWindow()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__30))]
	private UniTask SetupAsync(CancellationToken token)
	{
		return default;
	}

	private Vector2 GetPosition(RectTransform target, float paddingTop, float paddingBottom, int index, int count)
	{
		return default;
	}

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}

	private void SetupTransformCard(IConfigAbilityBase configAbility)
	{
	}

	private void OnCardDestroyed(string id)
	{
	}

	private void SetInfoTextRightMargin(float value)
	{
	}

	private void ShowTransformCardInfo()
	{
	}

	private void AppendGodStarCounter(StringBuilder stringBuilder, int rank, int index)
	{
	}
}
