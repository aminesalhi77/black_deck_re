namespace Cysharp.Threading.Tasks;

[Extension]
public static class ExceptionExtensions
{

	[Extension]
	[NullableContext(1)]
	public static bool IsOperationCanceledException(Exception exception) { }

}

