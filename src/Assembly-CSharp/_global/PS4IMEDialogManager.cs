// PS4 native layer replaced by a managed no-op stand-in (desktop port).
public class PS4IMEDialogManager : global::KnowledgeIsPower.Singleton<global::PS4IMEDialogManager>
{
	private string m_PreviousMessage;
	[global::UnityEngine.SerializeField]
	private int m_MaxTextLength;
	[global::UnityEngine.SerializeField]
	private float m_XPosition;
	[global::UnityEngine.SerializeField]
	private float m_YPosition;
	public bool m_DialogBoxOpen;
	public string m_UserInputText;
	private global::System.IntPtr p_NativeString;
	public PS4IMEDialogManager() { }
	private void Awake() { base.Awake(this); }
	public void SetPreviousMessage(string message) { }
	public void ShowImeDialogBox(string dialogTitle, string dialogPlaceholderText) { }
	private void Update() { }
	public bool GetDialogOpen() { return default; }
	private void OnDestroy() { }
	private void OnApplicationQuit() { }
}
