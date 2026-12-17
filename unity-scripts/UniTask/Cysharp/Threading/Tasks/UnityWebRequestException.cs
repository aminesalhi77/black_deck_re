using System;
using System.Collections.Generic;
using UnityEngine.Networking;

namespace Cysharp.Threading.Tasks;

public class UnityWebRequestException : Exception
{
	private readonly UnityWebRequest.Result Result;

	private readonly long ResponseCode;

	private readonly Dictionary<string, string> ResponseHeaders;

	private string msg;

	public UnityWebRequest UnityWebRequest { get; }

	public string Error { get; }

	public string Text { get; }

	public override string Message => null;

	public UnityWebRequestException(UnityWebRequest unityWebRequest)
	{
	}
}
