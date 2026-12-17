using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TagsConfig", menuName = "ScriptableObject/Main/TagsConfig", order = 0)]
internal class TagsConfig : BaseConfig, IConfigTags
{
	[Header("Game tags")]
	[SerializeField]
	private List<string> cardTags;

	public IReadOnlyList<string> CardTags => null;
}
