using Newtonsoft.Json.Linq;

namespace BlackDeck;

public interface IConfigServer
{
	JToken GetServerJson();
}
