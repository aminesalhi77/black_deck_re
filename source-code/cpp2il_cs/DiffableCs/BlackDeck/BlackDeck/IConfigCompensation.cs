namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCompensation
{

	public IReadOnlyList<IConfigCompensationArtifact> ArtifactCompensations
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCompensationCard> CardCompensations
	{
		 get { } //Length: 0
	}

	public Nullable<DateTime> EndDate
	{
		 get { } //Length: 0
	}

	public IConfigCompensationGlobal GlobalCompensation
	{
		 get { } //Length: 0
	}

	public string LetterId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCompensationSetBonus> SetBonusCompensations
	{
		 get { } //Length: 0
	}

	public Nullable<DateTime> StartDate
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCompensationArtifact> get_ArtifactCompensations() { }

	public IReadOnlyList<IConfigCompensationCard> get_CardCompensations() { }

	public Nullable<DateTime> get_EndDate() { }

	public IConfigCompensationGlobal get_GlobalCompensation() { }

	public string get_LetterId() { }

	public IReadOnlyList<IConfigCompensationSetBonus> get_SetBonusCompensations() { }

	public Nullable<DateTime> get_StartDate() { }

}

