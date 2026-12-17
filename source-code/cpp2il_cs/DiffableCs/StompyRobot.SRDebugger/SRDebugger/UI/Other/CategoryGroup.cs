namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class CategoryGroup : SRMonoBehaviourEx
{
	[RequiredField]
	public RectTransform Container; //Field offset: 0x30
	[RequiredField]
	public Text Header; //Field offset: 0x38
	[RequiredField]
	public GameObject Background; //Field offset: 0x40
	[RequiredField]
	public Toggle SelectionToggle; //Field offset: 0x48
	public GameObject[] EnabledDuringSelectionMode; //Field offset: 0x50
	private bool _selectionModeEnabled; //Field offset: 0x58

	public bool IsSelected
	{
		 get { } //Length: 28
		 set { } //Length: 220
	}

	public bool SelectionModeEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	public CategoryGroup() { }

	public bool get_IsSelected() { }

	public bool get_SelectionModeEnabled() { }

	public void set_IsSelected(bool value) { }

	public void set_SelectionModeEnabled(bool value) { }

}

