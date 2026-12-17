namespace Crosstales.BWF.Manager;

[ExecuteInEditMode]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class BaseManager : Singleton<S>
{
	[SerializeField]
	[Tooltip("Disables the ordering of the 'GetAll'-method (prevent possible memory garbage).")]
	private bool disableOrdering; //Field offset: 0x0
	protected T filter; //Field offset: 0x0
	[CompilerGenerated]
	private ContainsComplete OnContainsComplete; //Field offset: 0x0
	[CompilerGenerated]
	private GetAllComplete OnGetAllComplete; //Field offset: 0x0
	[CompilerGenerated]
	private ReplaceAllComplete OnReplaceAllComplete; //Field offset: 0x0

	public event ContainsComplete OnContainsComplete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event GetAllComplete OnGetAllComplete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event ReplaceAllComplete OnReplaceAllComplete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public bool DisableOrdering
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool isReady
	{
		 get { } //Length: 24
	}

	protected abstract OnContainsCompleted onContainsCompleted
	{
		 get { } //Length: 0
	}

	protected abstract OnGetAllCompleted onGetAllCompleted
	{
		 get { } //Length: 0
	}

	protected abstract OnReplaceAllCompleted onReplaceAllCompleted
	{
		 get { } //Length: 0
	}

	protected BaseManager`2() { }

	[CompilerGenerated]
	public void add_OnContainsComplete(ContainsComplete value) { }

	[CompilerGenerated]
	public void add_OnGetAllComplete(GetAllComplete value) { }

	[CompilerGenerated]
	public void add_OnReplaceAllComplete(ReplaceAllComplete value) { }

	public bool get_DisableOrdering() { }

	public bool get_isReady() { }

	protected abstract OnContainsCompleted get_onContainsCompleted() { }

	protected abstract OnGetAllCompleted get_onGetAllCompleted() { }

	protected abstract OnReplaceAllCompleted get_onReplaceAllCompleted() { }

	protected void onContainsComplete(string text, bool result) { }

	protected void onGetAllComplete(string text, List<String> badWords) { }

	protected void onReplaceAllComplete(string originalText, string cleanText) { }

	[CompilerGenerated]
	public void remove_OnContainsComplete(ContainsComplete value) { }

	[CompilerGenerated]
	public void remove_OnGetAllComplete(GetAllComplete value) { }

	[CompilerGenerated]
	public void remove_OnReplaceAllComplete(ReplaceAllComplete value) { }

	public void set_DisableOrdering(bool value) { }

	private void Start() { }

	public string Unmark(string text, string prefix = "<b><color=red>", string postfix = "</color></b>") { }

}

