namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelProgressDungeon
{

	public DateTime End
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelProgressDungeonStage> Stages
	{
		 get { } //Length: 0
	}

	public DateTime Start
	{
		 get { } //Length: 0
	}

	public DateTime get_End() { }

	public IReadOnlyList<IDataModelProgressDungeonStage> get_Stages() { }

	public DateTime get_Start() { }

}

