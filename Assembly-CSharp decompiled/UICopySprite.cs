using UnityEngine;

public class UICopySprite : MonoBehaviour
{
	public UISprite m_pCopiedSprite;

	private GameObject m_pSpriteInstance;

	private UISprite m_pUISprite;

	public void Start()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)m_pCopiedSprite))
		{
			m_pSpriteInstance = Object.Instantiate<GameObject>(((Component)m_pCopiedSprite).gameObject);
		}
		if (Object.op_Implicit((Object)(object)m_pSpriteInstance))
		{
			m_pSpriteInstance.transform.parent = ((Component)this).transform.parent;
			m_pSpriteInstance.transform.localPosition = new Vector3(((Component)this).transform.localPosition.x, ((Component)this).transform.localPosition.y, ((Component)this).transform.localPosition.z - 1f);
			m_pSpriteInstance.transform.localScale = ((Component)this).transform.localScale;
			m_pSpriteInstance.SetActive(false);
			m_pUISprite = m_pSpriteInstance.GetComponent<UISprite>();
		}
	}

	public void Update()
	{
	}

	public void LateUpdate()
	{
		if (Object.op_Implicit((Object)(object)m_pSpriteInstance) && Object.op_Implicit((Object)(object)m_pCopiedSprite) && Object.op_Implicit((Object)(object)m_pUISprite))
		{
			m_pSpriteInstance.SetActive(((Component)m_pCopiedSprite).gameObject.activeSelf);
			if (!((object)m_pCopiedSprite.atlas).Equals((object?)m_pUISprite.atlas))
			{
				m_pUISprite.atlas = m_pCopiedSprite.atlas;
			}
			if (!m_pCopiedSprite.spriteName.Equals(m_pUISprite.spriteName))
			{
				m_pUISprite.spriteName = m_pCopiedSprite.spriteName;
			}
		}
	}

	public void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)m_pSpriteInstance))
		{
			Object.Destroy((Object)(object)m_pSpriteInstance);
		}
	}

	public void OnDisable()
	{
		if (Object.op_Implicit((Object)(object)m_pSpriteInstance))
		{
			m_pSpriteInstance.SetActive(false);
		}
	}
}
