namespace AppleAuth.Native;

[Nullable(0)]
[NullableContext(1)]
internal class PersonName : IPersonName, ISerializationCallbackReceiver
{
	public string _namePrefix; //Field offset: 0x10
	public string _givenName; //Field offset: 0x18
	public string _middleName; //Field offset: 0x20
	public string _familyName; //Field offset: 0x28
	public string _nameSuffix; //Field offset: 0x30
	public string _nickname; //Field offset: 0x38

	public override string FamilyName
	{
		 get { } //Length: 8
	}

	public override string GivenName
	{
		 get { } //Length: 8
	}

	public override string MiddleName
	{
		 get { } //Length: 8
	}

	public override string NamePrefix
	{
		 get { } //Length: 8
	}

	public override string NameSuffix
	{
		 get { } //Length: 8
	}

	public override string Nickname
	{
		 get { } //Length: 8
	}

	public override IPersonName PhoneticRepresentation
	{
		 get { } //Length: 8
	}

	public PersonName() { }

	public override string get_FamilyName() { }

	public override string get_GivenName() { }

	public override string get_MiddleName() { }

	public override string get_NamePrefix() { }

	public override string get_NameSuffix() { }

	public override string get_Nickname() { }

	public override IPersonName get_PhoneticRepresentation() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

