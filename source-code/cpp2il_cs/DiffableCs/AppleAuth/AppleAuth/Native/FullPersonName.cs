namespace AppleAuth.Native;

[Nullable(0)]
[NullableContext(1)]
internal class FullPersonName : PersonName, IPersonName
{
	public bool _hasPhoneticRepresentation; //Field offset: 0x40
	public PersonName _phoneticRepresentation; //Field offset: 0x48

	public override IPersonName PhoneticRepresentation
	{
		 get { } //Length: 8
	}

	public FullPersonName() { }

	public override IPersonName get_PhoneticRepresentation() { }

	public virtual void OnAfterDeserialize() { }

}

