using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ArtifactInfo : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public ArtifactInfo _003C_003E4__this;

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

	[CompilerGenerated]
	private static Action<ArtifactInfo> m_OnClose;

	[SerializeField]
	private GameObject closeButtonState;

	[SerializeField]
	private TMP_Text setNameText;

	[SerializeField]
	private DownloadImage setIcon;

	[SerializeField]
	private ArtifactCard artifactCard;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private StatPanel mainStatPanel;

	[SerializeField]
	private StatBlock[] stats;

	[SerializeField]
	private TMP_Text setDescriptionText;

	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	private CanvasGroup equipState;

	[SerializeField]
	private CanvasGroup unEquipState;

	[SerializeField]
	private GameObject setBonusTextState;

	[SerializeField]
	private GameObject actionState;

	[SerializeField]
	private GameObject equippedState;

	[SerializeField]
	private GameObject equipNormalState;

	[SerializeField]
	private GameObject equipDisabledState;

	[SerializeField]
	private GameObject upgradeNormalState;

	[SerializeField]
	private GameObject upgradeDisabledState;

	[SerializeField]
	private RectTransform equipTransform;

	[SerializeField]
	private RectTransform upgradeTransform;

	[SerializeField]
	private Image backGroundImage;

	[SerializeField]
	private Image gradientImage;

	[SerializeField]
	private RectTransform contentRectTransform;

	[SerializeField]
	private GameObject titleBadState;

	[SerializeField]
	private GameObject infoState;

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private string attributeValueString;

	[SerializeField]
	private string setTitleString;

	[SerializeField]
	private string factionTitleString;

	[SerializeField]
	private string goodAttributeFormatString;

	[SerializeField]
	private string badAttributeFormatString;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IDeckCard _deckCard;

	private IDataModelEquipment _dataEquipment;

	private IDataModelEquipment _comparisonEquipment;

	private bool _isSellMode;

	private bool _isActionState;

	private bool _isSetBonus;

	private string _namePart;

	private string _setDescriptionString;

	private UniTask _equip;

	public IDataModelEquipment DataEquipment => null;

	public RectTransform ContentRectTransform => null;

	public TMP_Text SetDescriptionText => null;

	public EffectScroll Scroll => null;

	public static event Action<ArtifactInfo> OnClose
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelEquipment dataEquipment, IDeckCard deckCard = null, IDataModelEquipment comparisonEquipment = null, bool isEquip = false, bool isSellMode = false, bool isSupportScroll = true)
	{
	}

	public override void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__55))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	public void UpdateInfo()
	{
	}

	public void SetComparisonEquipment(IDataModelEquipment comparisonEquipment)
	{
	}

	public void OnCloseTap()
	{
	}

	public void OnUpgradeTap()
	{
	}

	public void OnEquipTap()
	{
	}

	public void OnUnEquipTap()
	{
	}

	public void OnUpgradeDisabledTap()
	{
	}

	public void OnEquipDisabledTap()
	{
	}

	private void Equip()
	{
	}

	private void UpdateButtons()
	{
	}

	private void UpdateAttributes()
	{
	}

	private void SetAttribute(StatPanel panel, IDataModelEquipmentAttribute attribute, IDataModelEquipmentAttribute comparisonAttribute, bool isVisible)
	{
	}

	private void SetAttribute(StatBlock stat, IDataModelEquipmentAttribute attribute, IDataModelEquipmentAttribute comparisonAttribute, bool isVisible)
	{
	}

	private bool IsBadAttribute(IDataModelEquipmentAttribute attribute)
	{
		return false;
	}

	private IDataModelEquipmentAttribute FindComparisonAttribute(IDataModelEquipmentAttribute attribute)
	{
		return null;
	}

	private void SetInfoText()
	{
	}
}
