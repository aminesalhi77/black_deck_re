namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class SRTab : SRMonoBehaviourEx
{
	public RectTransform HeaderExtraContent; //Field offset: 0x30
	[HideInInspector]
	[Obsolete]
	public Sprite Icon; //Field offset: 0x38
	public RectTransform IconExtraContent; //Field offset: 0x40
	public string IconStyleKey; //Field offset: 0x48
	public int SortIndex; //Field offset: 0x50
	[HideInInspector]
	public SRTabButton TabButton; //Field offset: 0x58
	[FormerlySerializedAs("Title")]
	[SerializeField]
	private string _title; //Field offset: 0x60
	[SerializeField]
	private string _longTitle; //Field offset: 0x68
	[SerializeField]
	private string _key; //Field offset: 0x70

	public string Key
	{
		 get { } //Length: 8
	}

	public string LongTitle
	{
		 get { } //Length: 48
	}

	public string Title
	{
		 get { } //Length: 8
	}

	public SRTab() { }

	public string get_Key() { }

	public string get_LongTitle() { }

	public string get_Title() { }

}

