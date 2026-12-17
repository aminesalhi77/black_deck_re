using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CodeContainerJint", menuName = "ScriptableObject/Code/CodeContainerJint", order = 1)]
public class CodeContainerJint : BaseConfig, ICodeContainerJint
{
	[SerializeField]
	private string code;

	public string Code => null;
}
