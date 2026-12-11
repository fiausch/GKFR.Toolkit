using UnityEngine;
using UnityEngine.Sprites;

[ExecuteInEditMode]
public class SpriteMaskController : MonoBehaviour
{
	private SpriteRenderer m_spriteRenderer;

	private Vector4 m_uvs;

	private void OnEnable()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		m_spriteRenderer = ((Component)this).GetComponent<SpriteRenderer>();
		m_uvs = DataUtility.GetInnerUV(m_spriteRenderer.sprite);
		((Renderer)m_spriteRenderer).sharedMaterial.SetVector("_CustomUVS", m_uvs);
	}
}
