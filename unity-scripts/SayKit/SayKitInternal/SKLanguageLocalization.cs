using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKLanguageLocalization
{
	[JsonProperty("hash")]
	public string Hash { get; set; }

	[JsonProperty("language")]
	public string Language { get; set; }

	[JsonProperty("strings")]
	public Dictionary<string, string> Strings { get; set; }

	[Preserve]
	[JsonConstructor]
	public SKLanguageLocalization()
	{
	}
}
