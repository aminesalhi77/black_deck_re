namespace Sentry.Internal.Extensions;

internal sealed class PEDebugImageData
{
	public string Type => null;

	public string? DebugId { get; set; }

	public string? DebugChecksum { get; set; }

	public string? DebugFile { get; set; }

	public string? CodeId { get; set; }
}
