using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SortingTubeTokenMovement : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 m_Velocity;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 m_Rotation;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 m_Torque;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.GameObject m_StartLocator;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 m_minVariance;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 m_maxVariance;
	[global::UnityEngine.SerializeField]
	private bool m_SetStartingVelocity;
	private bool m_startingVelocity;
	private bool m_startingGravity;
	[global::UnityEngine.SerializeField]
	private float m_minWait;
	[global::UnityEngine.SerializeField]
	private float m_maxWait;
	private global::UnityEngine.Rigidbody m_Rigidbody;
	private global::UnityEngine.Renderer m_renderer;
	private global::UnityEngine.Collider m_collider;
	private bool m_resetting;
	public bool hold;
	private static bool active = false;
	private global::UnityEngine.Vector3 startPosition;
	private global::UnityEngine.Vector3 m_basePosition;
	private static global::System.Collections.Generic.List<global::SortingTubeTokenMovement> allTokens = new global::System.Collections.Generic.List<global::SortingTubeTokenMovement>();
	private global::UnityEngine.Vector3 newPosition;
	public SortingTubeTokenMovement()
	{
		hold = true;
		startPosition = Vector3.zero;
		m_basePosition = Vector3.zero;
	}
	private void Awake()
	{
		allTokens.Add(this);
		startPosition = transform.position;
		m_basePosition = ((m_StartLocator != null) ? m_StartLocator.transform.position : startPosition);
		m_Rigidbody = GetComponent<Rigidbody>();
		m_renderer = GetComponentInChildren<Renderer>();
		m_collider = GetComponentInChildren<Collider>();
		m_startingGravity = m_Rigidbody.useGravity;
		m_startingVelocity = m_SetStartingVelocity;
		m_Rigidbody.isKinematic = true;
		m_SetStartingVelocity = false;
	}
	private void FixedUpdate()
	{
		if (m_SetStartingVelocity)
		{
			m_Rigidbody.velocity = m_Velocity;
			m_Rigidbody.AddTorque(m_Torque, ForceMode.Force);
		}
	}
	private void Activate()
	{
		startPosition = transform.position;
		m_renderer.enabled = true;
		hold = false;
		LoopTokens();
	}
	private void Deactivate()
	{
		ResetTokens();
		m_renderer.enabled = false;
		m_SetStartingVelocity = false;
		hold = false;
	}
	public static void ResetAllTokens()
	{
		for (int i = 0; i < allTokens.Count; i++)
		{
			allTokens[i].ResetTokens();
		}
	}
	public static void ActivateAllTokens()
	{
		active = true;
		for (int i = 0; i < allTokens.Count; i++)
		{
			allTokens[i].Activate();
		}
	}
	public static void DeactivateAllTokens()
	{
		active = false;
		for (int i = 0; i < allTokens.Count; i++)
		{
			allTokens[i].Deactivate();
		}
	}
	private void SetVelocity()
	{
		m_SetStartingVelocity = true;
	}
	public void UnSetVelocity()
	{
		if (!m_resetting)
		{
			m_SetStartingVelocity = false;
		}
	}
	private void ResetTokens()
	{
		transform.position = startPosition;
		m_Rigidbody.isKinematic = true;
		m_renderer.enabled = false;
	}
	public void LoopTokens()
	{
		if (active)
		{
			global::CoroutineManager.FireCoroutine<global::SortingTubeTokenMovement>(WaitForRespawn(), global::CoroutineManager.GameState.kIngame);
		}
	}
	private global::System.Collections.IEnumerator WaitForRespawn()
	{
		if (m_resetting)
		{
			yield break;
		}
		m_resetting = true;
		m_collider.enabled = false;
		m_Rigidbody.isKinematic = true;
		m_renderer.enabled = false;
		m_SetStartingVelocity = false;
		while (hold)
		{
			yield return false;
		}
		yield return new WaitForSeconds(UnityEngine.Random.Range(m_minWait, m_maxWait));
		newPosition = m_basePosition;
		newPosition.x += UnityEngine.Random.Range(m_minVariance.x, m_maxVariance.x);
		newPosition.y += UnityEngine.Random.Range(m_minVariance.y, m_maxVariance.y);
		newPosition.z += UnityEngine.Random.Range(m_minVariance.z, m_maxVariance.z);
		transform.position = newPosition;
		transform.localRotation = Quaternion.Euler(m_Rotation);
		m_Rigidbody.useGravity = m_startingGravity;
		m_SetStartingVelocity = m_startingVelocity;
		m_Rigidbody.velocity = Vector3.zero;
		m_Rigidbody.isKinematic = false;
		m_collider.enabled = true;
		if (m_Rigidbody.useGravity)
		{
			m_Rigidbody.AddForce(m_Velocity, ForceMode.Impulse);
		}
		m_renderer.enabled = true;
		m_resetting = false;
		yield return true;
	}
	public void ToggleGravity(bool direction)
	{
		UnSetVelocity();
		m_Rigidbody.useGravity = direction;
	}
}
