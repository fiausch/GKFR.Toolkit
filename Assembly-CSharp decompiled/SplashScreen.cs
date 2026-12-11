using System;
using System.Collections;
using Aube;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour
{
	[SerializeField]
	private SceneField m_rootScene;

	[SerializeField]
	private SceneField m_loadingScene;

	[SerializeField]
	private Image[] m_logoList;

	[SerializeField]
	private float m_logoDuration = 3f;

	[SerializeField]
	private float m_fadeDuration = 0.5f;

	private int m_currentLogoIndex;

	private const string START_SCENE = "MenuRoot";

	private void Awake()
	{
		Image[] logoList = m_logoList;
		for (int i = 0; i < logoList.Length; i++)
		{
			((Component)logoList[i]).gameObject.SetActive(false);
		}
		Cursor.visible = false;
		((MonoBehaviour)this).StartCoroutine(NextLogo(m_logoList[m_currentLogoIndex]));
	}

	private IEnumerator NextLogo(Image logo)
	{
		((Component)logo).gameObject.SetActive(true);
		((Component)logo).GetComponent<CanvasRenderer>().SetAlpha(0f);
		yield return (object)new WaitForSeconds(0.1f);
		((Graphic)logo).CrossFadeAlpha(1f, m_fadeDuration, true);
		yield return (object)new WaitForSeconds(m_logoDuration + m_fadeDuration);
		((Graphic)logo).CrossFadeAlpha(0f, m_fadeDuration, true);
		yield return (object)new WaitForSeconds(m_fadeDuration);
		((Component)logo).gameObject.SetActive(false);
		m_currentLogoIndex++;
		if (m_currentLogoIndex == m_logoList.Length)
		{
			yield return (object)new WaitWhile((Func<bool>)(() => Aube.Singleton<ResourceManager>.Instance.IsRunning));
			LoadingManager.FirstLoad(m_loadingScene, "MenuRoot", (MonoBehaviour)(object)this);
			yield return (object)new WaitWhile((Func<bool>)(() =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				Scene sceneByName = SceneManager.GetSceneByName(m_loadingScene.SceneName);
				return !sceneByName.isLoaded;
			}));
			((Behaviour)((Component)this).gameObject.GetComponent<Canvas>()).enabled = false;
			yield return m_rootScene.LoadSceneAsync((LoadSceneMode)1);
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		else
		{
			((MonoBehaviour)this).StartCoroutine(NextLogo(m_logoList[m_currentLogoIndex]));
		}
	}
}
