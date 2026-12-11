using System.Collections.Generic;
using UnityEngine;

public class PathRecorder : MonoBehaviour
{
	public static List<Vector3> Path = new List<Vector3>();

	private float _pathTempo;

	public float Sampling;

	private bool _recording;

	private GameObject _target;

	private Vector3 _Position
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return _target.transform.position;
		}
	}

	public void Start()
	{
	}

	public void Update()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)_target))
		{
			if (Input.GetKeyDown((KeyCode)114) && Application.isPlaying && Application.isEditor)
			{
				_recording = !_recording;
			}
			if (!_recording || !Application.isPlaying || !Application.isEditor)
			{
				return;
			}
			float num = Time.deltaTime * 1000f;
			if (num != 0f)
			{
				_pathTempo += num;
				if (_pathTempo > Sampling)
				{
					_pathTempo -= Sampling;
					Path.Add(_Position);
				}
			}
		}
		else if ((Object)(object)Singleton<GameManager>.Instance.GameMode != (Object)null)
		{
			_target = Singleton<GameManager>.Instance.GameMode.GetDriver(0);
		}
	}
}
