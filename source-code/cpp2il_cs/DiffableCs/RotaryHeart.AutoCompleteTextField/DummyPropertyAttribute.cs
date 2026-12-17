//Type is in global namespace

public class DummyPropertyAttribute : PropertyAttribute
{
	private bool m_drawName; //Field offset: 0x10
	private bool m_allowCustom; //Field offset: 0x11

	public bool AllowCustom
	{
		 get { } //Length: 8
	}

	public bool DrawName
	{
		 get { } //Length: 8
	}

	public DummyPropertyAttribute(bool drawName) { }

	public DummyPropertyAttribute(bool drawName, bool allowCustom) { }

	public bool get_AllowCustom() { }

	public bool get_DrawName() { }

}

