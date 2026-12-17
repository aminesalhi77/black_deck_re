namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class CheatListItem : PoolElement
{
	[SerializeField]
	protected TextMeshProUGUI text; //Field offset: 0x50
	[SerializeField]
	protected Image checkImage; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsSelected>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <TriggerId>k__BackingField; //Field offset: 0x68

	public bool IsSelected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public string TriggerId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected CheatListItem() { }

	[CompilerGenerated]
	public bool get_IsSelected() { }

	[CompilerGenerated]
	public string get_TriggerId() { }

	public void OnCheckCLicked() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	protected void set_IsSelected(bool value) { }

	[CompilerGenerated]
	protected void set_TriggerId(string value) { }

}

