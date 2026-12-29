using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class OnlineAudioClips : global::Wish.Core.Singleton<global::OnlineAudioClips>
{
	public int maxEncodedClipSizeBytes = 65536;
	public int numEncodedClipBuffers = 20;
	public global::UnityEngine.TextAsset TEST_AudioClip;
	public global::AudioCodec TEST_AudioClip_format = global::AudioCodec.Opus;
	public global::Wish.Core.OpusCodec opusCodec;
	public static bool s_localEcho = true;
	private float m_clipStopTime;
	private const int s_bytesPerSec = 96000;
	private const float s_timeBetweenClipsSec = 1.5f;
	private global::OnlineAudioClips.ReceivedClip m_decodedClip = new global::OnlineAudioClips.ReceivedClip();
	private bool m_haveDecodedClip;
	private bool m_currentlyDecodingClip;
	private global::System.Collections.Generic.Queue<global::OnlineAudioClips.ReceivedClip> m_encodedClips = new global::System.Collections.Generic.Queue<global::OnlineAudioClips.ReceivedClip>();
	private global::Wish.Core.TypeFactory m_receivedClipFactory = new global::Wish.Core.TypeFactory();
	private bool m_isPlayingClip;
	private string m_playingStr = string.Empty;
	private const int s_waveformGraphSize = 200;
	private global::OnlineAudioClips.ReceivedClip m_priorityClip;
	private bool m_triggerNotifications = true;
	private global::System.Text.StringBuilder m_sb = new global::System.Text.StringBuilder();
	public OnlineAudioClips()
	{
	}
	public void TEST_PlayAudioClip()
	{
		CacheEncodedClip(TEST_AudioClip.bytes, TEST_AudioClip.bytes.Length, "playerUID", TEST_AudioClip_format);
		if (!global::OnlineLookup.Manager.IsOnlineGameActive)
		{
			return;
		}
		global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
		global::OnlineLookup.Manager.GetPeerUIDs(list, true);
		string clientPlayerUID = "FAKECLIENTUID";
		if (global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount() > 0)
		{
			clientPlayerUID = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(0).UID;
		}
		for (int i = 0; i < list.Count; i++)
		{
			global::OnlineContentSend.Instance.StartContentTransfer_OnlineClientAudioClip(TEST_AudioClip.bytes, TEST_AudioClip.bytes.Length, list[i], clientPlayerUID, TEST_AudioClip_format);
		}
	}
	public void PlayClip(byte[] audioData, int dataOffset, int dataSize)
	{
		if (m_priorityClip != null)
		{
			m_receivedClipFactory.ReturnMember(m_priorityClip);
		}
		global::OnlineAudioClips.ReceivedClip member = m_receivedClipFactory.GetMember<global::OnlineAudioClips.ReceivedClip>();
		global::System.Array.Copy(audioData, dataOffset, member.data, 0, dataSize);
		member.dataSize = dataSize;
		member.codec = global::AudioCodec.Opus;
		member.playerUID = string.Empty;
		m_priorityClip = member;
		m_triggerNotifications = false;
		DoStopClip();
	}
	private void Awake()
	{
		Awake(this);
		m_receivedClipFactory.AddPool<global::OnlineAudioClips.ReceivedClip>(numEncodedClipBuffers);
		for (int i = 0; i < numEncodedClipBuffers; i++)
		{
			global::OnlineAudioClips.ReceivedClip member = m_receivedClipFactory.GetMember<global::OnlineAudioClips.ReceivedClip>();
			member.data = new byte[maxEncodedClipSizeBytes];
			m_encodedClips.Enqueue(member);
		}
		while (m_encodedClips.Count > 0)
		{
			m_receivedClipFactory.ReturnMember(m_encodedClips.Dequeue());
		}
	}
	public void CacheEncodedClip(byte[] encodedClip, int dataSize, string playerUID, global::AudioCodec codec)
	{
		global::OnlineAudioClips.ReceivedClip member = m_receivedClipFactory.GetMember<global::OnlineAudioClips.ReceivedClip>();
		if (member.data == null || member.data.Length < dataSize)
		{
			member.data = new byte[maxEncodedClipSizeBytes];
		}
		global::System.Array.Copy(encodedClip, member.data, dataSize);
		member.dataSize = dataSize;
		member.playerUID = playerUID;
		member.codec = codec;
		m_encodedClips.Enqueue(member);
		if (OnClipReceived != null)
		{
			OnClipReceived(playerUID, encodedClip, dataSize);
		}
	}
	public bool GetCanStartNewClip()
	{
		return m_haveDecodedClip && !m_isPlayingClip;
	}
	public float PlayDecodedClip()
	{
		global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
		stringBuilder.Append("AUDIO: ");
		global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, m_decodedClip.playerUID);
		if (client != null)
		{
			if (client.player != null)
			{
				stringBuilder.Append(client.player.Name).Append(" ");
			}
			if (client.netProperties != null)
			{
				stringBuilder.Append(client.netProperties.PSNAccountParent).Append(" ");
			}
		}
		m_playingStr = stringBuilder.ToString();
		float num = (float)m_decodedClip.dataSize / 96000f;
		m_haveDecodedClip = false;
		m_clipStopTime = Time.realtimeSinceStartup + num + 1.5f;
		m_isPlayingClip = true;
		TurnOnIcon(m_decodedClip.playerUID);
		if (OnPlayClip != null)
		{
			OnPlayClip(num);
		}
		return num;
	}
	public bool GetIsAudioClipPlaying()
	{
		return m_isPlayingClip;
	}
	private void Start()
	{
		opusCodec.OnDecodeFinished += OnOpusDecodeFinished;
	}
	private void Update()
	{
		if (!m_haveDecodedClip && !m_currentlyDecodingClip)
		{
			StartDecode();
		}
		if (m_isPlayingClip && m_clipStopTime < Time.realtimeSinceStartup)
		{
			DoStopClip();
			m_triggerNotifications = true;
		}
	}
	public void StopAudioClip()
	{
		if (m_isPlayingClip)
		{
			if (m_priorityClip != null)
			{
				m_receivedClipFactory.ReturnMember(m_priorityClip);
			}
			DoStopClip();
		}
	}
	private void DoStopClip()
	{
		if (m_isPlayingClip)
		{
			m_isPlayingClip = false;
			TurnOffIcon();
		}
	}
	private void OnOpusDecodeFinished()
	{
		if (m_decodedClip.data == null || (long)m_decodedClip.data.Length < opusCodec.DecodedSizeBytes)
		{
			m_decodedClip.data = new byte[opusCodec.DecodedSizeBytes];
		}
		global::System.Array.Copy(opusCodec.Data, m_decodedClip.data, opusCodec.DecodedSizeBytes);
		m_decodedClip.dataSize = (int)opusCodec.DecodedSizeBytes;
		m_currentlyDecodingClip = false;
		m_haveDecodedClip = m_priorityClip == null;
	}
	private void StartDecode()
	{
		if (opusCodec.Busy)
		{
			return;
		}
		if (!opusCodec.DecodeAllowed)
		{
			return;
		}
		global::OnlineAudioClips.ReceivedClip receivedClip;
		if (m_priorityClip != null)
		{
			receivedClip = m_priorityClip;
			m_priorityClip = null;
		}
		else
		{
			if (m_encodedClips.Count <= 0)
			{
				return;
			}
			receivedClip = m_encodedClips.Dequeue();
		}
		if (receivedClip.codec == global::AudioCodec.Opus)
		{
			opusCodec.StartDecode(receivedClip.data, receivedClip.dataSize);
		}
		m_decodedClip.playerUID = receivedClip.playerUID;
		m_receivedClipFactory.ReturnMember(receivedClip);
		m_currentlyDecodingClip = true;
	}
	private void TurnOnIcon(string playerUID)
	{
		global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, playerUID);
		if (client == null || client.netProperties == null)
		{
			return;
		}
		string displayName = global::Wish.PG.ClientsUtil.Instance.GetDisplayName(client.UID);
		string npOnlineIdFromNpAccountId = global::PS4OnlineManager.Instance.GetNpOnlineIdFromNpAccountId(client.netProperties.PSNAccountParent);
		m_sb.Length = 0;
		m_sb.Append(npOnlineIdFromNpAccountId).Append(": ").Append(displayName);
		global::KnowledgeIsPower.Singleton<global::NotificationFactory>.Instance.FireNotification<global::AudioNotification>(m_sb.ToString(), string.Empty);
	}
	private void TurnOffIcon()
	{
		global::NotificationManager.m_TerminateNotification = true;
	}
	public void DumpInfoToTTY()
	{
	}
	public event global::OnlineAudioClips.ClipReceivedDelegate OnClipReceived;
	public event global::OnlineAudioClips.PlayClipDelegate OnPlayClip;

	public delegate void ClipReceivedDelegate(string uid, byte[] clipData, int dataSize);

	public delegate void PlayClipDelegate(float lengthSec);

	private sealed class ReceivedClip : object, global::Wish.Core.IPoolItem
	{
		public byte[] data;
		public int dataSize;
		public string playerUID = string.Empty;
		public global::AudioCodec codec = global::AudioCodec.Opus;
		public ReceivedClip()
		{
		}
		public void Reset()
		{
			dataSize = 0;
			playerUID = string.Empty;
			codec = global::AudioCodec.Opus;
		}
	}
}
