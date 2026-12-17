namespace Nakama;

public interface IApiStorageObject
{

	public string Collection
	{
		 get { } //Length: 0
	}

	public string CreateTime
	{
		 get { } //Length: 0
	}

	public string Key
	{
		 get { } //Length: 0
	}

	public string UpdateTime
	{
		 get { } //Length: 0
	}

	public string Value
	{
		 get { } //Length: 0
	}

	public string get_Collection() { }

	public string get_CreateTime() { }

	public string get_Key() { }

	public string get_UpdateTime() { }

	public string get_Value() { }

}

