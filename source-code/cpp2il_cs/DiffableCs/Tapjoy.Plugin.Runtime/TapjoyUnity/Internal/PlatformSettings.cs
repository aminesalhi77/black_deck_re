namespace TapjoyUnity.Internal;

[Nullable(0)]
[NullableContext(1)]
public class PlatformSettings
{
	[SerializeField]
	private string sdkKey; //Field offset: 0x10
	[SerializeField]
	private bool disableAdvertisingId; //Field offset: 0x18
	protected bool dirty; //Field offset: 0x19

	public bool Dirty
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool DisableAdvertisingId
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public string SdkKey
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public bool Valid
	{
		 get { } //Length: 76
	}

	public PlatformSettings() { }

	public bool get_Dirty() { }

	public bool get_DisableAdvertisingId() { }

	public string get_SdkKey() { }

	public bool get_Valid() { }

	public void set_Dirty(bool value) { }

	public void set_DisableAdvertisingId(bool value) { }

	public void set_SdkKey(string value) { }

}

