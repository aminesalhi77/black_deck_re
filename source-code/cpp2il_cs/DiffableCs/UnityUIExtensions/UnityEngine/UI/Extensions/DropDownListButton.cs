namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform), typeof(Button))]
public class DropDownListButton
{
	public RectTransform rectTransform; //Field offset: 0x10
	public Button btn; //Field offset: 0x18
	public Text txt; //Field offset: 0x20
	public Image btnImg; //Field offset: 0x28
	public Image img; //Field offset: 0x30
	public GameObject gameobject; //Field offset: 0x38

	public DropDownListButton(GameObject btnObj) { }

}

