namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BasePopUp : BaseElement
{
	[CompilerGenerated]
	private Action OnClose; //Field offset: 0x30
	[SerializeField]
	private GameObject backgroundObject; //Field offset: 0x38
	private GameObject _gameObject; //Field offset: 0x40
	private Tween _anim; //Field offset: 0x48
	private bool _isVisible; //Field offset: 0x50
	protected List<GameObject> _tapObjectsCache; //Field offset: 0x58

	public event Action OnClose
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public bool IsVisible
	{
		 get { } //Length: 8
	}

	public BasePopUp() { }

	[CompilerGenerated]
	public void add_OnClose(Action value) { }

	public override void Close() { }

	public bool get_IsVisible() { }

	protected override List<GameObject> GetTapGameObjects() { }

	public virtual void OnCreate() { }

	[CompilerGenerated]
	public void remove_OnClose(Action value) { }

	public virtual void ResetElement() { }

	public override void Show() { }

	private void Update() { }

}

