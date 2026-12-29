// translated from IL2CPP pseudocode
[global::System.Serializable]
public class TimerValue : object
{
	[global::UnityEngine.SerializeField]
	private string m_audioFile;
	[global::UnityEngine.SerializeField]
	private int m_timestamp;
	public TimerValue()
	{
		m_audioFile = string.Empty;
	}
	public string AudioFile
	{
		get
		{
			return m_audioFile;
		}
	}
	public int Timestamp
	{
		get
		{
			return m_timestamp;
		}
	}
}
