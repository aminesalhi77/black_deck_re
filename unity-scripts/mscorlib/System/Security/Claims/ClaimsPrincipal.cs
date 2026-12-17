using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Principal;

namespace System.Security.Claims;

[Serializable]
[ComVisible(true)]
public class ClaimsPrincipal : IPrincipal
{
	[OptionalField(VersionAdded = 2)]
	private string m_version;

	[OptionalField(VersionAdded = 2)]
	private string m_serializedClaimsIdentities;

	[NonSerialized]
	private List<ClaimsIdentity> m_identities;

	[NonSerialized]
	private static Func<IEnumerable<ClaimsIdentity>, ClaimsIdentity> s_identitySelector;

	[NonSerialized]
	private static Func<ClaimsPrincipal> s_principalSelector;

	public static Func<ClaimsPrincipal> ClaimsPrincipalSelector => null;

	private static ClaimsIdentity SelectPrimaryIdentity(IEnumerable<ClaimsIdentity> identities)
	{
		return null;
	}

	public ClaimsPrincipal()
	{
	}

	protected ClaimsPrincipal(SerializationInfo info, StreamingContext context)
	{
	}

	[OnSerializing]
	private void OnSerializingMethod(StreamingContext context)
	{
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
	}

	private void Deserialize(SerializationInfo info, StreamingContext context)
	{
	}

	private void DeserializeIdentities(string identities)
	{
	}

	private string SerializeIdentities()
	{
		return null;
	}
}
