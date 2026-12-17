namespace System.ComponentModel;

[DefaultMember("Item")]
public interface IDataErrorInfo
{

	public string Error
	{
		 get { } //Length: 0
	}

	public string Item
	{
		 get { } //Length: 0
	}

	public string get_Error() { }

	public string get_Item(string columnName) { }

}

