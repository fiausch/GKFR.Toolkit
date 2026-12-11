using UnityEngine;

namespace GraphicDNA.MassiveVegetation;

public class StrongWinds : MonoBehaviour
{
	private Rigidbody mRigidBody;

	private float mTimeCounter;

	private float mCurrentTimeLimit;

	private float maxForce = 9f;

	private void Start()
	{
		mRigidBody = ((Component)this).GetComponent<Rigidbody>();
		mCurrentTimeLimit = Random.Range(1f, 3f);
	}

	private void FixedUpdate()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		mTimeCounter += Time.fixedDeltaTime;
		if (mTimeCounter > mCurrentTimeLimit)
		{
			mCurrentTimeLimit = Random.Range(1f, 5f);
			Vector3 val = new Vector3(Random.Range(0f, maxForce), 0f, Random.Range(0f, maxForce));
			mRigidBody.AddForce(val);
		}
	}
}
