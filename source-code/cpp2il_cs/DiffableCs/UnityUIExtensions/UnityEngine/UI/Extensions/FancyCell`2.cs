namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public abstract class FancyCell : MonoBehaviour
{
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private TContext <Context>k__BackingField; //Field offset: 0x0

	protected private TContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool IsVisible
	{
		 get { } //Length: 36
	}

	protected FancyCell`2() { }

	[CompilerGenerated]
	protected TContext get_Context() { }

	[CompilerGenerated]
	public int get_Index() { }

	public override bool get_IsVisible() { }

	public override void Initialize() { }

	[CompilerGenerated]
	private void set_Context(TContext value) { }

	[CompilerGenerated]
	public void set_Index(int value) { }

	public override void SetContext(TContext context) { }

	public override void SetVisible(bool visible) { }

	public abstract void UpdateContent(TItemData itemData) { }

	public abstract void UpdatePosition(float position) { }

}

