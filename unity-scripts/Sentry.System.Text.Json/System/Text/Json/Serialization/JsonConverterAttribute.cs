using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface, AllowMultiple = false)]
internal class JsonConverterAttribute : JsonAttribute
{
	[CompilerGenerated]
	private Type ConverterType__BackingField;

	[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
	public Type? ConverterType
	{
		[CompilerGenerated]
		get
		{
			return ConverterType__BackingField;
		}
	}

	public virtual JsonConverter CreateConverter(Type typeToConvert)
	{
		return null;
	}
}
