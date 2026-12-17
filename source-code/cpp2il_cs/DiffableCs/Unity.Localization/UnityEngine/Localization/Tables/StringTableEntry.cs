namespace UnityEngine.Localization.Tables;

[Nullable(0)]
[NullableContext(1)]
public class StringTableEntry : TableEntry
{
	private FormatCache m_FormatCache; //Field offset: 0x28

	public FormatCache FormatCache
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsSmart
	{
		 get { } //Length: 144
		 set { } //Length: 204
	}

	public string Value
	{
		 get { } //Length: 28
		 set { } //Length: 148
	}

	internal StringTableEntry() { }

	public FormatCache get_FormatCache() { }

	public bool get_IsSmart() { }

	public string get_Value() { }

	public string GetLocalizedString() { }

	public string GetLocalizedString(Object[] args) { }

	public string GetLocalizedString(IList<Object> args) { }

	public string GetLocalizedString(IFormatProvider formatProvider, IList<Object> args) { }

	public string GetLocalizedString(IFormatProvider formatProvider, IList<Object> args, PseudoLocale pseudoLocale) { }

	internal FormatCache GetOrCreateFormatCache() { }

	public void RemoveFromTable() { }

	public void set_FormatCache(FormatCache value) { }

	public void set_IsSmart(bool value) { }

	public void set_Value(string value) { }

}

