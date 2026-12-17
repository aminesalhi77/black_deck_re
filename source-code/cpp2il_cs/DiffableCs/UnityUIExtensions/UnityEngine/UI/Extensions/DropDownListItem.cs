namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class DropDownListItem
{
	[SerializeField]
	private string _caption; //Field offset: 0x10
	[SerializeField]
	private Sprite _image; //Field offset: 0x18
	[SerializeField]
	private bool _isDisabled; //Field offset: 0x20
	[SerializeField]
	private string _id; //Field offset: 0x28
	public Action OnSelect; //Field offset: 0x30
	internal Action OnUpdate; //Field offset: 0x38

	public string Caption
	{
		 get { } //Length: 8
		 set { } //Length: 56
	}

	public string ID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Sprite Image
	{
		 get { } //Length: 8
		 set { } //Length: 56
	}

	public bool IsDisabled
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public DropDownListItem(string caption = "", string inId = "", Sprite image = null, bool disabled = false, Action onSelect = null) { }

	public string get_Caption() { }

	public string get_ID() { }

	public Sprite get_Image() { }

	public bool get_IsDisabled() { }

	public void set_Caption(string value) { }

	public void set_ID(string value) { }

	public void set_Image(Sprite value) { }

	public void set_IsDisabled(bool value) { }

}

