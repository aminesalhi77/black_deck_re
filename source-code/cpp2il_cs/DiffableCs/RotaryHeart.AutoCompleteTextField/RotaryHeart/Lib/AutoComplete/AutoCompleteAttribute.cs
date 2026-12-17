namespace RotaryHeart.Lib.AutoComplete;

[Nullable(0)]
[NullableContext(1)]
public class AutoCompleteAttribute : PropertyAttribute
{
	private String[] m_entries; //Field offset: 0x10

	public String[] Entries
	{
		 get { } //Length: 8
	}

	public AutoCompleteAttribute(String[] entries) { }

	public String[] get_Entries() { }

}

