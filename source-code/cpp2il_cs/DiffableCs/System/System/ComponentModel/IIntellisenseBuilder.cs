namespace System.ComponentModel;

public interface IIntellisenseBuilder
{

	public string Name
	{
		 get { } //Length: 0
	}

	public string get_Name() { }

	public bool Show(string language, string value, ref string newValue) { }

}

