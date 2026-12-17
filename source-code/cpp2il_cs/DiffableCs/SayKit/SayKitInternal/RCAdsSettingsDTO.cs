namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class RCAdsSettingsDTO
{
	public string banner_placement; //Field offset: 0x10
	public string interstitial_placement; //Field offset: 0x18
	public string rewarded_placement; //Field offset: 0x20
	public string bidding_interstitial_placement; //Field offset: 0x28
	public string bidding_rewarded_placement; //Field offset: 0x30
	public int watchdog_interstitial; //Field offset: 0x38
	public int watchdog_rewarded; //Field offset: 0x3C
	public int banner_disabled; //Field offset: 0x40
	public string banner_bg_color; //Field offset: 0x48
	public int banner_bg_padding; //Field offset: 0x50
	public string ping_events; //Field offset: 0x58
	public int bidding_enabled; //Field offset: 0x60
	public int bidding_fb_enabled; //Field offset: 0x64
	public string bidding_fb_app; //Field offset: 0x68
	public string bidding_fb_interstitial; //Field offset: 0x70
	public string bidding_fb_rewarded; //Field offset: 0x78
	public int bidding_al_enabled; //Field offset: 0x80
	public int bidding_sp_enabled; //Field offset: 0x84
	public int track_waterfall; //Field offset: 0x88
	public int saymed_enabled; //Field offset: 0x8C
	public string saymed_banner_id; //Field offset: 0x90
	public string saymed_interstitial_id; //Field offset: 0x98
	public string saymed_rewarded_id; //Field offset: 0xA0
	public int maxsdk_enabled; //Field offset: 0xA8
	public string maxsdk_key; //Field offset: 0xB0
	public string maxsdk_banner_id; //Field offset: 0xB8
	public string maxsdk_interstitial_id; //Field offset: 0xC0
	public string maxsdk_rewarded_id; //Field offset: 0xC8
	public string disabled_networks; //Field offset: 0xD0
	public int amazon_aps_enabled; //Field offset: 0xD8
	public string amazon_aps_app_id; //Field offset: 0xE0
	public string amazon_aps_banner_slot_id; //Field offset: 0xE8
	public string amazon_aps_banner_leader_slot_id; //Field offset: 0xF0
	public string amazon_aps_inter_slot_id; //Field offset: 0xF8
	public string amazon_aps_rewarded_slot_id; //Field offset: 0x100
	public int sk_interstitial_popup_enabled; //Field offset: 0x108
	public int sk_interstitial_popup_delay; //Field offset: 0x10C

	public RCAdsSettingsDTO() { }

}

