namespace AppleAuth.Interfaces;

[NullableContext(1)]
public interface IPersonName
{

	public string FamilyName
	{
		 get { } //Length: 0
	}

	public string GivenName
	{
		 get { } //Length: 0
	}

	public string MiddleName
	{
		 get { } //Length: 0
	}

	public string NamePrefix
	{
		 get { } //Length: 0
	}

	public string NameSuffix
	{
		 get { } //Length: 0
	}

	public string Nickname
	{
		 get { } //Length: 0
	}

	public IPersonName PhoneticRepresentation
	{
		 get { } //Length: 0
	}

	public string get_FamilyName() { }

	public string get_GivenName() { }

	public string get_MiddleName() { }

	public string get_NamePrefix() { }

	public string get_NameSuffix() { }

	public string get_Nickname() { }

	public IPersonName get_PhoneticRepresentation() { }

}

