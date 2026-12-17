using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.IO.Pipelines;

[DebuggerDisplay("State = {_state}")]
internal struct PipeOperationState
{
	[Flags]
	internal enum State : byte
	{
		Reading = 1,
		ReadingTentative = 2,
		Writing = 4
	}

	private State _state;

	public bool IsWritingActive => false;

	public bool IsReadingActive => false;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void BeginRead()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void BeginReadTentative()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void EndRead()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void BeginWrite()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void EndWrite()
	{
	}
}
