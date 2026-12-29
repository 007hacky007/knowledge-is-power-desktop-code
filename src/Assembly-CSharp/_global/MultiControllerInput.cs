// Translated. The PS4 build kept the serialized debug mappings but not the code reading them; the
// lookup tables are rebuilt in Awake. A pad button, its serialized debug key and its KipPort keyboard
// alias act as one combined button (see Port/Input/PortPadKeyboard.cs).
public class MultiControllerInput : global::KnowledgeIsPower.Singleton<global::MultiControllerInput>
{
	[global::UnityEngine.SerializeField]
	private global::MultiControllerInput.KeycodeDebugMapping[] m_debugControlMappings;
	[global::UnityEngine.SerializeField]
	private global::MultiControllerInput.AxisDebugMapping[] m_debugAxisMappings;
	private global::System.Collections.Generic.Dictionary<global::UnityEngine.KeyCode, global::UnityEngine.KeyCode> m_debugKeycodes = new global::System.Collections.Generic.Dictionary<global::UnityEngine.KeyCode, global::UnityEngine.KeyCode>(global::System.Collections.Generic.EqualityComparer<global::UnityEngine.KeyCode>.Default);
	private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.KeyCode> m_debugAxisPositive = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.KeyCode>();
	private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.KeyCode> m_debugAxisNegative = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.KeyCode>();
	public MultiControllerInput() { }
	private void Awake()
	{
		base.Awake(this);
		m_debugKeycodes.Clear();
		m_debugAxisPositive.Clear();
		m_debugAxisNegative.Clear();
		if (m_debugControlMappings != null)
		{
			foreach (KeycodeDebugMapping m in m_debugControlMappings)
			{
				if (m != null && m.debugKey != global::UnityEngine.KeyCode.None)
				{
					m_debugKeycodes[m.requiredKey] = m.debugKey;
				}
			}
		}
		if (m_debugAxisMappings != null)
		{
			foreach (AxisDebugMapping m2 in m_debugAxisMappings)
			{
				if (m2 != null && m2.requiredAxis != null)
				{
					m_debugAxisPositive[m2.requiredAxis] = m2.debugKeyPositive;
					m_debugAxisNegative[m2.requiredAxis] = m2.debugKeyNegative;
				}
			}
		}
	}
	// the key a JoystickButtonN / Joystick1ButtonN mapping stands for, either spelling
	private bool TryDebugKey(global::UnityEngine.KeyCode key, out global::UnityEngine.KeyCode debug)
	{
		if (m_debugKeycodes.TryGetValue(key, out debug))
		{
			return true;
		}
		int pad = global::KipPort.PortPadKeyboard.PadButton(key);
		if (pad >= 0)
		{
			if (m_debugKeycodes.TryGetValue(global::UnityEngine.KeyCode.Joystick1Button0 + pad, out debug))
			{
				return true;
			}
			if (m_debugKeycodes.TryGetValue(global::UnityEngine.KeyCode.JoystickButton0 + pad, out debug))
			{
				return true;
			}
		}
		return false;
	}
	public bool GetKeyUp(global::UnityEngine.KeyCode buttonKeycode)
	{
		// the global Input shim adds the keyboard aliases of the pad button
		bool up = Input.GetKeyUp(buttonKeycode);
		if (!up && TryDebugKey(buttonKeycode, out var debug))
		{
			up = Input.GetKeyUp(debug) && !Input.GetKey(buttonKeycode);
		}
		return up;
	}
	public bool GetKeyDown(global::UnityEngine.KeyCode buttonKeycode)
	{
		bool down = Input.GetKeyDown(buttonKeycode);
		if (!down && TryDebugKey(buttonKeycode, out var debug))
		{
			down = Input.GetKeyDown(debug) && !Input.GetKey(buttonKeycode);
		}
		return down;
	}
	public bool GetKey(global::UnityEngine.KeyCode buttonKeycode)
	{
		bool held = Input.GetKey(buttonKeycode);
		if (!held && TryDebugKey(buttonKeycode, out var debug))
		{
			held = Input.GetKey(debug);
		}
		return held;
	}
	public float GetCombinedAxis(string axisName, string secondAxis, bool flipA, bool flipB)
	{
		float axis = global::UnityEngine.Input.GetAxis(axisName);
		float num = (flipA ? -1f : 1f);
		float axis2 = global::UnityEngine.Input.GetAxis(secondAxis);
		float num2 = (flipB ? -1f : 1f);
		return num * axis + num2 * axis2;
	}
	public float GetAxis(string axisName)
	{
		// a held keyboard key gives a raw -1 / +1; with none held the pad axis is returned
		bool positive = false;
		bool negative = false;
		if (axisName != null)
		{
			if (m_debugAxisPositive.TryGetValue(axisName, out var pos) && pos != global::UnityEngine.KeyCode.None)
			{
				positive = Input.GetKey(pos);
			}
			if (m_debugAxisNegative.TryGetValue(axisName, out var neg) && neg != global::UnityEngine.KeyCode.None)
			{
				negative = Input.GetKey(neg);
			}
			System.Func<global::UnityEngine.KeyCode, bool> held = (global::UnityEngine.KeyCode k) => global::UnityEngine.Input.GetKey(k);
			positive |= global::KipPort.PortPadKeyboard.AxisHeld(axisName, positive: true, held);
			negative |= global::KipPort.PortPadKeyboard.AxisHeld(axisName, positive: false, held);
		}
		if (positive != negative)
		{
			return positive ? 1f : (-1f);
		}
		return global::UnityEngine.Input.GetAxis(axisName);
	}

	[global::System.Serializable]
	private class KeycodeDebugMapping : object
	{
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.KeyCode requiredKey;
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.KeyCode debugKey;
		public KeycodeDebugMapping() { }
	}

	[global::System.Serializable]
	private class AxisDebugMapping : object
	{
		[global::UnityEngine.SerializeField]
		public string requiredAxis;
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.KeyCode debugKeyPositive;
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.KeyCode debugKeyNegative;
		public AxisDebugMapping() { }
	}
}
