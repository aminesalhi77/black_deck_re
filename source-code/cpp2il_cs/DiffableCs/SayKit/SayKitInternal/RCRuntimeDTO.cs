namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class RCRuntimeDTO
{
	public int timestamp; //Field offset: 0x10
	public int segment; //Field offset: 0x14
	public string country; //Field offset: 0x18
	public string ip; //Field offset: 0x20
	public int debug; //Field offset: 0x28
	public int debug_mediation; //Field offset: 0x2C
	public string hash; //Field offset: 0x30
	public int status; //Field offset: 0x38
	public int gdpr_applicable; //Field offset: 0x3C
	public int request_config_timeout; //Field offset: 0x40
	public int new_consent_ui_disabled; //Field offset: 0x44
	public int fps_tag_min_rate; //Field offset: 0x48
	public int fps_tag_min_spikes; //Field offset: 0x4C
	public int fps_tag_enabled; //Field offset: 0x50
	public int fps_optimisation_enable; //Field offset: 0x54
	public int disable_rc_v2; //Field offset: 0x58
	public int disable_imp_manager; //Field offset: 0x5C
	public int disable_cv_manager; //Field offset: 0x60
	public int disable_fb_purchase_manager; //Field offset: 0x64
	public int disable_settings_ping_events; //Field offset: 0x68
	public int disable_firebase_ad_impression; //Field offset: 0x6C
	public int fb_purchase_ads_revenue; //Field offset: 0x70
	public int fb_purchase_ads_revenue_session; //Field offset: 0x74
	public int fb_purchase_iap_revenue; //Field offset: 0x78
	public int firebase_ad_impression_full_data; //Field offset: 0x7C
	public int vip_expire_at; //Field offset: 0x80
	public int device_power_manager_disabled; //Field offset: 0x84
	public int disable_new_interstitial_ads; //Field offset: 0x88
	public int ads_free_memory_check_enabled; //Field offset: 0x8C
	public int ads_free_memory_count; //Field offset: 0x90
	public int disable_live_request; //Field offset: 0x94
	public int sk_performance_service_enabled; //Field offset: 0x98
	public int sk_age_verification_enabled; //Field offset: 0x9C
	public int minimize_events_enabled; //Field offset: 0xA0
	public int context_menu_enabled; //Field offset: 0xA4

	public RCRuntimeDTO() { }

}

