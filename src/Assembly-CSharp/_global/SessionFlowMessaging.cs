using System;
using System.Collections.Generic;
using UnityEngine;

public class SessionFlowMessaging : global::UnityEngine.MonoBehaviour
{
	private static global::SessionFlowMessaging m_instance;
	private global::SessionFlowMessaging.ConfirmationState m_confirmationState;
	private int m_dialogID;
	private global::SessionFlowMessaging.SessionOperation m_queuedOperation;
	private global::SessionFlowMessaging.SessionOperation m_queuedRequest;
	private global::Wish.Core.SceNpPlayTogetherInvitee[] m_playTogetherIDs;
	private int m_numPlayTogetherIDs;
	public SessionFlowMessaging()
	{
		m_dialogID = -1;
		m_playTogetherIDs = new global::Wish.Core.SceNpPlayTogetherInvitee[6];
	}
	public void Awake()
	{
		Instance = this;
	}
	public void OnSetAllowPlayersToChange()
	{
		if (_playerNetworkManager.GetAllowPlayersToChange() && m_confirmationState == global::SessionFlowMessaging.ConfirmationState.Idle && m_queuedOperation != global::SessionFlowMessaging.SessionOperation.None)
		{
			m_confirmationState = global::SessionFlowMessaging.ConfirmationState.WaitingForSession;
			Update_WaitingForSession();
		}
	}
	public void OnConnectionStateChange(global::Wish.Core.PS4SceNetCtl.NetCtlState oldState, global::Wish.Core.PS4SceNetCtl.NetCtlState newState)
	{
		if (oldState == global::Wish.Core.PS4SceNetCtl.NetCtlState.SCE_NET_CTL_EVENT_TYPE_IPOBTAINED && newState != global::Wish.Core.PS4SceNetCtl.NetCtlState.SCE_NET_CTL_EVENT_TYPE_IPOBTAINED)
		{
			DiscardQueuedActions();
		}
	}
	public void OnManuallySignedOut()
	{
		DiscardQueuedActions();
	}
	private void DiscardQueuedActions()
	{
		if (m_queuedOperation != global::SessionFlowMessaging.SessionOperation.None)
		{
			m_queuedOperation = global::SessionFlowMessaging.SessionOperation.None;
		}
		if (m_queuedRequest != global::SessionFlowMessaging.SessionOperation.None)
		{
			m_queuedRequest = global::SessionFlowMessaging.SessionOperation.None;
		}
		if (_msgDialog.IsOpen && m_dialogID >= 0 && _msgDialog.CurrentID == m_dialogID)
		{
			_msgDialog.Close();
		}
		m_confirmationState = global::SessionFlowMessaging.ConfirmationState.Idle;
		m_dialogID = -1;
	}
	public void Update()
	{
		TryProcessQueuedRequest();
		Update_WaitingForSession();
	}
	public void RequestCreateSession()
	{
		DiscardQueuedActions();
		m_queuedRequest = global::SessionFlowMessaging.SessionOperation.CreateSession;
		TryProcessQueuedRequest();
	}
	private void DoRequestCreateSession()
	{
		if (!_playerNetworkManager.GetAllowPlayersToChange())
		{
			RequestOperation(global::SessionFlowMessaging.SessionOperation.CreateSession, "SureYouWantToLeaveGameAndHost", true);
			return;
		}
		if ((!_onlineManager.IsOnlineGameActive || _onlineManager.IsHost) && _clientsUtilGetNumLocalPlayers() < 2)
		{
			ProcessOperation(global::SessionFlowMessaging.SessionOperation.CreateSession);
			return;
		}
		RequestOperation(global::SessionFlowMessaging.SessionOperation.CreateSession, "SureYouWantToHost", true);
	}
	public void RequestInviteFriends()
	{
		DiscardQueuedActions();
		m_queuedRequest = global::SessionFlowMessaging.SessionOperation.InviteFriends;
		TryProcessQueuedRequest();
	}
	private void DoRequestInviteFriends()
	{
		if (!_playerNetworkManager.GetAllowPlayersToChange())
		{
			RequestOperation(global::SessionFlowMessaging.SessionOperation.InviteFriends, "SureYouWantToLeaveGameAndHost", true);
			return;
		}
		if ((!_onlineManager.IsOnlineGameActive || _onlineManager.IsHost) && _clientsUtilGetNumLocalPlayers() < 2)
		{
			ProcessOperation(global::SessionFlowMessaging.SessionOperation.InviteFriends);
			return;
		}
		RequestOperation(global::SessionFlowMessaging.SessionOperation.InviteFriends, "SureYouWantToHost", true);
	}
	private void DoRequestPlayTogether()
	{
		if (!_playerNetworkManager.GetAllowPlayersToChange())
		{
			RequestOperation(global::SessionFlowMessaging.SessionOperation.PlayTogether, "SureYouWantToLeaveGameAndHost", true);
			return;
		}
		if ((!_onlineManager.IsOnlineGameActive || _onlineManager.IsHost) && _clientsUtilGetNumLocalPlayers() < 2)
		{
			ProcessOperation(global::SessionFlowMessaging.SessionOperation.PlayTogether);
			return;
		}
		RequestOperation(global::SessionFlowMessaging.SessionOperation.PlayTogether, "SureYouWantToHost", true);
	}
	private void TryProcessQueuedRequest()
	{
		if (m_queuedRequest != global::SessionFlowMessaging.SessionOperation.None && _ps4Session.Busy && !_ps4Session.LeavingSession)
		{
			_ps4Session.TerminateCoroutine();
		}
		if (!_ps4Session.Busy && !_quitGame.IsQuitting)
		{
			switch (m_queuedRequest)
			{
			case global::SessionFlowMessaging.SessionOperation.CreateSession:
				DoRequestCreateSession();
				break;
			case global::SessionFlowMessaging.SessionOperation.JoinSession:
				DoRequestJoinSession();
				break;
			case global::SessionFlowMessaging.SessionOperation.InviteFriends:
				DoRequestInviteFriends();
				break;
			case global::SessionFlowMessaging.SessionOperation.PlayTogether:
				DoRequestPlayTogether();
				break;
			case global::SessionFlowMessaging.SessionOperation.DEBUG_AutoJoin:
				DEBUG_DoRequestAutoJoin();
				break;
			}
			m_queuedRequest = global::SessionFlowMessaging.SessionOperation.None;
		}
	}
	public void OnInvitationDataReceived()
	{
		DiscardQueuedActions();
		m_queuedRequest = global::SessionFlowMessaging.SessionOperation.JoinSession;
		TryProcessQueuedRequest();
	}
	public void OnPlayTogether(global::Wish.Core.SceNpPlayTogetherInvitee[] ids, int numIDs)
	{
		DiscardQueuedActions();
		m_queuedRequest = global::SessionFlowMessaging.SessionOperation.PlayTogether;
		global::System.Array.Copy(ids, m_playTogetherIDs, numIDs);
		m_numPlayTogetherIDs = numIDs;
		TryProcessQueuedRequest();
	}
	private void DoRequestJoinSession()
	{
		string msgStringKey;
		if (!_playerNetworkManager.GetAllowPlayersToChange())
		{
			msgStringKey = "SureYouWantToLeaveGameAndJoin";
		}
		else
		{
			if (_clientsUtilGetNumLocalPlayers() < 2 && !_onlineManager.IsOnlineGameActive)
			{
				ProcessOperation(global::SessionFlowMessaging.SessionOperation.JoinSession);
				return;
			}
			msgStringKey = "SureYouWantToJoin";
		}
		RequestOperation(global::SessionFlowMessaging.SessionOperation.JoinSession, msgStringKey, true);
	}
	private void DEBUG_DoRequestAutoJoin()
	{
		string msgStringKey;
		if (!_playerNetworkManager.GetAllowPlayersToChange())
		{
			msgStringKey = "SureYouWantToLeaveGameAndJoin";
		}
		else
		{
			if (_clientsUtilGetNumLocalPlayers() < 2 && !_onlineManager.IsOnlineGameActive)
			{
				ProcessOperation(global::SessionFlowMessaging.SessionOperation.DEBUG_AutoJoin);
				return;
			}
			msgStringKey = "SureYouWantToJoin";
		}
		RequestOperation(global::SessionFlowMessaging.SessionOperation.DEBUG_AutoJoin, msgStringKey, true);
	}
	private void RequestOperation(global::SessionFlowMessaging.SessionOperation op, string msgStringKey, bool requireMsg)
	{
		if (!requireMsg)
		{
			ProcessOperation(op);
			return;
		}
		if (m_confirmationState == global::SessionFlowMessaging.ConfirmationState.WaitingForUserConfirmation)
		{
			if (m_queuedOperation != op)
			{
				_msgDialog.Close();
				m_dialogID = _msgDialog.Enqueue_Open_User_Msg(_localisationGetString(msgStringKey), global::Wish.Core.MsgDialog.ButtonType.OKCancel);
				m_confirmationState = global::SessionFlowMessaging.ConfirmationState.WaitingForUserConfirmation;
			}
		}
		else if (m_confirmationState == global::SessionFlowMessaging.ConfirmationState.Idle)
		{
			m_dialogID = _msgDialog.Enqueue_Open_User_Msg(_localisationGetString(msgStringKey), global::Wish.Core.MsgDialog.ButtonType.OKCancel);
			m_confirmationState = global::SessionFlowMessaging.ConfirmationState.WaitingForUserConfirmation;
		}
		m_queuedOperation = op;
	}
	public void OnDialogFinished(int dialogID, global::Wish.Core.MsgDialog.DialogResult dialogResult, global::Wish.Core.MsgDialog.ButtonID buttonID)
	{
		if (m_dialogID == dialogID)
		{
			if (buttonID == global::Wish.Core.MsgDialog.ButtonID.OK)
			{
				if (m_confirmationState == global::SessionFlowMessaging.ConfirmationState.WaitingForUserConfirmation)
				{
					m_confirmationState = global::SessionFlowMessaging.ConfirmationState.WaitingForSession;
					Update_WaitingForSession();
				}
			}
			else
			{
				m_queuedOperation = global::SessionFlowMessaging.SessionOperation.None;
			}
			m_confirmationState = global::SessionFlowMessaging.ConfirmationState.Idle;
			m_dialogID = -1;
		}
	}
	private void Update_WaitingForSession()
	{
		if (!_ps4Session.Busy && m_confirmationState == global::SessionFlowMessaging.ConfirmationState.WaitingForSession && m_queuedOperation != global::SessionFlowMessaging.SessionOperation.None)
		{
			_onlineManager.ManualLeave = true;
			ProcessQueuedOperation();
		}
	}
	private void ProcessQueuedOperation()
	{
		if (!_playerNetworkManager.GetAllowPlayersToChange())
		{
			if (!_quitGame.IsQuitting)
			{
				if (OnTriggeredQuit != null)
				{
					OnTriggeredQuit(m_queuedOperation);
				}
				_quitGame.StartQuitNextUpdate(true);
			}
		}
		else
		{
			ProcessOperation(m_queuedOperation);
			m_queuedOperation = global::SessionFlowMessaging.SessionOperation.None;
		}
	}
	private void ProcessOperation(global::SessionFlowMessaging.SessionOperation op)
	{
		switch (op)
		{
		case global::SessionFlowMessaging.SessionOperation.CreateSession:
			_ps4Session.CreateSession();
			break;
		case global::SessionFlowMessaging.SessionOperation.JoinSession:
			_ps4InvitationManager.JoinSession();
			break;
		case global::SessionFlowMessaging.SessionOperation.InviteFriends:
			_ps4Session.InviteFriends();
			break;
		case global::SessionFlowMessaging.SessionOperation.PlayTogether:
			_ps4Session.CreateAndAutoInvite(m_playTogetherIDs, m_numPlayTogetherIDs);
			break;
		case global::SessionFlowMessaging.SessionOperation.DEBUG_AutoJoin:
			_ps4Session.DEBUG_AutoJoin();
			break;
		}
		m_confirmationState = global::SessionFlowMessaging.ConfirmationState.Idle;
	}
	public static global::SessionFlowMessaging Instance
	{
		get
		{
			return m_instance;
		}
		private set
		{
			m_instance = value;
		}
	}
	public global::IPlayerNetworkManager _playerNetworkManager { private get; set; }
	public global::Wish.Core.IMsgDialog _msgDialog { private get; set; }
	public global::Wish.Core.IPS4Session _ps4Session { private get; set; }
	public global::IQuitGame _quitGame { private get; set; }
	public global::Wish.Core.IPS4InvitationManager _ps4InvitationManager { private get; set; }
	public global::Wish.Core.Lookup.GetLocalisedStringDelegate _localisationGetString { private get; set; }
	public global::Wish.Core.IOnlineManager _onlineManager { private get; set; }
	public global::SessionFlowMessaging.ClientsUtilGetNumLocalPlayersDelegate _clientsUtilGetNumLocalPlayers { private get; set; }
	public event global::SessionFlowMessaging.OnTriggeredQuitDelegate OnTriggeredQuit;

	private enum ConfirmationState : int
	{
		Idle = 0,
		WaitingForUserConfirmation = 1,
		WaitingForSession = 2,
	}

	public enum SessionOperation : int
	{
		None = 0,
		CreateSession = 1,
		JoinSession = 2,
		InviteFriends = 3,
		PlayTogether = 4,
		DEBUG_AutoJoin = 5,
	}

	public delegate void OnTriggeredQuitDelegate(global::SessionFlowMessaging.SessionOperation op);

	public delegate int ClientsUtilGetNumLocalPlayersDelegate();
}
