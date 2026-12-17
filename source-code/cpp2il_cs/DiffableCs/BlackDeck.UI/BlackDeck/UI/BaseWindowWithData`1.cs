namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseWindowWithData : BaseWindow
{
	[CompilerGenerated]
	private TData <_data>k__BackingField; //Field offset: 0x0

	public TData _data
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public override bool IsDataCanBeNull
	{
		 get { } //Length: 8
	}

	protected BaseWindowWithData`1() { }

	public virtual void AddData(WindowData data) { }

	[CompilerGenerated]
	public TData get__data() { }

	public override bool get_IsDataCanBeNull() { }

	protected virtual void ResetWindow() { }

	[CompilerGenerated]
	protected void set__data(TData value) { }

	public virtual void Show(bool animated = true, bool noUseTimeScale = false) { }

}

