namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class DynamicElement
{
	protected TController _controller; //Field offset: 0x0
	private TView _view; //Field offset: 0x0
	private bool _isView; //Field offset: 0x0
	private string _category; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsHide>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector2 <Position>k__BackingField; //Field offset: 0x0

	public string Category
	{
		 get { } //Length: 8
	}

	public TController Controller
	{
		 get { } //Length: 8
	}

	public bool IsHide
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsView
	{
		 get { } //Length: 8
	}

	public Vector2 Position
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TView View
	{
		 get { } //Length: 8
	}

	protected DynamicElement`2() { }

	public string get_Category() { }

	public TController get_Controller() { }

	[CompilerGenerated]
	public bool get_IsHide() { }

	public bool get_IsView() { }

	[CompilerGenerated]
	public Vector2 get_Position() { }

	public TView get_View() { }

	protected abstract void OnResetView(TView view) { }

	protected abstract void OnSetupView(TView view) { }

	public void ResetView(TView view) { }

	[CompilerGenerated]
	public void set_IsHide(bool value) { }

	[CompilerGenerated]
	public void set_Position(Vector2 value) { }

	public override void Setup(TController controller, string category = "") { }

	public void SetupView(TView view) { }

}

