namespace BlackDeck;

[NullableContext(1)]
public interface ILoadingProcess
{

	public string CurrentStep
	{
		 get { } //Length: 0
	}

	public bool IsStepByStepLoading
	{
		 get { } //Length: 0
	}

	public float StartTime
	{
		 get { } //Length: 0
	}

	public string get_CurrentStep() { }

	public bool get_IsStepByStepLoading() { }

	public float get_StartTime() { }

}

