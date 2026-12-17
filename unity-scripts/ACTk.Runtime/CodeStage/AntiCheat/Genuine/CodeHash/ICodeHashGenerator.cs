using System.Threading;

namespace CodeStage.AntiCheat.Genuine.CodeHash;

public interface ICodeHashGenerator
{
	bool IsBusy { get; }

	ICodeHashGenerator Generate(CancellationToken token);
}
