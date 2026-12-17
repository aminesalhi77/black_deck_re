namespace SRF.UI;

[AddComponentMenu("SRF/UI/SRText")]
[Nullable(0)]
[NullableContext(1)]
public class SRText : Text
{
	[CompilerGenerated]
	private Action<SRText> LayoutDirty; //Field offset: 0x108

	public event Action<SRText> LayoutDirty
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public SRText() { }

	[CompilerGenerated]
	public void add_LayoutDirty(Action<SRText> value) { }

	[CompilerGenerated]
	public void remove_LayoutDirty(Action<SRText> value) { }

	public virtual void SetLayoutDirty() { }

}

