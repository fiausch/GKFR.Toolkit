using System;
using System.Collections;
using Aube;
using UnityEngine;

public class BaseSaveManager<T> : Singleton<T>
{
	private bool m_saveLocked;

	private bool m_needToSave;

	protected GameSave m_gameSave;

	protected string m_saveName;

	private static bool m_bSavingOrLoading;

	public virtual void Save()
	{
		if (m_gameSave != null)
		{
			if (!CanSaveNow())
			{
				m_needToSave = true;
			}
			else
			{
				((MonoBehaviour)Aube.Singleton<SaveManager>.Instance).StartCoroutine(SaveCoroutine());
			}
		}
	}

	public virtual void Load(Action<GameSave> callback)
	{
		((MonoBehaviour)Aube.Singleton<SaveManager>.Instance).StartCoroutine(LoadCoroutine(callback));
	}

	public void LockSave()
	{
		m_saveLocked = true;
	}

	public void UnlockSave()
	{
		m_saveLocked = false;
		if (m_needToSave)
		{
			Save();
		}
		m_needToSave = false;
	}

	private IEnumerator LoadCoroutine(Action<GameSave> callback)
	{
		while (m_bSavingOrLoading)
		{
			yield return null;
		}
		m_bSavingOrLoading = true;
		int loadResult = -1;
		GameSave gameSave = null;
		GameSave.Load(m_saveName, (SaveManager.BaseResponse.ReturnCodeEnum errorCode, GameSave gameSaveLoaded) =>
		{
			loadResult = (int)errorCode;
			gameSave = gameSaveLoaded;
		});
		while (loadResult == -1)
		{
			yield return null;
		}
		_ = loadResult;
		LoadCallback(gameSave, callback);
		m_bSavingOrLoading = false;
	}

	private IEnumerator SaveCoroutine()
	{
		while (m_bSavingOrLoading)
		{
			yield return null;
		}
		m_bSavingOrLoading = true;
		int saveResult = -1;
		m_gameSave.Save(m_saveName, (SaveManager.BaseResponse result) =>
		{
			saveResult = (int)result.ReturnCode;
		});
		while (saveResult == -1)
		{
			yield return null;
		}
		SaveManager.BaseResponse.ReturnCodeEnum returnCodeEnum = (SaveManager.BaseResponse.ReturnCodeEnum)saveResult;
		if (returnCodeEnum != SaveManager.BaseResponse.ReturnCodeEnum.File_Corrupted)
		{
		}
		m_bSavingOrLoading = false;
	}

	private IEnumerator DeleteCoroutine()
	{
		int deleteResult = -1;
		GameSave.Delete(m_saveName, (SaveManager.BaseResponse.ReturnCodeEnum result) =>
		{
			deleteResult = (int)result;
		});
		while (deleteResult == -1)
		{
			yield return null;
		}
	}

	protected bool CanSaveNow()
	{
		return !m_saveLocked;
	}

	protected virtual void LoadCallback(GameSave gameSave, Action<GameSave> loadCallback)
	{
		loadCallback?.Invoke(gameSave);
	}

	protected void LoadMountInfo(string mountName)
	{
	}
}
