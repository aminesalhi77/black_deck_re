using System;
using System.Threading.Tasks;

namespace Grpc.Net.Client.Internal;

internal static class TaskExtensions
{
	private static readonly Action<Task> IgnoreTaskContinuation;

	public static void ObserveException(this Task task)
	{
	}
}
