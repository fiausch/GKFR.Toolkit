using UnityEngine;

public class PopupLoading : AbstractPopup
{
	public Animation Anim;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Show(string _TextId)
	{
		base.Show(_TextId);
		Anim.Play();
	}

	public override void OnQuit()
	{
		base.OnQuit();
		Anim.Stop();
	}
}
