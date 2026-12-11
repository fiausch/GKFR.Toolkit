using System.Collections;
using UnityEngine;

public class HUDCountdown : MonoBehaviour
{
	public UISprite Sprite3;

	public UISprite Sprite2;

	public UISprite Sprite1;

	public UISprite SpriteGo;

	public float GoHideDelay = 1f;

	public void Awake()
	{
		((Component)Sprite3).gameObject.SetActive(false);
		((Component)Sprite2).gameObject.SetActive(false);
		((Component)Sprite1).gameObject.SetActive(false);
		((Component)SpriteGo).gameObject.SetActive(false);
	}

	public void SetCountdown(int countdown)
	{
		((Component)this).gameObject.SetActive(countdown >= 0);
		if (countdown > 0)
		{
			((Component)Sprite3).gameObject.SetActive(countdown == 3);
			((Component)Sprite2).gameObject.SetActive(countdown == 2);
			((Component)Sprite1).gameObject.SetActive(countdown == 1);
			((Component)SpriteGo).gameObject.SetActive(false);
		}
		else if (countdown == 0)
		{
			((Component)Sprite1).gameObject.SetActive(false);
			((Component)SpriteGo).gameObject.SetActive(true);
			((MonoBehaviour)this).StartCoroutine(DelayedHideGo());
		}
		else
		{
			((Component)this).gameObject.SetActive(false);
		}
	}

	protected IEnumerator DelayedHideGo()
	{
		yield return (object)new WaitForSeconds(GoHideDelay);
		SetCountdown(-1);
	}
}
