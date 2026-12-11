using System.Collections.Generic;
using UnityEngine;

public class UITexturePattern : MonoBehaviour
{
	public List<string> m_sTextureName = new List<string>();

	public void ChangeTexture(int iNum)
	{
		iNum %= m_sTextureName.Count;
		UISprite component = ((Component)this).GetComponent<UISprite>();
		if (Object.op_Implicit((Object)(object)component))
		{
			component.spriteName = m_sTextureName[iNum];
		}
	}
}
