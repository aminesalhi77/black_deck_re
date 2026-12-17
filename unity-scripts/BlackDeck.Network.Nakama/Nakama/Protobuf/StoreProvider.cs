using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

public enum StoreProvider
{
	[OriginalName("APPLE_APP_STORE")]
	AppleAppStore = 0,
	[OriginalName("GOOGLE_PLAY_STORE")]
	GooglePlayStore = 1,
	[OriginalName("HUAWEI_APP_GALLERY")]
	HuaweiAppGallery = 2,
	[OriginalName("FACEBOOK_INSTANT_STORE")]
	FacebookInstantStore = 3
}
