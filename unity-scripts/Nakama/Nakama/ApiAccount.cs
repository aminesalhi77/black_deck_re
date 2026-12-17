using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiAccount : IApiAccount
{
	[DataMember(Name = "custom_id")]
	[Preserve]
	public string CustomId { get; set; }

	[IgnoreDataMember]
	public IEnumerable<IApiAccountDevice> Devices => null;

	[DataMember(Name = "devices")]
	[Preserve]
	public List<ApiAccountDevice> _devices { get; set; }

	[DataMember(Name = "disable_time")]
	[Preserve]
	public string DisableTime { get; set; }

	[DataMember(Name = "email")]
	[Preserve]
	public string Email { get; set; }

	[IgnoreDataMember]
	public IApiUser User => null;

	[DataMember(Name = "user")]
	[Preserve]
	public ApiUser _user { get; set; }

	[DataMember(Name = "verify_time")]
	[Preserve]
	public string VerifyTime { get; set; }

	[Preserve]
	[DataMember(Name = "wallet")]
	public string Wallet { get; set; }
}
