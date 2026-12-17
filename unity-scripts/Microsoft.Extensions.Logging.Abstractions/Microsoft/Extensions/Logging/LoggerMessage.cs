using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.Logging;

public static class LoggerMessage
{
	private readonly struct LogValues(LogValuesFormatter? formatter) : IReadOnlyList<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object>>
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__7 : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private KeyValuePair<string?, object?> _003C_003E2__current;

			public LogValues _003C_003E4__this;

			KeyValuePair<string?, object?> IEnumerator<KeyValuePair<string, object>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default;
				}
			}

			object? IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetEnumerator_003Ed__7(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static readonly Func<LogValues, Exception?, string?>? Callback;

		private readonly LogValuesFormatter? _formatter = null;

		public KeyValuePair<string?, object?> this[int index] => default;

		public int Count => 0;

		[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__7))]
		public IEnumerator<KeyValuePair<string?, object?>>? GetEnumerator()
		{
			return null;
		}

		public override string? ToString()
		{
			return null;
		}

		IEnumerator? IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly struct LogValues<T0>(LogValuesFormatter? formatter, T0? value0) : IReadOnlyList<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object>>
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__8 : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private KeyValuePair<string?, object?> _003C_003E2__current;

			public LogValues<T0?> _003C_003E4__this;

			private int _003Ci_003E5__2;

			KeyValuePair<string?, object?> IEnumerator<KeyValuePair<string, object>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default;
				}
			}

			object? IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetEnumerator_003Ed__8(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static readonly Func<LogValues<T0?>, Exception?, string?>? Callback;

		private readonly LogValuesFormatter? _formatter = null;

		private readonly T0? _value0 = default;

		public KeyValuePair<string?, object?> this[int index] => default;

		public int Count => 0;

		[IteratorStateMachine(typeof(LogValues<>._003CGetEnumerator_003Ed__8))]
		public IEnumerator<KeyValuePair<string?, object?>>? GetEnumerator()
		{
			return null;
		}

		public override string? ToString()
		{
			return null;
		}

		IEnumerator? IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly struct LogValues<T0, T1>(LogValuesFormatter? formatter, T0? value0, T1? value1) : IReadOnlyList<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object>>
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__9 : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private KeyValuePair<string?, object?> _003C_003E2__current;

			public LogValues<T0?, T1?> _003C_003E4__this;

			private int _003Ci_003E5__2;

			KeyValuePair<string?, object?> IEnumerator<KeyValuePair<string, object>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default;
				}
			}

			object? IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetEnumerator_003Ed__9(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static readonly Func<LogValues<T0?, T1?>, Exception?, string?>? Callback;

		private readonly LogValuesFormatter? _formatter = null;

		private readonly T0? _value0 = default;

		private readonly T1? _value1 = default;

		public KeyValuePair<string?, object?> this[int index] => default;

		public int Count => 0;

		[IteratorStateMachine(typeof(LogValues<, >._003CGetEnumerator_003Ed__9))]
		public IEnumerator<KeyValuePair<string?, object?>>? GetEnumerator()
		{
			return null;
		}

		public override string? ToString()
		{
			return null;
		}

		IEnumerator? IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly struct LogValues<T0, T1, T2> : IReadOnlyList<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object>>
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__11 : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private KeyValuePair<string?, object?> _003C_003E2__current;

			public LogValues<T0?, T1?, T2?> _003C_003E4__this;

			private int _003Ci_003E5__2;

			KeyValuePair<string?, object?> IEnumerator<KeyValuePair<string, object>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default;
				}
			}

			object? IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetEnumerator_003Ed__11(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static readonly Func<LogValues<T0?, T1?, T2?>, Exception?, string?>? Callback;

		private readonly LogValuesFormatter? _formatter = null;

		private readonly T0? _value0 = default;

		private readonly T1? _value1 = default;

		private readonly T2? _value2 = default;

		public int Count => 0;

		public KeyValuePair<string?, object?> this[int index] => default;

		public LogValues(LogValuesFormatter? formatter, T0? value0, T1? value1, T2? value2)
		{
		}

		public override string? ToString()
		{
			return null;
		}

		[IteratorStateMachine(typeof(LogValues<, , >._003CGetEnumerator_003Ed__11))]
		public IEnumerator<KeyValuePair<string?, object?>>? GetEnumerator()
		{
			return null;
		}

		IEnumerator? IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static Action<ILogger, Exception> Define(LogLevel logLevel, EventId eventId, string formatString, LogDefineOptions? options)
	{
		return null;
	}

	public static Action<ILogger?, T1?, Exception?>? Define<T1>(LogLevel logLevel, EventId eventId, string formatString, LogDefineOptions? options)
	{
		return null;
	}

	public static Action<ILogger?, T1?, T2?, Exception?>? Define<T1, T2>(LogLevel logLevel, EventId eventId, string formatString, LogDefineOptions? options)
	{
		return null;
	}

	public static Action<ILogger?, T1?, T2?, T3?, Exception?>? Define<T1, T2, T3>(LogLevel logLevel, EventId eventId, string formatString, LogDefineOptions? options)
	{
		return null;
	}

	private static LogValuesFormatter? CreateLogValuesFormatter(string? formatString, int expectedNamedParameterCount)
	{
		return null;
	}
}
