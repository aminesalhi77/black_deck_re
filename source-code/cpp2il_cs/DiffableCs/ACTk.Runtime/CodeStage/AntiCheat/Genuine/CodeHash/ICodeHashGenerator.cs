namespace CodeStage.AntiCheat.Genuine.CodeHash;

[NullableContext(1)]
public interface ICodeHashGenerator
{

	public bool IsBusy
	{
		 get { } //Length: 0
	}

	public ICodeHashGenerator Generate(CancellationToken token) { }

	public bool get_IsBusy() { }

}

