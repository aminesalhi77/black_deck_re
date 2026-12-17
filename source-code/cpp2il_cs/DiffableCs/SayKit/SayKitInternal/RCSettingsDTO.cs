namespace SayKitInternal;

public class RCSettingsDTO
{
	[Nullable(1)]
	public string ping_events; //Field offset: 0x10
	public int anr_service_enabled; //Field offset: 0x18
	public int anr_service_timeout; //Field offset: 0x1C
	public int anr_service_type; //Field offset: 0x20

	public RCSettingsDTO() { }

}

