using System.IO;

namespace Timber_and_Stone.API
{

public interface ISaveSection
{
	float priority { get; }

	void Load(Stream stream, ushort version);

	void Save(Stream stream, out ushort version);
}
}
