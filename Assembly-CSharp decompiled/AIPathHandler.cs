using System.Collections.Generic;
using UnityEngine;

public class AIPathHandler : MonoBehaviour
{
	protected List<RcFastValuePath> _idealGoodPaths = new List<RcFastValuePath>();

	protected List<int> _availableGoodPaths = new List<int>();

	protected List<RcFastValuePath> _idealAveragePaths = new List<RcFastValuePath>();

	protected List<int> _availableAveragePaths = new List<int>();

	protected List<RcFastValuePath> _idealBadPaths = new List<RcFastValuePath>();

	protected List<int> _availableBadPaths = new List<int>();

	protected Dictionary<int, RcFastValuePath> _shortcutPaths = new Dictionary<int, RcFastValuePath>();

	public AIDriveSettings m_AiSettings;

	protected GkAIManager _AIManager => ((InGameGameMode)Singleton<GameManager>.Instance.GameMode).AIManager;

	public RcFastValuePath GetLeftBorder(int index)
	{
		return null;
	}

	public RcFastValuePath GetRightBorder(int index)
	{
		return null;
	}

	private void CreateIdealPath(GameObject pGameObject, E_PathType pPathType)
	{
		RcFastValuePath rcFastValuePath = new RcFastValuePath(pGameObject);
		rcFastValuePath.PathType = pPathType;
		rcFastValuePath.SetLoop(bLoop: true);
		switch (pPathType)
		{
		case E_PathType.GOOD:
			_availableGoodPaths.Add(_idealGoodPaths.Count);
			_idealGoodPaths.Add(rcFastValuePath);
			break;
		case E_PathType.AVERAGE:
			_availableAveragePaths.Add(_idealAveragePaths.Count);
			_idealAveragePaths.Add(rcFastValuePath);
			break;
		case E_PathType.BAD:
			_availableBadPaths.Add(_idealBadPaths.Count);
			_idealBadPaths.Add(rcFastValuePath);
			break;
		case E_PathType.SHORTCUT:
			_shortcutPaths.Add(((Object)pGameObject).GetInstanceID(), rcFastValuePath);
			break;
		}
	}

	public RcFastPath GetShortcut(int pId)
	{
		return _shortcutPaths[pId];
	}

	public int GetPathIndex(RcFastValuePath pPath)
	{
		switch (pPath.PathType)
		{
		case E_PathType.GOOD:
			if (pPath != null)
			{
				return _idealGoodPaths.IndexOf(pPath);
			}
			return -1;
		case E_PathType.AVERAGE:
			if (pPath != null)
			{
				return _idealAveragePaths.IndexOf(pPath);
			}
			return -1;
		case E_PathType.BAD:
			if (pPath != null)
			{
				return _idealBadPaths.IndexOf(pPath);
			}
			return -1;
		default:
			return -1;
		}
	}

	public void SetPathAvailable(RcFastValuePath pPreviousPath)
	{
		switch (pPreviousPath.PathType)
		{
		case E_PathType.GOOD:
			if (pPreviousPath != null)
			{
				int num3 = _idealGoodPaths.IndexOf(pPreviousPath);
				if (num3 >= 0)
				{
					_availableGoodPaths.Add(num3);
				}
			}
			break;
		case E_PathType.AVERAGE:
			if (pPreviousPath != null)
			{
				int num2 = _idealAveragePaths.IndexOf(pPreviousPath);
				if (num2 >= 0)
				{
					_availableAveragePaths.Add(num2);
				}
			}
			break;
		case E_PathType.BAD:
			if (pPreviousPath != null)
			{
				int num = _idealBadPaths.IndexOf(pPreviousPath);
				if (num >= 0)
				{
					_availableBadPaths.Add(num);
				}
			}
			break;
		}
	}

	protected RcFastPath GetAvailablePath(E_PathType pPathType)
	{
		switch (pPathType)
		{
		case E_PathType.GOOD:
			if (_availableGoodPaths.Count > 0)
			{
				int num2 = _availableGoodPaths[Singleton<RandomManager>.Instance.Next(_availableGoodPaths.Count - 1)];
				_availableGoodPaths.Remove(num2);
				return _idealGoodPaths[num2];
			}
			break;
		case E_PathType.AVERAGE:
			if (_availableAveragePaths.Count > 0)
			{
				int num3 = _availableAveragePaths[Singleton<RandomManager>.Instance.Next(_availableAveragePaths.Count - 1)];
				_availableAveragePaths.Remove(num3);
				return _idealAveragePaths[num3];
			}
			break;
		case E_PathType.BAD:
			if (_availableBadPaths.Count > 0)
			{
				int num = _availableBadPaths[Singleton<RandomManager>.Instance.Next(_availableBadPaths.Count - 1)];
				_availableBadPaths.Remove(num);
				return _idealBadPaths[num];
			}
			break;
		}
		return null;
	}

	public RcFastPath GetPath(E_PathType pPathType, int index)
	{
		switch (pPathType)
		{
		case E_PathType.GOOD:
			if (_idealGoodPaths.Count > 0)
			{
				index = ((index >= 0) ? (index % _idealGoodPaths.Count) : (_idealGoodPaths.Count - 1));
				return _idealGoodPaths[index];
			}
			break;
		case E_PathType.AVERAGE:
			if (_idealAveragePaths.Count > 0)
			{
				index = ((index >= 0) ? (index % _idealAveragePaths.Count) : (_idealAveragePaths.Count - 1));
				return _idealAveragePaths[index];
			}
			break;
		case E_PathType.BAD:
			if (_idealBadPaths.Count > 0)
			{
				index = ((index >= 0) ? (index % _idealBadPaths.Count) : (_idealBadPaths.Count - 1));
				return _idealBadPaths[index];
			}
			break;
		}
		return null;
	}

	public RcFastPath GetAvailablePath(E_PathType pPathType, E_AILevel pAILevel)
	{
		RcFastPath rcFastPath = null;
		switch (pPathType)
		{
		case E_PathType.GOOD:
			rcFastPath = GetAvailablePath(E_PathType.GOOD);
			if (rcFastPath == null)
			{
				rcFastPath = GetAvailablePath(E_PathType.AVERAGE);
			}
			if (rcFastPath == null)
			{
				rcFastPath = GetAvailablePath(E_PathType.BAD);
			}
			break;
		case E_PathType.AVERAGE:
			rcFastPath = GetAvailablePath(E_PathType.AVERAGE);
			if (rcFastPath != null)
			{
				break;
			}
			switch (pAILevel)
			{
			case E_AILevel.GOOD:
				rcFastPath = GetAvailablePath(E_PathType.GOOD);
				if (rcFastPath == null)
				{
					rcFastPath = GetAvailablePath(E_PathType.BAD);
				}
				break;
			case E_AILevel.BAD:
				rcFastPath = GetAvailablePath(E_PathType.BAD);
				if (rcFastPath == null)
				{
					rcFastPath = GetAvailablePath(E_PathType.GOOD);
				}
				break;
			case E_AILevel.AVERAGE:
				if (Singleton<GameConfigurator>.Instance.Difficulty == Difficulty.HARD)
				{
					rcFastPath = GetAvailablePath(E_PathType.GOOD);
					if (rcFastPath == null)
					{
						rcFastPath = GetAvailablePath(E_PathType.BAD);
					}
				}
				else
				{
					rcFastPath = GetAvailablePath(E_PathType.BAD);
					if (rcFastPath == null)
					{
						rcFastPath = GetAvailablePath(E_PathType.GOOD);
					}
				}
				break;
			}
			break;
		case E_PathType.BAD:
			rcFastPath = GetAvailablePath(E_PathType.BAD);
			if (rcFastPath == null)
			{
				rcFastPath = GetAvailablePath(E_PathType.AVERAGE);
			}
			if (rcFastPath == null)
			{
				rcFastPath = GetAvailablePath(E_PathType.GOOD);
			}
			break;
		}
		return rcFastPath;
	}

	public RcFastPath GetFirstPath(E_PathType pPathType)
	{
		switch (pPathType)
		{
		case E_PathType.GOOD:
			if (_idealGoodPaths.Count > 0)
			{
				return _idealGoodPaths[0];
			}
			break;
		case E_PathType.AVERAGE:
			if (_idealAveragePaths.Count > 0)
			{
				return _idealAveragePaths[0];
			}
			break;
		case E_PathType.BAD:
			if (_idealBadPaths.Count > 0)
			{
				return _idealBadPaths[0];
			}
			break;
		}
		return null;
	}

	protected virtual void CreateAllIdealPaths()
	{
		for (int i = 0; i < ((Component)this).transform.childCount; i++)
		{
			Transform child = ((Component)this).transform.GetChild(i);
			if (!((Object)(object)child != (Object)null))
			{
				continue;
			}
			GameObject gameObject = ((Component)child).gameObject;
			if ((Object)(object)gameObject != (Object)null)
			{
				PathType component = gameObject.GetComponent<PathType>();
				if ((Object)(object)component != (Object)null)
				{
					CreateIdealPath(gameObject, component.Type);
				}
			}
		}
	}

	public virtual void InitIdealPaths(RacingAI pAI, int pIndex)
	{
		E_PathType pathType = _AIManager.GetPathType(pAI.Level);
		pAI.IdealPath = GetAvailablePath(pathType, pAI.Level);
	}

	public virtual void Start()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (!Application.isPlaying)
		{
			return;
		}
		if (LayerMask.op_Implicit(m_AiSettings.m_DrivableLayers) == 0)
		{
			m_AiSettings.m_DrivableLayers = LayerMask.op_Implicit((1 << LayerMask.NameToLayer("ColMainTarmac")) | (1 << LayerMask.NameToLayer("ColMainDirt")) | (1 << LayerMask.NameToLayer("Road")) | (1 << LayerMask.NameToLayer("Water")) | (1 << LayerMask.NameToLayer("ColWood")));
		}
		CreateAllIdealPaths();
		_AIManager.Init(this);
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			RegisterController(value, value.AiLevel);
		}
		_AIManager.SetBoostStart();
	}

	public void RegisterController(Driver driver, E_AILevel pLevel)
	{
		RcVirtualController componentInChildren = ((Component)driver).GetComponentInChildren<RcVirtualController>();
		_AIManager.RegisterVirtualController(componentInChildren, pLevel);
		if (driver.IsRemote)
		{
			componentInChildren.SetDrivingEnabled(_enabled: false);
		}
	}

	public bool UpdatePositionOnPath(RacingAI pAI)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RcFastPath currentPath = pAI.CurrentPath;
		Vector3 position = pAI.Vehicle.GetPosition();
		PathPosition _pathPosition = pAI.PathPosition;
		currentPath.UpdatePathPosition(ref _pathPosition, position, 10, 3, _2D: false, currentPath.IsLooping());
		bool result = false;
		if (pAI.PathPosition.index != _pathPosition.index)
		{
			result = true;
		}
		pAI.PathPosition = _pathPosition;
		return result;
	}
}
