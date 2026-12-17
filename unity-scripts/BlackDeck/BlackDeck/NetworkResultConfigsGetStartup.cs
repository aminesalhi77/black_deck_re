using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultConfigsGetStartup : NetworkBackendResult
{
	[JsonProperty("bundles")]
	public BundlesConfig? Bundles { get; set; }

	[JsonProperty("versions")]
	public List<VersionConfig>? Versions { get; set; }

	[JsonProperty("ab_groups")]
	public NetworkResultABGroup[]? ABGroups { get; set; }

	[JsonProperty("in_app_products_config")]
	public JObject? InAppProductsConfig { get; set; }

	[JsonProperty("is_provide_local_data")]
	public bool? IsProvideLocalData { get; set; }
}
