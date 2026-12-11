using System.IO;

namespace Aube;

public interface ISaveFormatter
{
	Stream Stream { get; set; }

	T Deserialize<T>();

	void Serialize(object graph);
}
