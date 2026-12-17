using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackDeck;

public static class Utils
{
	[CompilerGenerated]
	private sealed class _003CYield_003Ed__41<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : notnull
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private T item;

		public T _003C_003E3__item;

		T IEnumerator<T>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CYield_003Ed__41(int _003C_003E1__state)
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

		[DebuggerHidden]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private static readonly JsonSerializer Serializer;

	public static readonly JsonSerializerSettings Settings;

	public static readonly JsonSerializerSettings SettingsNoConveters;

	private static readonly JsonSerializerSettings SettingsFormatting;

	private static readonly JsonSerializerSettings SettingsWithDefaults;

	private static readonly JsonSerializerSettings SettingsFormattingWithDefaults;

	public static string AppPlatform => null;

	public static long Timestamp => 0L;

	public static long TimestampMilliseconds => 0L;

	public static Type FindType(Type baseType)
	{
		return null;
	}

	public static int GuidToNumber(Guid guid, int minValue, int maxValue)
	{
		return 0;
	}

	public static List<Type> FindTypes(Type baseType)
	{
		return null;
	}

	public static string GeneratePlayerName(string? playerId)
	{
		return null;
	}

	public static string GetNameFromUniq(string uniqName)
	{
		return null;
	}

	public static DateTime CalculateDateTime(long milliseconds)
	{
		return default;
	}

	public static long CalculateTimestamp(DateTime time)
	{
		return 0L;
	}

	public static ConfigEnums.DayOfWeek ConvertDayOfWeek(DayOfWeek dayOfWeek)
	{
		return ConfigEnums.DayOfWeek.None;
	}

	private static List<JsonConverter> SearchConverters(string name)
	{
		return null;
	}

	static Utils()
	{
	}

	public static T ToObject<T>(JToken token) where T : notnull
	{
		return default;
	}

	public static JToken ToJToken(in object obj)
	{
		return null;
	}

	public static JToken ToJToken(string data)
	{
		return null;
	}

	public static void Populate<T>(string json, T data) where T : class
	{
	}

	public static object Deserialize(string json, bool format = false, bool defaults = false)
	{
		return null;
	}

	public static object Deserialize(string json, Type type, bool format = false, bool defaults = false)
	{
		return null;
	}

	public static T DeserializeRaw<T>(string json, IReadOnlyList<JsonConverter> converters) where T : notnull
	{
		return default;
	}

	public static T? DeserializeNoConverters<T>(string json)
	{
		return default;
	}

	public static T Deserialize<T>(string json, bool format = false, bool defaults = false) where T : notnull
	{
		return default;
	}

	public static string Serialize<T>(in T obj, bool format = false, bool defaults = false) where T : notnull
	{
		return null;
	}

	public static string Zip(string dataString)
	{
		return null;
	}

	public static string Unzip(string dataCompressed)
	{
		return null;
	}

	public static MemoryStream CompressStream(byte[] data)
	{
		return null;
	}

	public static MemoryStream DecompressStream(byte[] data)
	{
		return null;
	}

	public static IReadOnlyList<T> GetEnumValues<T>(params T[] excludeValues) where T : notnull
	{
		return null;
	}

	public static string ToCamelCase(string source, bool firstUpper)
	{
		return null;
	}

	private static T[] RemoteAt<T>(this T[] data, int index) where T : notnull
	{
		return null;
	}

	public static List<T> GetAllPublicConstantValues<T>(this Type type) where T : notnull
	{
		return null;
	}

	public static bool IsValidTime(this DateTime time)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CYield_003Ed__41<>))]
	public static IEnumerable<T> Yield<T>(T item) where T : notnull
	{
		return null;
	}
}
