using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
public class BotControlScript : MonoBehaviour
{
	[NonSerialized]
	public float lookWeight;

	[NonSerialized]
	public Transform enemy;

	public float animSpeed = 1.5f;

	public float lookSmoother = 3f;

	public bool useCurves;

	private Animator anim;

	private AnimatorStateInfo currentBaseState;

	private AnimatorStateInfo layer2CurrentState;

	private CapsuleCollider col;

	private static int idleState = Animator.StringToHash("Base Layer.Idle");

	private static int locoState = Animator.StringToHash("Base Layer.Locomotion");

	private static int jumpState = Animator.StringToHash("Base Layer.Jump");

	private static int jumpDownState = Animator.StringToHash("Base Layer.JumpDown");

	private static int fallState = Animator.StringToHash("Base Layer.Fall");

	private static int rollState = Animator.StringToHash("Base Layer.Roll");

	private static int waveState = Animator.StringToHash("Layer2.Wave");

	private void Start()
	{
		anim = ((Component)this).GetComponent<Animator>();
		col = ((Component)this).GetComponent<CapsuleCollider>();
		enemy = GameObject.Find("Enemy").transform;
		if (anim.layerCount == 2)
		{
			anim.SetLayerWeight(1, 1f);
		}
	}

	private void FixedUpdate()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		float axis = Input.GetAxis("Horizontal");
		float axis2 = Input.GetAxis("Vertical");
		anim.SetFloat("Speed", axis2);
		anim.SetFloat("Direction", axis);
		anim.speed = animSpeed;
		anim.SetLookAtWeight(lookWeight);
		currentBaseState = anim.GetCurrentAnimatorStateInfo(0);
		if (anim.layerCount == 2)
		{
			layer2CurrentState = anim.GetCurrentAnimatorStateInfo(1);
		}
		if (Input.GetButton("Fire2"))
		{
			anim.SetLookAtPosition(enemy.position);
			lookWeight = Mathf.Lerp(lookWeight, 1f, Time.deltaTime * lookSmoother);
		}
		else
		{
			lookWeight = Mathf.Lerp(lookWeight, 0f, Time.deltaTime * lookSmoother);
		}
		if (currentBaseState.fullPathHash == locoState)
		{
			if (Input.GetButtonDown("Jump"))
			{
				anim.SetBool("Jump", true);
			}
		}
		else if (currentBaseState.fullPathHash == jumpState)
		{
			if (!anim.IsInTransition(0))
			{
				if (useCurves)
				{
					col.height = anim.GetFloat("ColliderHeight");
				}
				anim.SetBool("Jump", false);
			}
			Ray val = new Ray(((Component)this).transform.position + Vector3.up, -Vector3.up);
			RaycastHit val2 = default;
			if (Physics.Raycast(val, ref val2) && val2.distance > 1.75f)
			{
				anim.MatchTarget(val2.point, Quaternion.identity, (AvatarTarget)0, new MatchTargetWeightMask(new Vector3(0f, 1f, 0f), 0f), 0.35f, 0.5f);
			}
		}
		else if (currentBaseState.fullPathHash == jumpDownState)
		{
			col.center = new Vector3(0f, anim.GetFloat("ColliderY"), 0f);
		}
		else if (currentBaseState.fullPathHash == fallState)
		{
			col.height = anim.GetFloat("ColliderHeight");
		}
		else if (currentBaseState.fullPathHash == rollState)
		{
			if (!anim.IsInTransition(0))
			{
				if (useCurves)
				{
					col.height = anim.GetFloat("ColliderHeight");
				}
				col.center = new Vector3(0f, anim.GetFloat("ColliderY"), 0f);
			}
		}
		else if (currentBaseState.fullPathHash == idleState && Input.GetButtonUp("Jump"))
		{
			anim.SetBool("Wave", true);
		}
		if (layer2CurrentState.fullPathHash == waveState)
		{
			anim.SetBool("Wave", false);
		}
	}
}
