using System;

namespace Facebook.Unity;

public class Profile
{
	public string UserID { get; private set; }

	public string FirstName { get; private set; }

	public string MiddleName { get; private set; }

	public string LastName { get; private set; }

	public string Name { get; private set; }

	public string Email { get; private set; }

	public string ImageURL { get; private set; }

	public string LinkURL { get; private set; }

	public string[] FriendIDs { get; private set; }

	public DateTime? Birthday { get; private set; }

	public UserAgeRange AgeRange { get; private set; }

	public FBLocation Hometown { get; private set; }

	public FBLocation Location { get; private set; }

	public string Gender { get; private set; }

	internal Profile(string userID, string firstName, string middleName, string lastName, string name, string email, string imageURL, string linkURL, string[] friendIDs, string birthday, UserAgeRange ageRange, FBLocation hometown, FBLocation location, string gender)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
