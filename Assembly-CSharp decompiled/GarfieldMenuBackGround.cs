using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animation))]
public class GarfieldMenuBackGround : MonoBehaviour
{
	private int lastAnimPlayed = -1;

	private int lastCharChosen = -1;

	private GameObject mainMenuBackGround;

	private GameObject menuBackGroundUFO;

	private GameObject menuBackGroundPIE;

	private List<string> menuBackGroundAnims = new List<string>();

	private List<GameObject> menuBackGroundChars = new List<GameObject>();

	public void selectBackgroundAnim()
	{
		SelectRandomMenuAnim();
	}

	protected void Awake()
	{
		menuBackGroundUFO = GameObject.Find("UFO");
		menuBackGroundPIE = GameObject.Find("PIE");
		menuBackGroundChars.Add(GameObject.Find("ARLENE"));
		menuBackGroundChars.Add(GameObject.Find("HARRY"));
		menuBackGroundChars.Add(GameObject.Find("JON"));
		menuBackGroundChars.Add(GameObject.Find("LIZE"));
		menuBackGroundChars.Add(GameObject.Find("NERMAL"));
		menuBackGroundChars.Add(GameObject.Find("ODIE"));
		menuBackGroundChars.Add(GameObject.Find("SQUEAK"));
		menuBackGroundAnims.Add("Menu_Kart_Anim_CATCHED");
		menuBackGroundAnims.Add("Menu_Kart_Anim_JUMP");
		menuBackGroundAnims.Add("Menu_Kart_Anim_OVERTAKE");
		menuBackGroundAnims.Add("Menu_Kart_Anim_SLIDE");
		((Component)this).GetComponent<Animation>().Play();
	}

	public void SelectRandomMenuAnim()
	{
		if (lastCharChosen >= 0 && lastAnimPlayed >= 0)
		{
			if ((Object)(object)menuBackGroundChars[lastCharChosen] != (Object)null)
			{
				stopAnim(menuBackGroundChars[lastCharChosen]);
			}
			else
			{
				Debug.Log((object)"Menu Background Anim problem");
			}
		}
		if (Random.value >= 0.33f)
		{
			int num = -1;
			do
			{
				num = Random.Range(0, menuBackGroundChars.Count);
			}
			while (num == lastCharChosen && menuBackGroundChars.Count > 1);
			lastCharChosen = num;
			if ((Object)(object)menuBackGroundChars[lastCharChosen] != (Object)null)
			{
				startAnim(menuBackGroundChars[lastCharChosen]);
			}
			else
			{
				Debug.Log((object)"Menu Background Anim problem");
			}
		}
		else
		{
			lastCharChosen = -1;
		}
	}

	private void startAnim(GameObject character)
	{
		if (!GamePreferences.DisableWarningAnims.Value)
		{
			character.SetActive(true);
			Animation component = character.GetComponent<Animation>();
			int num = -1;
			do
			{
				num = Random.Range(0, menuBackGroundAnims.Count);
			}
			while (num == lastAnimPlayed && menuBackGroundAnims.Count > 1);
			lastAnimPlayed = num;
			component.Play(menuBackGroundAnims[lastAnimPlayed]);
			if (menuBackGroundAnims[lastAnimPlayed].Equals("Menu_Kart_Anim_CATCHED") && (Object)(object)menuBackGroundUFO != (Object)null)
			{
				menuBackGroundUFO.SetActive(true);
				menuBackGroundUFO.GetComponent<Animation>().Play("Menu_Kart_Anim_UFO");
			}
			if (menuBackGroundAnims[lastAnimPlayed].Equals("Menu_Kart_Anim_SLIDE") && (Object)(object)menuBackGroundPIE != (Object)null)
			{
				menuBackGroundPIE.SetActive(true);
				menuBackGroundPIE.GetComponent<Animation>().Play("Menu_Kart_Anim_PIE");
			}
		}
	}

	private void stopAnim(GameObject character)
	{
		character.GetComponent<Animation>().Stop(menuBackGroundAnims[lastAnimPlayed]);
		if (menuBackGroundAnims[lastAnimPlayed].Equals("Menu_Kart_Anim_CATCHED") && (Object)(object)menuBackGroundUFO != (Object)null)
		{
			menuBackGroundUFO.GetComponent<Animation>().Stop("Menu_Kart_Anim_UFO");
			menuBackGroundUFO.SetActive(false);
		}
		if (menuBackGroundAnims[lastAnimPlayed].Equals("Menu_Kart_Anim_SLIDE") && (Object)(object)menuBackGroundPIE != (Object)null)
		{
			menuBackGroundPIE.GetComponent<Animation>().Stop("Menu_Kart_Anim_UPIE");
			menuBackGroundPIE.SetActive(false);
		}
		character.SetActive(false);
	}
}
