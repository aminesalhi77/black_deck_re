namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class TriggerRoot : SRMonoBehaviourEx
{
	[RequiredField]
	public Canvas Canvas; //Field offset: 0x30
	[RequiredField]
	public LongPressButton TapHoldButton; //Field offset: 0x38
	[RequiredField]
	public RectTransform TriggerTransform; //Field offset: 0x40
	[RequiredField]
	public ErrorNotifier ErrorNotifier; //Field offset: 0x48
	[FormerlySerializedAs("TriggerButton")]
	[RequiredField]
	public MultiTapButton TripleTapButton; //Field offset: 0x50

	public TriggerRoot() { }

}

