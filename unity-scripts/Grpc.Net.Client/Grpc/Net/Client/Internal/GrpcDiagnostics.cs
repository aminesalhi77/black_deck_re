using System.Diagnostics;

namespace Grpc.Net.Client.Internal;

internal static class GrpcDiagnostics
{
	public static readonly DiagnosticListener DiagnosticListener;

	public static readonly ActivitySource ActivitySource;
}
