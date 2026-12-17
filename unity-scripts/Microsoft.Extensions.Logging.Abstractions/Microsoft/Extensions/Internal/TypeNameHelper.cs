using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Extensions.Internal;

internal static class TypeNameHelper
{
	private readonly struct DisplayNameOptions(bool fullName, bool includeGenericParameterNames, bool includeGenericParameters, char nestedTypeDelimiter)
	{
		public bool FullName { get; } = false;

		public bool IncludeGenericParameters { get; } = false;

		public bool IncludeGenericParameterNames { get; } = false;

		public char NestedTypeDelimiter { get; } = '\0';
	}

	private static readonly Dictionary<Type, string> _builtInTypeNames;

	public static string GetTypeDisplayName(Type type, bool fullName = true, bool includeGenericParameterNames = false, bool includeGenericParameters = true, char nestedTypeDelimiter = '+')
	{
		return null;
	}

	private static void ProcessType(StringBuilder builder, Type type, in DisplayNameOptions options)
	{
	}

	private static void ProcessArrayType(StringBuilder builder, Type type, in DisplayNameOptions options)
	{
	}

	private static void ProcessGenericType(StringBuilder builder, Type type, Type[] genericArguments, int length, in DisplayNameOptions options)
	{
	}
}
