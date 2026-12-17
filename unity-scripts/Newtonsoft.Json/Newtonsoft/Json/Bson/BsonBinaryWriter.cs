using System.IO;
using System.Text;

namespace Newtonsoft.Json.Bson;

internal class BsonBinaryWriter
{
	private static readonly Encoding Encoding;

	private readonly BinaryWriter _writer;

	public void Flush()
	{
	}
}
