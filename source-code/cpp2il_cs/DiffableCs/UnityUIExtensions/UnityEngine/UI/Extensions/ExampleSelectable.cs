namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class ExampleSelectable : MonoBehaviour, IBoxSelectable
{
	private bool _selected; //Field offset: 0x20
	private bool _preSelected; //Field offset: 0x21
	private SpriteRenderer spriteRenderer; //Field offset: 0x28
	private Image image; //Field offset: 0x30
	private Text text; //Field offset: 0x38

	public override bool preSelected
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public override bool selected
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public ExampleSelectable() { }

	public override bool get_preSelected() { }

	public override bool get_selected() { }

	public override void set_preSelected(bool value) { }

	public override void set_selected(bool value) { }

	private void Start() { }

	private override Transform UnityEngine.UI.Extensions.IBoxSelectable.get_transform() { }

	private void Update() { }

}

