namespace CodeStage.AntiCheat.Genuine.CodeHash;

public sealed class HashGeneratorResultHandler : MulticastDelegate
{

	public HashGeneratorResultHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(HashGeneratorResult result, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(HashGeneratorResult result) { }

}

