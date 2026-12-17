namespace Nakama;

public interface IApiChannelMessage
{

	public int Code
	{
		 get { } //Length: 0
	}

	public string Content
	{
		 get { } //Length: 0
	}

	public string CreateTime
	{
		 get { } //Length: 0
	}

	public string MessageId
	{
		 get { } //Length: 0
	}

	public bool Persistent
	{
		 get { } //Length: 0
	}

	public string SenderId
	{
		 get { } //Length: 0
	}

	public string UpdateTime
	{
		 get { } //Length: 0
	}

	public string Username
	{
		 get { } //Length: 0
	}

	public int get_Code() { }

	public string get_Content() { }

	public string get_CreateTime() { }

	public string get_MessageId() { }

	public bool get_Persistent() { }

	public string get_SenderId() { }

	public string get_UpdateTime() { }

	public string get_Username() { }

}

