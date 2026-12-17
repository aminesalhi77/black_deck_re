namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public class SRTabButton : SRMonoBehaviourEx
{
	[RequiredField]
	public Behaviour ActiveToggle; //Field offset: 0x30
	[RequiredField]
	public Button Button; //Field offset: 0x38
	[RequiredField]
	public RectTransform ExtraContentContainer; //Field offset: 0x40
	[RequiredField]
	public StyleComponent IconStyleComponent; //Field offset: 0x48
	[RequiredField]
	public Text TitleText; //Field offset: 0x50

	public bool IsActive
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	public SRTabButton() { }

	public bool get_IsActive() { }

	public void set_IsActive(bool value) { }

}

