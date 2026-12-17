namespace SRF;

[AttributeUsage(260)]
public sealed class RequiredFieldAttribute : Attribute
{
	private bool _autoCreate; //Field offset: 0x10
	private bool _autoSearch; //Field offset: 0x11
	private bool _editorOnly; //Field offset: 0x12

	public bool AutoCreate
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool AutoSearch
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[Obsolete]
	public bool EditorOnly
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public RequiredFieldAttribute(bool autoSearch) { }

	public RequiredFieldAttribute() { }

	public bool get_AutoCreate() { }

	public bool get_AutoSearch() { }

	public bool get_EditorOnly() { }

	public void set_AutoCreate(bool value) { }

	public void set_AutoSearch(bool value) { }

	public void set_EditorOnly(bool value) { }

}

