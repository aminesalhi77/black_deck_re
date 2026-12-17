namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ItemSlot : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		[Nullable(0)]
		public IConfigEquipmentLockSlot lockSlot; //Field offset: 0x10

		public <>c__DisplayClass56_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(LockSlotTextFormat l) { }

	}

	[CompilerGenerated]
	private struct <StartAnimationEmptyAsync>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public ItemSlot <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	internal class LockSlotTextFormat
	{
		public LockSlotType type; //Field offset: 0x10
		[Nullable(1)]
		public string formatString; //Field offset: 0x18

		public LockSlotTextFormat() { }

	}

	[CompilerGenerated]
	private static Action<ItemSlot> OnItemTap; //Field offset: 0x0
	private const float AnimationAutoEquipmentDuration = 0.75; //Field offset: 0x0
	private const float AnimationSetFadeDuration = 0.2; //Field offset: 0x0
	public const float AnimationSetArtifactScaleDuration = 0.3; //Field offset: 0x0
	private const float AnimationSetPhase2Duration = 0.6; //Field offset: 0x0
	private const float AnimationEmptyDuration = 1; //Field offset: 0x0
	private const float AnimationEmptyDelay = 5; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<ItemSlot, Boolean> OnEmptyTap; //Field offset: 0x8
	[SerializeField]
	private DefaultButton button; //Field offset: 0x30
	[SerializeField]
	private GameObject normalState; //Field offset: 0x38
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x40
	[SerializeField]
	private GameObject emptyNormalState; //Field offset: 0x48
	[SerializeField]
	private GameObject emptyPressedState; //Field offset: 0x50
	[SerializeField]
	private GameObject lockState; //Field offset: 0x58
	[SerializeField]
	private GameObject addState; //Field offset: 0x60
	[SerializeField]
	private GameObject selectState; //Field offset: 0x68
	[SerializeField]
	private ArtifactCard artifactCard; //Field offset: 0x70
	[SerializeField]
	private TMP_Text lockText; //Field offset: 0x78
	[SerializeField]
	private LockSlotTextFormat[] lockSlotFormats; //Field offset: 0x80
	[SerializeField]
	private GameObject animationAutoEquipmentState; //Field offset: 0x88
	[SerializeField]
	private RectTransform animationAutoEquipmentRect; //Field offset: 0x90
	[SerializeField]
	private CanvasGroup animationAutoEquipmentCanvasGroup; //Field offset: 0x98
	[SerializeField]
	private Mask animationEmptyMask; //Field offset: 0xA0
	[SerializeField]
	private GameObject animationEmptyState1; //Field offset: 0xA8
	[SerializeField]
	private GameObject animationEmptyState2; //Field offset: 0xB0
	[SerializeField]
	private RectTransform animationEmptyHighlight1; //Field offset: 0xB8
	[SerializeField]
	private RectTransform animationEmptyHighlight2; //Field offset: 0xC0
	[SerializeField]
	private Transform animationEmptyFakePosition; //Field offset: 0xC8
	[SerializeField]
	private GameObject animationSetState; //Field offset: 0xD0
	[SerializeField]
	private CanvasGroup animationSetCanvasGroup; //Field offset: 0xD8
	[SerializeField]
	private Transform animationSetRect; //Field offset: 0xE0
	[SerializeField]
	private DownloadImage animationSetIcon; //Field offset: 0xE8
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0xF0
	private IDataModelEquipment _dataEquipment; //Field offset: 0xF8
	private bool _isEmptyPressedState; //Field offset: 0x100
	private Tween animationAutoEquipmentTween1; //Field offset: 0x108
	private Tween animationAutoEquipmentTween2; //Field offset: 0x110
	private bool _isAnimationEmptyState; //Field offset: 0x118
	private bool _isStartAnimationEmptyState; //Field offset: 0x119
	private Transform _animationEmptyStart; //Field offset: 0x120
	private Transform _animationEmptyEnd; //Field offset: 0x128
	private Tween animationEmptyTween1; //Field offset: 0x130
	private Tween animationEmptyTween2; //Field offset: 0x138
	private Sequence animationEmptySequence; //Field offset: 0x140
	private Tween animationSetTween1; //Field offset: 0x148
	private Tween animationSetTween2; //Field offset: 0x150
	private EquipmentSlot _lockSlotType; //Field offset: 0x158
	private EquipmentSlot _slotType; //Field offset: 0x15C

	public static event Action<ItemSlot, Boolean> OnEmptyTap
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public static event Action<ItemSlot> OnItemTap
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public IDataModelEquipment DataEquipment
	{
		 get { } //Length: 8
	}

	public EquipmentSlot SlotType
	{
		 get { } //Length: 8
	}

	public ItemSlot() { }

	[CompilerGenerated]
	private void <StartAnimationAutoEquipment>b__60_0() { }

	[CompilerGenerated]
	public static void add_OnEmptyTap(Action<ItemSlot, Boolean> value) { }

	[CompilerGenerated]
	public static void add_OnItemTap(Action<ItemSlot> value) { }

	private void DelayProcessAnimationEmpty() { }

	public IDataModelEquipment get_DataEquipment() { }

	public EquipmentSlot get_SlotType() { }

	public void OnEmptyClick() { }

	public void OnItemClick() { }

	public void OnLockItemClick() { }

	private void Process1AnimationSet() { }

	private void Process2AnimationSet() { }

	private void ProcessAnimationEmpty() { }

	[CompilerGenerated]
	public static void remove_OnEmptyTap(Action<ItemSlot, Boolean> value) { }

	[CompilerGenerated]
	public static void remove_OnItemTap(Action<ItemSlot> value) { }

	private void ResetAnimationEmpty() { }

	private void ResetAnimationSet() { }

	private void ResetAutoEquipmentAnimation() { }

	public virtual void ResetElement() { }

	public void SetEmptyPressedState(bool isEmptyPressedState) { }

	public void SetSelectState(bool isSelectState) { }

	public void Setup(IDataModelEquipment dataEquipment, IConfigEquipmentLockSlot lockSlot, bool isEmptyTapped, EquipmentSlot slot) { }

	public void StartAnimationAutoEquipment() { }

	public void StartAnimationEmpty(Transform start, Transform end) { }

	[AsyncStateMachine(typeof(<StartAnimationEmptyAsync>d__67))]
	private UniTaskVoid StartAnimationEmptyAsync(CancellationToken token) { }

	public void StartAnimationSet(string setId) { }

}

