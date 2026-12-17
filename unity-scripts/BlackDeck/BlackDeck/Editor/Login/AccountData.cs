using System;
using UnityEngine;

namespace BlackDeck.Editor.Login;

[Serializable]
public class AccountData : ScriptableObject
{
	public string Id;

	public string Comment;

	public string Version;

	public AccountDetails Details;
}
