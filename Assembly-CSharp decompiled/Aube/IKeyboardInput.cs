using UnityEngine;

namespace Aube;

public interface IKeyboardInput
{
	string inputString { get; }

	bool GetKey(KeyCode code);

	bool GetKeyDown(KeyCode code);

	bool GetKeyUp(KeyCode code);
}
