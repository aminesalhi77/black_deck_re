namespace AppleAuth.Interfaces;

[NullableContext(1)]
public interface IPayloadDeserializer
{

	public ICredentialStateResponse DeserializeCredentialStateResponse(string payload) { }

	public ILoginWithAppleIdResponse DeserializeLoginWithAppleIdResponse(string payload) { }

}

