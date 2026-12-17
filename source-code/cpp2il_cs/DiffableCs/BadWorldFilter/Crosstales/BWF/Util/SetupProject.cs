namespace Crosstales.BWF.Util;

public class SetupProject
{

	private static SetupProject() { }

	public SetupProject() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void setup() { }

}

