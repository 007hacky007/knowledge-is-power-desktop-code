// translated from IL2CPP pseudocode
public class JSONRPCReceive : global::UnityEngine.MonoBehaviour
{
	private global::JSONReceive m_jsonReceive;
	public JSONRPCReceive()
	{

	}
	private void Start()
	{
		m_jsonReceive = GetComponent<JSONReceive>();
	}
}
