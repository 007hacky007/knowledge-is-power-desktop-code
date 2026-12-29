namespace KnowledgeIsPower
{
	public class DebugInputState : object
	{
		public bool up;
		public bool down;
		public bool right;
		public bool left;
		public bool cross;
		public bool square;
		public bool triangle;
		public bool circle;
		public bool pageUp;
		public bool pageDown;
		public bool escape;
		private bool m_RefreshDPadUpdate;
		public DebugInputState() { }
		public void GetInput()
		{
			float num = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetAxis("PS3DPadVert");
			if (num == 0f)
			{
				num = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetAxis("PS4LeftStickY");
			}
			float num2 = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetAxis("PS3DPadHoriz");
			if (num2 == 0f)
			{
				num2 = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetAxis("PS4LeftStickX");
			}
			up = 0.8f < num;
			down = num < -0.8f;
			right = 0.8f < num2;
			left = num2 < -0.8f;
			bool refreshDPadUpdate = m_RefreshDPadUpdate;
			if (num > 0.8f)
			{
				if (!refreshDPadUpdate)
				{
					up = false;
				}
				else
				{
					m_RefreshDPadUpdate = false;
				}
			}
			else if (num < -0.8f)
			{
				if (!refreshDPadUpdate)
				{
					down = false;
				}
				else
				{
					m_RefreshDPadUpdate = false;
				}
			}
			else if (num2 > 0.8f)
			{
				if (!refreshDPadUpdate)
				{
					right = false;
				}
				m_RefreshDPadUpdate = false;
			}
			else if (num2 < -0.8f)
			{
				if (!refreshDPadUpdate)
				{
					left = false;
				}
				else
				{
					m_RefreshDPadUpdate = false;
				}
			}
			else if (!refreshDPadUpdate)
			{
				m_RefreshDPadUpdate = true;
			}
			cross = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetKeyUp(global::UnityEngine.KeyCode.Joystick1Button0);
			square = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetKeyUp(global::UnityEngine.KeyCode.Joystick1Button2);
			triangle = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetKeyUp(global::UnityEngine.KeyCode.Joystick1Button3);
			circle = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetKeyUp(global::UnityEngine.KeyCode.Joystick1Button1);
			escape = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetKeyUp(global::UnityEngine.KeyCode.Escape);
			pageUp = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetKeyUp(global::UnityEngine.KeyCode.Joystick1Button4);
			pageDown = global::KnowledgeIsPower.Singleton<global::MultiControllerInput>.Instance.GetKeyUp(global::UnityEngine.KeyCode.Joystick1Button5);
		}
	}
}
