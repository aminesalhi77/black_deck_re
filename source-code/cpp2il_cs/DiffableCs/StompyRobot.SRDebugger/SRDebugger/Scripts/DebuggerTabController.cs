namespace SRDebugger.Scripts;

[Nullable(0)]
[NullableContext(1)]
public class DebuggerTabController : SRMonoBehaviourEx
{
	private SRTab _aboutTabInstance; //Field offset: 0x30
	private Nullable<DefaultTabs> _activeTab; //Field offset: 0x38
	private bool _hasStarted; //Field offset: 0x40
	public SRTab AboutTab; //Field offset: 0x48
	[RequiredField]
	public SRTabController TabController; //Field offset: 0x50

	public Nullable<DefaultTabs> ActiveTab
	{
		 get { } //Length: 384
	}

	public DebuggerTabController() { }

	public Nullable<DefaultTabs> get_ActiveTab() { }

	public bool OpenTab(DefaultTabs tab) { }

	public void ShowAboutTab() { }

	protected virtual void Start() { }

}

