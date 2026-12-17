using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ItemSlot : BaseElement
{
	[Serializable]
	public class LockSlotTextFormat
	{
		public ConfigEnums.LockSlotType type;

		public string formatString;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartAnimationEmptyAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public ItemSlot _003C_003E4__this;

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
	private static Action<ItemSlot> m_OnItemTap;

	[CompilerGenerated]
	private static Action<ItemSlot, bool> m_OnEmptyTap;

	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	private GameObject emptyNormalState;

	[SerializeField]
	private GameObject emptyPressedState;

	[SerializeField]
	private GameObject lockState;

	[SerializeField]
	private GameObject addState;

	[SerializeField]
	private GameObject selectState;

	[SerializeField]
	private ArtifactCard artifactCard;

	[SerializeField]
	private TMP_Text lockText;

	[SerializeField]
	private LockSlotTextFormat[] lockSlotFormats;

	[SerializeField]
	private GameObject animationAutoEquipmentState;

	[SerializeField]
	private RectTransform animationAutoEquipmentRect;

	[SerializeField]
	private CanvasGroup animationAutoEquipmentCanvasGroup;

	[SerializeField]
	private Mask animationEmptyMask;

	[SerializeField]
	private GameObject animationEmptyState1;

	[SerializeField]
	private GameObject animationEmptyState2;

	[SerializeField]
	private RectTransform animationEmptyHighlight1;

	[SerializeField]
	private RectTransform animationEmptyHighlight2;

	[SerializeField]
	private Transform animationEmptyFakePosition;

	[SerializeField]
	private GameObject animationSetState;

	[SerializeField]
	private CanvasGroup animationSetCanvasGroup;

	[SerializeField]
	private Transform animationSetRect;

	[SerializeField]
	private DownloadImage animationSetIcon;

	private const float AnimationAutoEquipmentDuration = 0.75f;

	private const float AnimationEmptyDuration = 1f;

	private const float AnimationEmptyDelay = 5f;

	private const float AnimationSetFadeDuration = 0.2f;

	public const float AnimationSetArtifactScaleDuration = 0.3f;

	private const float AnimationSetPhase2Duration = 0.6f;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IDataModelEquipment _dataEquipment;

	private bool _isEmptyPressedState;

	private Tween animationAutoEquipmentTween1;

	private Tween animationAutoEquipmentTween2;

	private bool _isAnimationEmptyState;

	private bool _isStartAnimationEmptyState;

	private Transform _animationEmptyStart;

	private Transform _animationEmptyEnd;

	private Tween animationEmptyTween1;

	private Tween animationEmptyTween2;

	private Sequence animationEmptySequence;

	private Tween animationSetTween1;

	private Tween animationSetTween2;

	private EquipmentSlot _lockSlotType;

	private EquipmentSlot _slotType;

	public IDataModelEquipment DataEquipment => null;

	public EquipmentSlot SlotType => EquipmentSlot.None;

	public static event Action<ItemSlot> OnItemTap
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

	public static event Action<ItemSlot, bool> OnEmptyTap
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

	public void Setup(IDataModelEquipment dataEquipment, IConfigEquipmentLockSlot lockSlot, bool isEmptyTapped, EquipmentSlot slot)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetSelectState(bool isSelectState)
	{
	}

	public void SetEmptyPressedState(bool isEmptyPressedState)
	{
	}

	public void StartAnimationAutoEquipment()
	{
	}

	public void StartAnimationEmpty(Transform start, Transform end)
	{
	}

	public void StartAnimationSet(string setId)
	{
	}

	public void OnItemClick()
	{
	}

	public void OnLockItemClick()
	{
	}

	public void OnEmptyClick()
	{
	}

	private void ResetAutoEquipmentAnimation()
	{
	}

	[AsyncStateMachine(typeof(_003CStartAnimationEmptyAsync_003Ed__67))]
	private UniTaskVoid StartAnimationEmptyAsync(CancellationToken token)
	{
		return default;
	}

	private void DelayProcessAnimationEmpty()
	{
	}

	private void ProcessAnimationEmpty()
	{
	}

	private void ResetAnimationEmpty()
	{
	}

	private void Process1AnimationSet()
	{
	}

	private void Process2AnimationSet()
	{
	}

	private void ResetAnimationSet()
	{
	}
}
