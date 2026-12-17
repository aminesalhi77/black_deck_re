using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiAccountGameCenter
{
	[DataMember(Name = "bundle_id")]
	[Preserve]
	public string BundleId { get; set; }

	[Preserve]
	[DataMember(Name = "player_id")]
	public string PlayerId { get; set; }

	[Preserve]
	[DataMember(Name = "public_key_url")]
	public string PublicKeyUrl { get; set; }

	[Preserve]
	[DataMember(Name = "salt")]
	public string Salt { get; set; }

	[Preserve]
	[DataMember(Name = "signature")]
	public string Signature { get; set; }

	[Preserve]
	[DataMember(Name = "timestamp_seconds")]
	public string TimestampSeconds { get; set; }

	[Preserve]
	[DataMember(Name = "vars")]
	public Dictionary<string, string> _vars { get; set; }
}
