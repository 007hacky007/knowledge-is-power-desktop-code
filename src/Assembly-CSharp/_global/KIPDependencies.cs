// translated from IL2CPP pseudocode
public class KIPDependencies : global::UnityEngine.MonoBehaviour
{
	public KIPDependencies() { }

	private void Awake()
	{
		if (!global::KipPort.PortSeed.Active) global::UnityEngine.Random.InitState(global::System.DateTime.Now.Millisecond); // KIP-DEBUG: -portSeed keeps the seeded state
		global::UnityEngine.GameObject onlinePrefab = global::UnityEngine.GameObject.Find("Online_PREFAB");
		global::UnityEngine.GameObject questionDataPrefab = global::UnityEngine.GameObject.Find("QuestionData_Prefab");
		global::UnityEngine.GameObject networkPrefab = global::UnityEngine.GameObject.Find("Network_PREFAB");
		global::UnityEngine.GameObject gameMemorySaveObject = global::UnityEngine.GameObject.Find("GameMemorySave");
		global::UnityEngine.GameObject playerManagerObject = global::UnityEngine.GameObject.Find("PlayerManager");
		global::UnityEngine.GameObject gameFlowObject = global::UnityEngine.GameObject.Find("GameFlow");
		global::UnityEngine.GameObject audioPrefab = global::UnityEngine.GameObject.Find("WwiseAudioManager_PREFAB");
		global::UnityEngine.GameObject psnOnlineObject = global::UnityEngine.GameObject.Find("PSN_Online");
		global::UnityEngine.GameObject systemPrefab = global::UnityEngine.GameObject.Find("System_PREFAB");
		global::UnityEngine.GameObject controlPanelPrefab = global::UnityEngine.GameObject.Find("-ControlPanel_PREFAB");
		global::UnityEngine.GameObject gameManagerObject = global::UnityEngine.GameObject.Find("GameManager");
		global::UnityEngine.GameObject roundManagerObject = global::UnityEngine.GameObject.Find("RoundManager");
		global::UnityEngine.GameObject targetClientStateObject = global::UnityEngine.GameObject.Find("TargetClientState");
		global::UnityEngine.GameObject avatarManagerObject = global::UnityEngine.GameObject.Find("AvatarManager");

		global::SessionFlowMessaging sessionFlowMessaging = null;
		global::OnlineJSONReceive onlineJSONReceive = null;
		global::Wish.Core.ConnectionState connectionState = null;
		global::Wish.Core.SignInState signInState = null;
		global::PS4OnlineManager ps4OnlineManager = null;
		global::Wish.Core.OnlineState onlineState = null;
		global::Wish.Core.WebAPIState webAPIState = null;
		global::Wish.Core.PlusState plusState = null;
		global::Wish.Core.IDMapper idMapper = null;
		global::OnlineJSONSend onlineJSONSend = null;
		if (onlinePrefab != null)
		{
			sessionFlowMessaging = onlinePrefab.GetComponent<global::SessionFlowMessaging>();
			onlineJSONReceive = onlinePrefab.GetComponent<global::OnlineJSONReceive>();
			connectionState = onlinePrefab.GetComponent<global::Wish.Core.ConnectionState>();
			signInState = onlinePrefab.GetComponent<global::Wish.Core.SignInState>();
			ps4OnlineManager = onlinePrefab.GetComponent<global::PS4OnlineManager>();
			onlineState = onlinePrefab.GetComponent<global::Wish.Core.OnlineState>();
			webAPIState = onlinePrefab.GetComponent<global::Wish.Core.WebAPIState>();
			plusState = onlinePrefab.GetComponent<global::Wish.Core.PlusState>();
			idMapper = onlinePrefab.GetComponent<global::Wish.Core.IDMapper>();
			onlineJSONSend = onlinePrefab.GetComponent<global::OnlineJSONSend>();
		}
		if (questionDataPrefab != null)
		{
			global::GuestQuestionDetails guestQuestionDetails = questionDataPrefab.GetComponent<global::GuestQuestionDetails>();
		}
		global::JSONReceive jsonReceive = null;
		global::Wish.Core.GameLiveStreaming gameLiveStreaming = null;
		global::MessageFactory messageFactory = null;
		global::JSONSend jsonSend = null;
		global::PS4Wifi ps4Wifi = null;
		global::ClientServerSendQueue clientServerSendQueue = null;
		global::ClientServerContentReceive clientServerContentReceive = null;
		global::Wish.Core.UDPCommsProviderBehaviour udpCommsProviderBehaviour = null;
		global::ResourceRequestHandler resourceRequestHandler = null;
		global::QuizResponseHandler quizResponseHandler = null;
		global::UnityNetworkServer unityNetworkServer = null;
		if (networkPrefab != null)
		{
			jsonReceive = networkPrefab.GetComponent<global::JSONReceive>();
			unityNetworkServer = networkPrefab.GetComponent<global::UnityNetworkServer>();
			quizResponseHandler = networkPrefab.GetComponent<global::QuizResponseHandler>();
			resourceRequestHandler = networkPrefab.GetComponent<global::ResourceRequestHandler>();
			udpCommsProviderBehaviour = networkPrefab.GetComponent<global::Wish.Core.UDPCommsProviderBehaviour>();
			clientServerContentReceive = networkPrefab.GetComponent<global::ClientServerContentReceive>();
			clientServerSendQueue = networkPrefab.GetComponent<global::ClientServerSendQueue>();
			ps4Wifi = networkPrefab.GetComponent<global::PS4Wifi>();
			jsonSend = networkPrefab.GetComponent<global::JSONSend>();
			messageFactory = networkPrefab.GetComponent<global::MessageFactory>();
			gameLiveStreaming = networkPrefab.GetComponent<global::Wish.Core.GameLiveStreaming>();
		}
		if (gameMemorySaveObject != null)
		{
			global::GameMemorySave gameMemorySave = gameMemorySaveObject.GetComponent<global::GameMemorySave>();
		}
		global::Wish.PG.PlayerManager playerManager = null;
		global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager = null;
		global::Wish.PG.Clients clients = null;
		if (playerManagerObject != null)
		{
			playerManager = playerManagerObject.GetComponent<global::Wish.PG.PlayerManager>();
			clients = playerManagerObject.GetComponent<global::Wish.PG.Clients>();
			kipPlayerManager = playerManagerObject.GetComponent<global::KnowledgeIsPower.KIPPlayerManager>();
		}
		global::QuitGame quitGame = null;
		if (gameFlowObject != null)
		{
			global::PauseGame pauseGame = gameFlowObject.GetComponent<global::PauseGame>();
			quitGame = gameFlowObject.GetComponent<global::QuitGame>();
		}
		if (audioPrefab != null)
		{
			global::KnowledgeIsPower.GameAudioManager gameAudioManager = audioPrefab.GetComponent<global::KnowledgeIsPower.GameAudioManager>();
		}
		global::Wish.Core.PS4InvitationManager ps4InvitationManager = null;
		global::PS4Session ps4Session = null;
		global::Wish.Core.FriendListDialog friendListDialog = null;
		if (psnOnlineObject != null)
		{
			ps4InvitationManager = psnOnlineObject.GetComponent<global::Wish.Core.PS4InvitationManager>();
			ps4Session = psnOnlineObject.GetComponent<global::PS4Session>();
			friendListDialog = psnOnlineObject.GetComponent<global::Wish.Core.FriendListDialog>();
		}
		global::Wish.Core.MsgDialog msgDialog = null;
		global::Wish.Core.InvitationDialog invitationDialog = null;
		global::Wish.Core.CommerceDialog commerceDialog = null;
		global::Wish.Core.ErrorDialog errorDialog = null;
		if (systemPrefab != null)
		{
			msgDialog = systemPrefab.GetComponent<global::Wish.Core.MsgDialog>();
			invitationDialog = systemPrefab.GetComponent<global::Wish.Core.InvitationDialog>();
			commerceDialog = systemPrefab.GetComponent<global::Wish.Core.CommerceDialog>();
			errorDialog = systemPrefab.GetComponent<global::Wish.Core.ErrorDialog>();
		}
		global::PlayerNetworkManager playerNetworkManager = null;
		if (controlPanelPrefab != null)
		{
			playerNetworkManager = controlPanelPrefab.GetComponent<global::PlayerNetworkManager>();
		}
		global::Wish.Core.IOnlineManager onlineManager = global::OnlineLookup.Manager;
		if (gameManagerObject != null)
		{
			global::GuestGameDetails guestGameDetails = gameManagerObject.GetComponent<global::GuestGameDetails>();
		}
		if (roundManagerObject != null)
		{
			global::GuestRoundDetails guestRoundDetails = roundManagerObject.GetComponent<global::GuestRoundDetails>();
		}
		global::TargetClientState targetClientState = null;
		global::Wish.PG.ClientJoinRequestManager clientJoinRequestManager = null;
		if (targetClientStateObject != null)
		{
			clientJoinRequestManager = targetClientStateObject.GetComponent<global::Wish.PG.ClientJoinRequestManager>();
			targetClientState = targetClientStateObject.GetComponent<global::TargetClientState>();
		}
		global::KnowledgeIsPower.AvatarManager avatarManager = null;
		if (avatarManagerObject != null)
		{
			avatarManager = avatarManagerObject.GetComponent<global::KnowledgeIsPower.AvatarManager>();
		}

		global::Wish.PG.ClientsUtil clientsUtil = new global::Wish.PG.ClientsUtil();
		global::OnlineManagerCommon onlineManagerCommon = new global::OnlineManagerCommon(jsonReceive, clientsUtil);
		global::KIPProfileManager kipProfileManager = new global::KIPProfileManager();
		onlineManager.OnGuestConnect += kipProfileManager.SendAllClientProfilesToNewGuest;
		global::KIPAvatarMessageQueue kipAvatarMessageQueue = new global::KIPAvatarMessageQueue();
		kipAvatarMessageQueue._avatarManager = avatarManager;
		kipAvatarMessageQueue._clients = clients;
		kipAvatarMessageQueue._kipPlayerManager = kipPlayerManager;
		kipAvatarMessageQueue._onlineManager = onlineManager;
		kipAvatarMessageQueue._onlineJSONSend = onlineJSONSend;
		kipAvatarMessageQueue._messageFactory = messageFactory.Factory;
		global::System.Collections.Generic.List<global::Wish.PG.IProfileManager> allProfileManagers = new global::System.Collections.Generic.List<global::Wish.PG.IProfileManager>();
		allProfileManagers.Add(kipProfileManager);
		allProfileManagers.Add(kipAvatarMessageQueue);
		onlineManager.OnGuestConnect += avatarManager.SendAvatarAssignmentsToNewGuest;
		global::Wish.PG.ClientJoinRequestManager.OnlineGuest onlineGuest = new global::Wish.PG.ClientJoinRequestManager.OnlineGuest(clientJoinRequestManager, onlineManagerCommon, onlineManager, playerManager, playerNetworkManager, clients, quitGame, clientsUtil, unityNetworkServer, allProfileManagers);
		global::Wish.PG.ResourceRequirements resourceRequirements = global::Wish.PG.ResourceRequirements.Instance;
		global::Wish.Core.INetworkHelpers networkHelpers = new global::ProjectNetworkHelpers.KIPHelpers();
		global::Wish.Core.UDPCommsProvider udpCommsProvider = new global::Wish.Core.UDPCommsProvider(networkHelpers);
		global::Wish.Core.PS4MsgDialogImpl ps4MsgDialogImpl = new global::Wish.Core.PS4MsgDialogImpl();
		global::Wish.Core.PS4NpFriendListDialogImpl ps4NpFriendListDialogImpl = new global::Wish.Core.PS4NpFriendListDialogImpl();
		global::Wish.Core.PS4InvitationDialogImpl ps4InvitationDialogImpl = new global::Wish.Core.PS4InvitationDialogImpl();
		global::Wish.Core.PS4SceNetCtlApImpl ps4SceNetCtlApImpl = new global::Wish.Core.PS4SceNetCtlApImpl();
		global::Wish.Core.PS4NpCommerceDialogImpl ps4NpCommerceDialogImpl = new global::Wish.Core.PS4NpCommerceDialogImpl();
		global::Wish.Core.PS4ErrorDialogImpl ps4ErrorDialogImpl = new global::Wish.Core.PS4ErrorDialogImpl();
		global::Wish.PG.GameResources gameResources = global::Wish.PG.GameResources.Instance;
		gameResources.Factory.AddPool<global::Wish.PG.GenericImageDataResource>(36);
		gameResources.Factory.AddPool<global::PictureQuestionAnswerImageResource>(4);
		gameResources.Factory.AddPool<global::PictureQuestionImageResource>(4);
		gameResources.Factory.AddPool<global::PlayerImageResource>(24);
		global::Wish.PG.CJRMWorker cjrmWorker = new global::Wish.PG.CJRMWorker(clients, clientsUtil, udpCommsProvider, playerManager, allProfileManagers);
		onlineJSONReceive.RegisterHandler(new global::KIPOnlineHandler()); // KIP-VERIFY: RegisterHandler assumed to be the wrapper for the inlined m_handlers.Add (JSONReceive pseudocode not available)
		global::KnowledgeIsPower.ClientPowerPlayMessageHandler clientPowerPlayMessageHandler = new global::KnowledgeIsPower.ClientPowerPlayMessageHandler();
		clientPowerPlayMessageHandler._onlineJSONReceive = onlineJSONReceive;
		jsonReceive.RegisterHandler(clientPowerPlayMessageHandler);
		global::KnowledgeIsPower.ClientCategorySelectMessageHandler clientCategorySelectMessageHandler = new global::KnowledgeIsPower.ClientCategorySelectMessageHandler();
		clientCategorySelectMessageHandler._onlineJSONReceive = onlineJSONReceive;
		jsonReceive.RegisterHandler(clientCategorySelectMessageHandler);
		global::KnowledgeIsPower.ClientQuestionAnswerMessageHandler clientQuestionAnswerMessageHandler = new global::KnowledgeIsPower.ClientQuestionAnswerMessageHandler();
		clientQuestionAnswerMessageHandler._onlineJSONReceive = onlineJSONReceive;
		jsonReceive.RegisterHandler(clientQuestionAnswerMessageHandler);
		global::PS4OnlineDataComms.Instance._networkHelpers = networkHelpers;
		if (udpCommsProviderBehaviour != null)
		{
			udpCommsProviderBehaviour._udpCommsProvider = udpCommsProvider;
		}
		if (sessionFlowMessaging != null)
		{
			SetUpDependencies(sessionFlowMessaging, ps4InvitationManager, msgDialog, connectionState, signInState, playerNetworkManager, ps4Session, quitGame, onlineManager);
		}
		if (clientJoinRequestManager != null)
		{
			SetUpDependencies(clientJoinRequestManager, jsonReceive, onlineJSONReceive, onlineManager, onlineGuest, playerNetworkManager, clientsUtil, clients, unityNetworkServer, playerManager, targetClientState, quitGame, global::ResourceMessageSender.Instance, connectionState, signInState, msgDialog, udpCommsProvider, onlineManagerCommon, udpCommsProvider, global::Localisation.GetString, allProfileManagers, cjrmWorker, ps4Session);
		}
		if (ps4OnlineManager != null)
		{
			SetUpDependencies(ps4OnlineManager, onlineManagerCommon, idMapper);
		}
		if (quizResponseHandler != null)
		{
			SetUpDependencies(quizResponseHandler, onlineJSONReceive);
		}
		if (resourceRequestHandler != null)
		{
			SetUpDependencies(resourceRequestHandler, onlineJSONReceive);
		}
		if (ps4Session != null)
		{
			SetUpDependencies(ps4Session, invitationDialog, onlineManagerCommon);
		}
		if (invitationDialog != null)
		{
			SetUpDependencies(invitationDialog, connectionState, signInState, ps4InvitationDialogImpl, msgDialog);
		}
		if (connectionState != null)
		{
			SetUpDependencies(connectionState);
		}
		if (onlineState != null)
		{
			SetUpDependencies(onlineState);
		}
		if (signInState != null)
		{
			SetUpDependencies(signInState);
		}
		if (webAPIState != null)
		{
			SetUpDependencies(webAPIState);
		}
		if (ps4InvitationManager != null)
		{
			SetUpDependencies(ps4InvitationManager, ps4Session);
		}
		if (clientServerContentReceive != null)
		{
			SetUpDependencies(clientServerContentReceive, udpCommsProvider);
		}
		if (clientServerSendQueue != null)
		{
			SetUpDependencies(clientServerSendQueue, udpCommsProvider);
		}
		if (plusState != null)
		{
			SetUpDependencies(plusState, onlineManager);
		}
		if (clients != null)
		{
			clients.AddClientsToFactory<global::KnowledgeIsPower.KIPClient>(6);
		}
		if (ps4Wifi != null)
		{
			SetUpDependencies(ps4Wifi, networkHelpers, gameLiveStreaming, msgDialog, ps4SceNetCtlApImpl, udpCommsProvider);
		}
		global::Wish.Core.CommonDialog._invitationDialog = invitationDialog;
		if (msgDialog != null)
		{
			SetUpDependencies(msgDialog, ps4MsgDialogImpl);
		}
		if (kipPlayerManager != null)
		{
			SetUpDependencies(kipPlayerManager, onlineManager, clientJoinRequestManager);
		}
		if (playerManager != null)
		{
			SetUpDependencies(playerManager, clientsUtil, messageFactory, targetClientState, jsonSend, clients, resourceRequirements, gameResources, playerNetworkManager, onlineManager);
		}
		if (avatarManager != null)
		{
			SetUpDependencies(avatarManager, onlineJSONReceive, onlineManager, clientJoinRequestManager);
		}
		if (friendListDialog != null)
		{
			SetUpDependencies(friendListDialog, ps4NpFriendListDialogImpl, msgDialog);
		}
		if (commerceDialog != null)
		{
			SetUpDependencies(commerceDialog, ps4NpCommerceDialogImpl, msgDialog);
		}
		if (errorDialog != null)
		{
			SetUpDependencies(errorDialog, ps4ErrorDialogImpl, msgDialog);
		}
		if (unityNetworkServer != null)
		{
			SetUpDependencies(unityNetworkServer, udpCommsProvider, connectionState);
		}
	}

	private static void SetUpDependencies(global::SessionFlowMessaging sessionFlowMessaging, global::Wish.Core.PS4InvitationManager ps4InvitationManager, global::Wish.Core.MsgDialog msgDialog, global::Wish.Core.ConnectionState connectionState, global::Wish.Core.SignInState signInState, global::PlayerNetworkManager playerNetworkManager, global::PS4Session ps4Session, global::QuitGame quitGame, global::Wish.Core.IOnlineManager onlineManager)
	{
		ps4InvitationManager.OnInvitationDataReceived += sessionFlowMessaging.OnInvitationDataReceived;
		msgDialog.OnDialogFinished += sessionFlowMessaging.OnDialogFinished;
		global::Wish.Core.PS4EventManager.OnPlayTogether += sessionFlowMessaging.OnPlayTogether;
		connectionState.OnConnectionStateChange += sessionFlowMessaging.OnConnectionStateChange;
		signInState.OnManuallySignedOut += sessionFlowMessaging.OnManuallySignedOut;
		playerNetworkManager.OnSetAllowPlayersToChange += sessionFlowMessaging.OnSetAllowPlayersToChange;
		sessionFlowMessaging._playerNetworkManager = playerNetworkManager;
		sessionFlowMessaging._msgDialog = msgDialog;
		sessionFlowMessaging._ps4Session = ps4Session;
		sessionFlowMessaging._quitGame = quitGame;
		sessionFlowMessaging._ps4InvitationManager = ps4InvitationManager;
		sessionFlowMessaging._localisationGetString = global::Localisation.GetString;
		sessionFlowMessaging._onlineManager = onlineManager;
		sessionFlowMessaging._clientsUtilGetNumLocalPlayers = global::Wish.PG.ClientsUtil.Instance.GetNumLocalPlayers;
	}

	private static void SetUpDependencies(global::Wish.PG.ClientJoinRequestManager clientJoinRequestManager, global::JSONReceive jsonReceive, global::OnlineJSONReceive onlineJSONReceive, global::Wish.Core.IOnlineManager onlineManager, global::Wish.PG.ClientJoinRequestManager.OnlineGuest onlineGuest, global::PlayerNetworkManager playerNetworkManager, global::Wish.PG.ClientsUtil clientsUtil, global::Wish.PG.Clients clients, global::UnityNetworkServer unityNetworkServer, global::Wish.PG.PlayerManager playerManager, global::TargetClientState targetClientState, global::QuitGame quitGame, global::ResourceMessageSender resourceMessageSender, global::Wish.Core.ConnectionState connectionState, global::Wish.Core.SignInState signInState, global::Wish.Core.MsgDialog msgDialog, global::Wish.Core.IDataCommsProvider dataCommsProvider, global::Wish.Core.IOnlineManagerCommon onlineManagerCommon, global::Wish.Core.IUDPCommsProvider udpCommsProvider, global::Wish.Core.Lookup.GetLocalisedStringDelegate getString, global::System.Collections.Generic.List<global::Wish.PG.IProfileManager> allProfileManagers, global::Wish.PG.CJRMWorker cjrmWorker, global::PS4Session ps4Session)
	{
		jsonReceive.RegisterHandler(clientJoinRequestManager);
		jsonReceive.RegisterSocketAddrHandler(clientJoinRequestManager);
		onlineJSONReceive.RegisterHandler(clientJoinRequestManager);
		clientJoinRequestManager._onlineManager = onlineManager;
		clientJoinRequestManager._onlineGuest = onlineGuest;
		clientJoinRequestManager._clientsUtil = clientsUtil;
		clientJoinRequestManager._clients = clients;
		clientJoinRequestManager._playerNetworkManager = playerNetworkManager;
		clientJoinRequestManager._unityNetworkServer = unityNetworkServer;
		clientJoinRequestManager._playerManager = playerManager;
		clientJoinRequestManager._targetClientState = targetClientState;
		clientJoinRequestManager._onlineJSONReceive = onlineJSONReceive;
		clientJoinRequestManager._quitGame = quitGame;
		clientJoinRequestManager._resourceMessageSender = resourceMessageSender;
		clientJoinRequestManager._connectionState = connectionState;
		clientJoinRequestManager._signInState = signInState;
		clientJoinRequestManager._msgDialog = msgDialog;
		clientJoinRequestManager._dataCommsProvider = dataCommsProvider;
		clientJoinRequestManager._onlineManagerCommon = onlineManagerCommon;
		clientJoinRequestManager._udpCommsProvider = udpCommsProvider;
		clientJoinRequestManager._localisationGetString = getString;
		for (int i = 0; i < allProfileManagers.Count; i++)
		{
			clientJoinRequestManager._profileManagers.Add(allProfileManagers[i]);
		}
		clientJoinRequestManager._cjrmWorker = cjrmWorker;
		clientJoinRequestManager._ps4Session = ps4Session;
		onlineManager.OnOnlineStateChange += clientJoinRequestManager.OnOnlineStateChange;
		onlineManager.OnHostDisconnect += clientJoinRequestManager.OnlineGameQuit;
		onlineManager.OnSessionClosed += clientJoinRequestManager.OnlineGameQuit;
		onlineManager.OnAllPeersDisconnect += clientJoinRequestManager.OnlineGameQuit;
		playerNetworkManager.OnSetAllowPlayersToChange += clientJoinRequestManager.OnSetAllowPlayersToChange;
	}

	private static void SetUpDependencies(global::PS4OnlineManager ps4OnlineManager, global::OnlineManagerCommon onlineManagerCommon, global::Wish.Core.IDMapper idMapper)
	{
		ps4OnlineManager._commonManager = onlineManagerCommon;
		ps4OnlineManager._idMapper = idMapper;
	}

	private static void SetUpDependencies(global::QuizResponseHandler quizResponseHandler, global::OnlineJSONReceive onlineJSONReceive)
	{
		quizResponseHandler._onlineJSONReceive = onlineJSONReceive;
	}

	private static void SetUpDependencies(global::ResourceRequestHandler resourceRequestHandler, global::OnlineJSONReceive onlineJSONReceive)
	{
		resourceRequestHandler._onlineJSONReceive = onlineJSONReceive;
	}

	private static void SetUpDependencies(global::PS4Session ps4Session, global::Wish.Core.InvitationDialog invitationDialog, global::OnlineManagerCommon onlineManagerCommon)
	{
		ps4Session._invitationDialog = invitationDialog;
		onlineManagerCommon.OnKicked += ps4Session.OnKicked;
	}

	private static void SetUpDependencies(global::Wish.Core.InvitationDialog invitationDialog, global::Wish.Core.ConnectionState connectionState, global::Wish.Core.SignInState signInState, global::Wish.Core.PS4InvitationDialogImpl ps4InvitationDialogImpl, global::Wish.Core.MsgDialog msgDialog)
	{
		connectionState.OnConnectionStateChange += invitationDialog.OnConnectionStateChange;
		signInState.OnManuallySignedOut += invitationDialog.OnManuallySignedOut;
		invitationDialog._ps4InvitationDialogImpl = ps4InvitationDialogImpl;
		invitationDialog._commonDialogGetCanStart = global::Wish.Core.CommonDialog.GetCanStart;
		invitationDialog._msgDialog = msgDialog;
	}

	private static void SetUpDependencies(global::Wish.Core.ConnectionState connectionState)
	{
		connectionState._getLocalisedString = global::Localisation.GetString;
	}

	private static void SetUpDependencies(global::Wish.Core.OnlineState onlineState)
	{
		onlineState._getLocalisedString = global::Localisation.GetString;
	}

	private static void SetUpDependencies(global::Wish.Core.SignInState signInState)
	{
		signInState._getLocalisedString = global::Localisation.GetString;
	}

	private static void SetUpDependencies(global::Wish.Core.WebAPIState webAPIState)
	{
		webAPIState._getLocalisedString = global::Localisation.GetString;
	}

	private static void SetUpDependencies(global::Wish.Core.PS4InvitationManager ps4InvitationManager, global::PS4Session ps4Session)
	{
		ps4InvitationManager._ps4Session = ps4Session;
	}

	private static void SetUpDependencies(global::ClientServerContentReceive clientServerContentReceive, global::Wish.Core.UDPCommsProvider udpCommsProvider)
	{
		clientServerContentReceive._udpCommsProvider = udpCommsProvider;
	}

	private static void SetUpDependencies(global::ClientServerSendQueue clientServerSendQueue, global::Wish.Core.IDataCommsProvider dataCommsProvider)
	{
		clientServerSendQueue._dataCommsProvider = dataCommsProvider;
	}

	private static void SetUpDependencies(global::Wish.Core.PlusState plusState, global::Wish.Core.IOnlineManager onlineManager)
	{
		plusState._onlineManager = onlineManager;
	}

	private static void SetUpDependencies(global::PS4Wifi ps4Wifi, global::Wish.Core.INetworkHelpers networkHelpers, global::Wish.Core.GameLiveStreaming gameLiveStreaming, global::Wish.Core.MsgDialog msgDialog, global::Wish.Core.IPS4SceNetCtlApImpl ps4SceNetCtlApImpl, global::Wish.Core.UDPCommsProvider udpCommsProvider)
	{
		ps4Wifi._networkHelpers = networkHelpers;
		ps4Wifi._gameLiveStreaming = gameLiveStreaming;
		ps4Wifi._msgDialog = msgDialog;
		ps4Wifi._commonDialogGetCanStart = global::Wish.Core.CommonDialog.GetCanStart;
		ps4Wifi._ps4SceNetCtlApImpl = ps4SceNetCtlApImpl;
		ps4Wifi.OnActiveChanged += udpCommsProvider.SetAllConnectionDeathTimesNearZero;
	}

	private static void SetUpDependencies(global::Wish.Core.MsgDialog msgDialog, global::Wish.Core.PS4MsgDialogImpl ps4MsgDialogImpl)
	{
		msgDialog._ps4MsgDialogImpl = ps4MsgDialogImpl;
		msgDialog._commonDialogGetCanStart = global::Wish.Core.CommonDialog.GetCanStart;
	}

	private static void SetUpDependencies(global::KnowledgeIsPower.KIPPlayerManager kipPlayerManager, global::Wish.Core.IOnlineManager onlineManager, global::Wish.PG.ClientJoinRequestManager clientJoinRequestManager)
	{
		onlineManager.OnGuestDisconnect += kipPlayerManager.RemoveClientsOnServer;
		onlineManager.OnPeerGuestDisconnect += kipPlayerManager.RemoveClientsOnServer;
		clientJoinRequestManager.OnClientAboutToBePermanentlyRemoved += kipPlayerManager.RemoveAvatar;
	}

	private static void SetUpDependencies(global::Wish.PG.PlayerManager playerManager)
	{
	}

	private static void SetUpDependencies(global::Wish.PG.PlayerManager playerManager, global::Wish.PG.ClientsUtil clientsUtil, global::MessageFactory messageFactory, global::TargetClientState targetClientState, global::JSONSend jsonSend, global::Wish.PG.Clients clients, global::Wish.PG.ResourceRequirements resourceRequirements, global::Wish.PG.GameResources gameResources, global::PlayerNetworkManager playerNetworkManager, global::Wish.Core.IOnlineManager onlineManager)
	{
		playerManager._clientsUtil = clientsUtil;
		playerManager._messageFactory = messageFactory.Factory;
		playerManager._targetClientState = targetClientState;
		playerManager._jsonSend = jsonSend;
		playerManager._clients = clients;
		playerManager._resourceRequirements = resourceRequirements;
		playerManager._gameResources = gameResources;
		playerManager._playerNetworkManager = playerNetworkManager;
		playerManager._onlineManager = onlineManager;
	}

	private static void SetUpDependencies(global::KnowledgeIsPower.AvatarManager avatarManager, global::OnlineJSONReceive onlineJSONReceive, global::Wish.Core.IOnlineManager onlineManager, global::Wish.PG.ClientJoinRequestManager clientJoinRequestManager)
	{
		avatarManager._onlineJSONReceive = onlineJSONReceive;
		onlineManager.OnOnlineStateChange += avatarManager.OnOnlineStateChange;
		clientJoinRequestManager.OnOnlineGameQuitFinished += avatarManager.SendAvatarStatusMessageToLocalClients;
	}

	private static void SetUpDependencies(global::Wish.Core.FriendListDialog friendListDialog, global::Wish.Core.PS4NpFriendListDialogImpl ps4NpFriendListDialogImpl, global::Wish.Core.MsgDialog msgDialog)
	{
		friendListDialog._ps4NpFriendListDialogImpl = ps4NpFriendListDialogImpl;
		friendListDialog._commonDialogGetCanStart = global::Wish.Core.CommonDialog.GetCanStart;
		friendListDialog._msgDialog = msgDialog;
	}

	private static void SetUpDependencies(global::Wish.Core.CommerceDialog commerceDialog, global::Wish.Core.PS4NpCommerceDialogImpl ps4NpCommerceDialogImpl, global::Wish.Core.MsgDialog msgDialog)
	{
		commerceDialog._ps4NpCommerceDialogImpl = ps4NpCommerceDialogImpl;
		commerceDialog._commonDialogGetCanStart = global::Wish.Core.CommonDialog.GetCanStart;
		commerceDialog._msgDialog = msgDialog;
	}

	private static void SetUpDependencies(global::Wish.Core.ErrorDialog errorDialog, global::Wish.Core.PS4ErrorDialogImpl ps4ErrorDialogImpl, global::Wish.Core.MsgDialog msgDialog)
	{
		errorDialog._ps4ErrorDialogImpl = ps4ErrorDialogImpl;
		errorDialog._msgDialog = msgDialog;
		errorDialog._commonDialogGetCanStart = global::Wish.Core.CommonDialog.GetCanStart;
	}

	private static void SetUpDependencies(global::UnityNetworkServer unityNetworkServer, global::Wish.Core.UDPCommsProvider udpCommsProvider, global::Wish.Core.ConnectionState connectionState)
	{
		unityNetworkServer._udpCommsProvider = udpCommsProvider;
		connectionState.OnConnectionStateChange += unityNetworkServer.DisconnectAllClientsOnConnectionChange;
	}
}
