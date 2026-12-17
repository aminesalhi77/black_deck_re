namespace PlayFab.Json;

[GeneratedCode("simple-json", "1.0.0")]
[Nullable(0)]
[NullableContext(1)]
public class PocoJsonSerializerStrategy : IJsonSerializerStrategy
{
	internal static readonly Type[] EmptyTypes; //Field offset: 0x0
	internal static readonly Type[] ArrayConstructorParameterTypes; //Field offset: 0x8
	private static readonly String[] Iso8601Format; //Field offset: 0x10
	internal IDictionary<Type, ConstructorDelegate> ConstructorCache; //Field offset: 0x10
	internal IDictionary<Type, IDictionary`2<MemberInfo, GetDelegate>> GetCache; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 1, 0, 1, 1})]
	internal IDictionary<Type, IDictionary`2<String, KeyValuePair`2<Type, SetDelegate>>> SetCache; //Field offset: 0x20

	private static PocoJsonSerializerStrategy() { }

	public PocoJsonSerializerStrategy() { }

	internal override ConstructorDelegate ContructorDelegateFactory(Type key) { }

	public override object DeserializeObject(object value, Type type) { }

	internal override IDictionary<MemberInfo, GetDelegate> GetterValueFactory(Type type) { }

	protected override string MapClrMemberNameToJsonFieldName(MemberInfo memberInfo) { }

	protected override void MapClrMemberNameToJsonFieldName(MemberInfo memberInfo, out string jsonName, out JsonProperty jsonProp) { }

	protected override object SerializeEnum(Enum p) { }

	internal override IDictionary<String, KeyValuePair`2<Type, SetDelegate>> SetterValueFactory(Type type) { }

	protected override bool TrySerializeKnownTypes(object input, out object output) { }

	public override bool TrySerializeNonPrimitiveObject(object input, out object output) { }

	protected override bool TrySerializeUnknownTypes(object input, out object output) { }

}

