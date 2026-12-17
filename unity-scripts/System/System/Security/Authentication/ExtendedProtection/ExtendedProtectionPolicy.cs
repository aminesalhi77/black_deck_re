using System.ComponentModel;
using System.Runtime.Serialization;

namespace System.Security.Authentication.ExtendedProtection;

[Serializable]
[System.MonoTODO]
[TypeConverter(typeof(ExtendedProtectionPolicyTypeConverter))]
public class ExtendedProtectionPolicy : ISerializable
{
	public ChannelBinding CustomChannelBinding => null;

	public PolicyEnforcement PolicyEnforcement => PolicyEnforcement.Never;

	[System.MonoTODO("Not implemented.")]
	public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement)
	{
	}

	protected ExtendedProtectionPolicy(SerializationInfo info, StreamingContext context)
	{
	}

	[System.MonoTODO]
	public override string ToString()
	{
		return null;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
