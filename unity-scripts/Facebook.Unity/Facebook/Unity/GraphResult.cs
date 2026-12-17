using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace Facebook.Unity;

internal class GraphResult : ResultBase, IGraphResult, IResult
{
	private IList<object> ResultList { set; }

	public Texture2D Texture { get; private set; }

	internal GraphResult(UnityWebRequestAsyncOperation result)
		: base(null)
	{
	}

	private void Init(string rawResult)
	{
	}
}
