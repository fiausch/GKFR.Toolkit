using System.Collections;

namespace Aube;

public abstract class SaveSystem
{
	public abstract AList<SavePath> GetSaveGames(string directory, string extension);

	public abstract void LoadHeader(SaveContainer saveGame, SavePath path);

	public abstract IEnumerator Load(SaveContainer saveGame, SavePath path, SaveContainer.LoadOption options);

	public abstract void Save(SaveContainer saveGame, SavePath path, SaveHeader.Flags flags);

	public abstract void Delete(SavePath path);
}
