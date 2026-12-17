namespace Cysharp.Threading.Tasks;

[Extension]
public static class UniTaskStatusExtensions
{

	[Extension]
	public static bool IsCompleted(UniTaskStatus status) { }

	[Extension]
	public static bool IsCompletedSuccessfully(UniTaskStatus status) { }

}

