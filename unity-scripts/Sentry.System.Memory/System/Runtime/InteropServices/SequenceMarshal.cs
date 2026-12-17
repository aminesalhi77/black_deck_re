using System.Buffers;

namespace System.Runtime.InteropServices;

internal static class SequenceMarshal
{
	internal static bool TryGetString(ReadOnlySequence<char> sequence, out string text, out int start, out int length)
	{
		text = null;
		start = default;
		length = default;
		return false;
	}
}
