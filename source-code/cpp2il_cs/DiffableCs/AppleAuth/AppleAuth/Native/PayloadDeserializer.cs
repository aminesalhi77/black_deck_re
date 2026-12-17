namespace AppleAuth.Native;

public class PayloadDeserializer : IPayloadDeserializer
{

	public PayloadDeserializer() { }

	[NullableContext(1)]
	public override ICredentialStateResponse DeserializeCredentialStateResponse(string payload) { }

	[NullableContext(1)]
	public override ILoginWithAppleIdResponse DeserializeLoginWithAppleIdResponse(string payload) { }

}

