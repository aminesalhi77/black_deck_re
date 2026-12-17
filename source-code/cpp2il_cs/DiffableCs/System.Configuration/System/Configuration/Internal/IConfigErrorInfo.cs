namespace System.Configuration.Internal;

public interface IConfigErrorInfo
{

	public string Filename
	{
		 get { } //Length: 0
	}

	public int LineNumber
	{
		 get { } //Length: 0
	}

	public string get_Filename() { }

	public int get_LineNumber() { }

}

