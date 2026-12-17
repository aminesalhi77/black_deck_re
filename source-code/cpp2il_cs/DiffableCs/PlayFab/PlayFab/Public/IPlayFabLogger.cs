namespace PlayFab.Public;

[NullableContext(1)]
public interface IPlayFabLogger
{

	public IPAddress ip
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int port
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string url
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IPAddress get_ip() { }

	public int get_port() { }

	public string get_url() { }

	public void OnDestroy() { }

	public void OnDisable() { }

	public void OnEnable() { }

	public void set_ip(IPAddress value) { }

	public void set_port(int value) { }

	public void set_url(string value) { }

}

