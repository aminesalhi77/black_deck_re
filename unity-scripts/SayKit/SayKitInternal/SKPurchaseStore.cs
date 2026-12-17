using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace SayKitInternal;

[JsonConverter(typeof(StringEnumConverter))]
public enum SKPurchaseStore
{
	AppStore = 0,
	SayPay = 1
}
