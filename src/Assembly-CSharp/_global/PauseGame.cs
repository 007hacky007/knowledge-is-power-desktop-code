using System;
using System.Collections.Generic;
using UnityEngine;

public class PauseGame : global::KnowledgeIsPower.Singleton<global::PauseGame>
{
	private bool m_Paused;
	private bool m_CanPause;
	private bool m_pauseRequested;
	private global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Type> m_pauseTypeMap;
	private global::System.Collections.Generic.Dictionary<global::UnityEngine.Component, global::PauseGame.IPauseStateInfo> m_pausableComponents;
	public global::PauseGame.OnPauseDelegate OnPause;
	public global::PauseGame.OnResumeDelegate OnResume;
	public PauseGame()
	{
		m_pauseTypeMap = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Type>(10);
		m_pauseTypeMap.Add(typeof(global::UnityEngine.Animation), typeof(global::PauseGame.AnimationPauseInfo));
		m_pauseTypeMap.Add(typeof(global::UnityEngine.Animator), typeof(global::PauseGame.AnimatorPauseInfo));
		m_pausableComponents = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Component, global::PauseGame.IPauseStateInfo>(1000);
	}
	private void Update()
	{
		ProcessPauseRequests();
	}
	public void RequestPause()
	{
		if (m_CanPause && !m_Paused)
		{
			m_pauseRequested = true;
		}
		ProcessPauseRequests();
	}
	public void RegisterPausableComponent<T>(T component) where T : global::UnityEngine.Component
	{
		if (component == null)
		{
			return;
		}
		if (m_pausableComponents.ContainsKey(component))
		{
			m_pausableComponents[component].Pausable = true;
			return;
		}
		global::System.Type key = component.GetType();
		global::System.Type type = m_pauseTypeMap[key];
		global::PauseGame.IPauseStateInfo pauseStateInfo = (global::PauseGame.IPauseStateInfo)global::System.Activator.CreateInstance(type, false);
		if (pauseStateInfo.Register(component))
		{
			m_pausableComponents.Add(component, pauseStateInfo);
		}
	}
	public void UnregisterPausableComponent<T>(T component) where T : global::UnityEngine.Component
	{
		if (component != null && m_pausableComponents.ContainsKey(component))
		{
			m_pausableComponents[component].Pausable = false;
		}
	}
	private void Pause()
	{
		if (m_CanPause && !m_Paused)
		{
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.SendPauseMessageToAll(global::NetworkLibrary.eAction.Pause);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance.PlayAudio("pause_all", 0f);
			m_Paused = true;
			global::KnowledgeIsPower.Singleton<global::CoroutineManager>.Instance.PauseGameStateCoroutines(global::CoroutineManager.GameState.kIngame, true);
			global::KnowledgeIsPower.Singleton<global::DefaultTimer>.Instance.Paused = true;
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.AvatarManager>.Instance.PauseAllAvatars(true);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Host>.Instance.PauseHost(true); // KIP-VERIFY: Host call result lost in decompile; mirrored from UnPause
			global::KnowledgeIsPower.DictionaryExtensions.ForEach<global::UnityEngine.Component, global::PauseGame.IPauseStateInfo>(m_pausableComponents, delegate(global::UnityEngine.Component c, global::PauseGame.IPauseStateInfo p)
			{
				if (p.Pausable)
				{
					p.Pause();
				}
			});
			if (OnPause != null)
			{
				OnPause();
			}
		}
	}
	public void RequestUnpause()
	{
		if (m_Paused)
		{
			m_pauseRequested = false;
		}
		ProcessPauseRequests();
	}
	private void UnPause()
	{
		if (m_Paused)
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.GameAudioManager>.Instance.PlayAudio("resume_all", 0f);
			m_Paused = false;
			global::KnowledgeIsPower.Singleton<global::CoroutineManager>.Instance.PauseGameStateCoroutines(global::CoroutineManager.GameState.kIngame, false);
			global::KnowledgeIsPower.Singleton<global::DefaultTimer>.Instance.Paused = false;
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.AvatarManager>.Instance.PauseAllAvatars(false);
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.Host>.Instance.PauseHost(false);
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.SendPauseMessageToAll(global::NetworkLibrary.eAction.Unpause);
			global::KnowledgeIsPower.DictionaryExtensions.ForEach<global::UnityEngine.Component, global::PauseGame.IPauseStateInfo>(m_pausableComponents, delegate(global::UnityEngine.Component c, global::PauseGame.IPauseStateInfo p)
			{
				if (p.Pausable)
				{
					p.Unpause();
				}
			});
			if (OnResume != null)
			{
				OnResume();
			}
		}
	}
	private void ProcessPauseRequests()
	{
		if (!m_Paused && (m_pauseRequested || global::UnityEngine.PS4.Utility.isInBackgroundExecution || !global::Wish.Core.CommonDialog.GetCanStart()) && !global::OnlineLookup.Manager.IsOnlineGameActive)
		{
			Pause();
		}
		if (m_Paused && !m_pauseRequested && !global::UnityEngine.PS4.Utility.isInBackgroundExecution && global::Wish.Core.CommonDialog.GetCanStart())
		{
			UnPause();
		}
	}
	private void Awake()
	{
		Awake(this);
	}
	public bool Paused
	{
		get
		{
			return m_Paused;
		}
	}
	public bool CanPause
	{
		get
		{
			return m_CanPause;
		}
		set
		{
			m_CanPause = value;
		}
	}

	public delegate void OnPauseDelegate();

	public delegate void OnResumeDelegate();

	private interface IPauseStateInfo
	{
		bool Register(global::UnityEngine.Component component);
		void Pause();
		void Unpause();
		bool Pausable { get; set; }
	}

	private struct AnimationPauseInfo : global::PauseGame.IPauseStateInfo
	{
		private global::System.Collections.Generic.List<float> m_speeds;
		private global::System.Collections.Generic.List<global::UnityEngine.AnimationState> m_states;
		public bool Register(global::UnityEngine.Component component)
		{
			global::UnityEngine.Animation animation = component as global::UnityEngine.Animation;
			if (animation != null)
			{
				int clipCount = animation.GetClipCount();
				if (clipCount != 0)
				{
					Pausable = true;
					m_speeds = new global::System.Collections.Generic.List<float>(clipCount);
					m_states = new global::System.Collections.Generic.List<global::UnityEngine.AnimationState>(clipCount);
					foreach (global::UnityEngine.AnimationState animationState in animation)
					{
						m_speeds.Add(animationState.speed);
						m_states.Add(animationState);
					}
					return true;
				}
			}
			return false;
		}
		public void Pause()
		{
			for (int i = 0; i < m_states.Count; i++)
			{
				m_states[i].speed = 0f;
			}
		}
		public void Unpause()
		{
			for (int i = 0; i < m_states.Count; i++)
			{
				m_states[i].speed = m_speeds[i];
			}
		}
		public bool Pausable { get; set; }
	}

	private struct AnimatorPauseInfo : global::PauseGame.IPauseStateInfo
	{
		private float m_speed;
		private global::UnityEngine.Animator m_animator;
		public bool Register(global::UnityEngine.Component component)
		{
			global::UnityEngine.Animator animator = component as global::UnityEngine.Animator;
			if (animator != null)
			{
				Pausable = true;
				m_speed = animator.speed;
				m_animator = animator;
				return true;
			}
			return false;
		}
		public void Pause()
		{
			m_animator.speed = 0f;
		}
		public void Unpause()
		{
			m_animator.speed = m_speed;
		}
		public bool Pausable { get; set; }
	}
}
