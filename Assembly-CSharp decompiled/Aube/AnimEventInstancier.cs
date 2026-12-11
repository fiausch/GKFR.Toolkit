using UnityEngine;

namespace Aube;

[CreateAssetMenu(menuName = "Game/Animation/Event/AnimEventInstantier")]
public class AnimEventInstancier : AnimEvent
{
	[SerializeField]
	private Bone m_bone;

	[SerializeField]
	private BaseFxBehaviour m_prefab;

	public override void Execute(GameObject context, AnimationEvent evt)
	{
		if ((Object)(object)m_prefab == (Object)null)
		{
			Log.Warning(string.Format("{0}: no prefab set", ((Object)this).name, context), LogTag.Animation);
			return;
		}
		Transform val = (((Object)(object)m_bone != (Object)null) ? m_bone.GetTransform(context.transform) : context.transform);
		if (Object.op_Implicit((Object)(object)val))
		{
			Singleton<ResourceManager>.Instance.AcquireInstance<BaseFxBehaviour>(m_prefab, val, true, true);
		}
		else
		{
			Log.Warning($"{((Object)this).name}: bone '{m_bone.Name}' not found", LogTag.Animation, (Object)(object)context);
		}
	}
}
