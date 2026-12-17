namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class RCAdsGroupDTO
{
	public string group; //Field offset: 0x10
	public int skip_after_start; //Field offset: 0x18
	public int skip_after_first_app_start; //Field offset: 0x1C
	public int skip_after_interstitial; //Field offset: 0x20
	public int skip_after_rewarded; //Field offset: 0x24
	public int skip_period_duration; //Field offset: 0x28
	public int skip_period_limit; //Field offset: 0x2C
	public int force_impression_every; //Field offset: 0x30
	public int show_popup; //Field offset: 0x34

	public RCAdsGroupDTO() { }

	public RCAdsGroupDTO Clone() { }

}

