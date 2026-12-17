namespace BlackDeck.Features;

[NullableContext(1)]
public interface IDeviceIdAuthProvider
{

	public string DeviceId
	{
		 get { } //Length: 0
	}

	public string get_DeviceId() { }

}

