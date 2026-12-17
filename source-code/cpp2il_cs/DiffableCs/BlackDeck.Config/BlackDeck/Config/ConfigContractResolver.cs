namespace BlackDeck.Config;

public class ConfigContractResolver : DefaultContractResolver
{
	[Flags]
	internal enum TechFields
	{
		None = 0,
		Type = 1,
		Name = 2,
		Path = 4,
		All = 15,
	}

	private class TypeValueProvider : IValueProvider
	{
		private readonly bool _isFullName; //Field offset: 0x10

		public TypeValueProvider(bool isFullName) { }

		[NullableContext(1)]
		public override object GetValue(object target) { }

		[NullableContext(1)]
		public override void SetValue(object target, object value) { }

	}

	private TechFields _techFields; //Field offset: 0x38

	public ConfigContractResolver(TechFields techFields) { }

	[CompilerGenerated]
	private JsonProperty <CreateProperties>b__4_0(FieldInfo p) { }

	[NullableContext(1)]
	protected virtual IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization) { }

}

