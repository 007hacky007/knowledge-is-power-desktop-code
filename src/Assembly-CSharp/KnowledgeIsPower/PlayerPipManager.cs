namespace KnowledgeIsPower
{
	public class PlayerPipManager : global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.PlayerPipManager>
	{
		public global::UnityEngine.GameObject scoreBoardObject;
		public global::UnityEngine.GameObject scoreBoardDummyObject;
		private int imageHeight;
		private int imageWidth;
		private int elementHeight;
		private global::KnowledgeIsPower.PipReferences[] pipReferences;
		private global::UnityEngine.Transform[] children;
		private global::UnityEngine.Texture2D[] m_playerImages;
		private global::UnityEngine.Animation[] m_animateIN;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationClip IN_AnimationName;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationClip OUT_AnimationName;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color activeColor;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color awayColor;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject ScorePrefab;
		private global::UnityEngine.GameObject[] dummyPiPs;
		private global::Wish.Core.UDPCommsProvider m_udpCommsProvider;
		private global::KnowledgeIsPower.PodiumSetup podiumSetup;
		public bool testsPiPs;
		public bool side;
		private bool previousState;
		private global::System.Collections.Generic.List<global::KnowledgeIsPower.ScoreBalloonView> balloons;
		private global::TMPro.TextMeshProUGUI[] uiLabel;
		public PlayerPipManager()
		{
			imageHeight = 1200;
			imageWidth = 1240;
			elementHeight = 200;
			pipReferences = new global::KnowledgeIsPower.PipReferences[6];
			children = new global::UnityEngine.Transform[6];
			m_playerImages = new global::UnityEngine.Texture2D[6];
			m_animateIN = new global::UnityEngine.Animation[6];
			activeColor = new global::UnityEngine.Color(1f, 1f, 1f, 1f);
			awayColor = new global::UnityEngine.Color(0f, 1f, 1f, 1f);
			dummyPiPs = new global::UnityEngine.GameObject[2];
			side = true;
			balloons = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ScoreBalloonView>();
			uiLabel = new global::TMPro.TextMeshProUGUI[6];
		}

		private void Awake()
		{
			base.Awake(this);
			for (int i = 0; i < 6; i++)
			{
				m_playerImages[i] = new global::UnityEngine.Texture2D(imageWidth, imageHeight, (global::UnityEngine.TextureFormat)5, false);
				global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate<global::UnityEngine.GameObject>(scoreBoardObject);
				children[i] = gameObject.transform;
				children[i].transform.SetParent(transform, true);
				children[i].transform.localScale = new global::UnityEngine.Vector3(0f, 0f, 0f);
				m_animateIN[i] = gameObject.GetComponent<global::UnityEngine.Animation>();
			}
			CreateLabels();
			CreateDummys();
		}

		private void Start()
		{
			for (int i = 0; i < children.Length; i++)
			{
				children[i].transform.SetParent(transform.parent, true);
				children[i].gameObject.SetActive(false);
			}
			m_udpCommsProvider = global::ProjectNetworkHelpers.GetUDPCommsProvider();
			m_udpCommsProvider.OnHeartStopped += OnUDPHeartStopped;
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.OnClientUpToDate += OnClientUpToDate;
		}

		private void OnClientUpToDate(string uid)
		{
			if (!global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.CanPause)
			{
				return;
			}
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				if (string.Equals(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID, uid))
				{
					global::UnityEngine.GameObject[] awayObjects = pipReferences[i].AwayObjects(); // KIP-VERIFY: original read m_awayObjects directly (inlined AwayObjects)
					for (int j = 0; j < awayObjects.Length; j++)
					{
						awayObjects[j].SetActive(false);
					}
					global::UnityEngine.Material[] greyscaleMaterials = pipReferences[i].GreyscaleMaterials();
					for (int k = 0; k < greyscaleMaterials.Length; k++)
					{
						greyscaleMaterials[k].SetFloat("_GreyScale", 0f);
					}
					pipReferences[i].OutlineImage().color = activeColor; // KIP-VERIFY: original read m_outlineImage directly (inlined OutlineImage)
					if (pipReferences[i].gameObject.activeSelf)
					{
						pipReferences[i].gameObject.SetActive(false);
						pipReferences[i].gameObject.SetActive(true);
					}
					break;
				}
			}
			global::KnowledgeIsPower.ServerColourMessage serverColourMessage = global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.GetMember<global::KnowledgeIsPower.ServerColourMessage>();
			global::KnowledgeIsPower.ScenarioColouriser scenarioColouriser = Singleton<ScenarioColouriser>.Instance;
			global::KnowledgeIsPower.Round.RoundType currentRoundType = Singleton<RoundManager>.Instance.CurrentRoundType;
			serverColourMessage.BackgroundTint = scenarioColouriser.BackgroundTint; // KIP-VERIFY: original read m_CachedBackgroundTint
			serverColourMessage.PrimaryTint = scenarioColouriser.PrimaryTint; // KIP-VERIFY: original read m_CachedPrimaryTint
			serverColourMessage.SecondaryTint = scenarioColouriser.SecondaryTint; // KIP-VERIFY: original read m_CachedSecondaryTint
			serverColourMessage.Rainbow = currentRoundType == global::KnowledgeIsPower.Round.RoundType.kFinalRound;
			serverColourMessage.RoundType = currentRoundType;
			global::Wish.Core.Singleton<global::TargetClientState>.Instance.SendToClient(serverColourMessage, uid);
			global::Wish.Core.Singleton<global::MessageFactory>.Instance.Factory.ReturnMember(serverColourMessage);
		}

		private void OnUDPHeartStopped(uint ip, int portOffset)
		{
			if (global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.CanPause)
			{
				string text = global::Wish.PG.ClientsUtil.GetClientUID(ip, portOffset);
				global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, text);
				if (client != null)
				{
					for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
					{
						if (string.Equals(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID, text))
						{
							global::UnityEngine.GameObject[] awayObjects = pipReferences[i].AwayObjects(); // KIP-VERIFY: original read m_awayObjects directly (inlined AwayObjects)
							for (int j = 0; j < awayObjects.Length; j++)
							{
								awayObjects[j].SetActive(true);
							}
							global::UnityEngine.Material[] greyscaleMaterials = pipReferences[i].GreyscaleMaterials();
							for (int k = 0; k < greyscaleMaterials.Length; k++)
							{
								greyscaleMaterials[k].SetFloat("_GreyScale", 1f);
							}
							pipReferences[i].AwayLabel().text = global::Localisation.GetString("Away"); // KIP-VERIFY: original read m_awayLabel directly (inlined AwayLabel)
							pipReferences[i].OutlineImage().color = awayColor; // KIP-VERIFY: original read m_outlineImage directly (inlined OutlineImage)
							if (pipReferences[i].gameObject.activeSelf)
							{
								pipReferences[i].gameObject.SetActive(false);
								pipReferences[i].gameObject.SetActive(true);
							}
							return;
						}
					}
				}
			}
		}

		public void InitializePodiums()
		{
			podiumSetup = global::UnityEngine.Object.FindObjectOfType<global::KnowledgeIsPower.PodiumSetup>();
			global::KnowledgeIsPower.Label_Spacer.Reset();
		}

		public void SetPipBackground(string uid, global::KnowledgeIsPower.PipReferences.PanelType panelType)
		{
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				if (string.Equals(uid, global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID))
				{
					pipReferences[i].SwitchPanel(panelType);
				}
			}
		}

		public void SetPlayerName(int index, string name)
		{
			pipReferences[index].NamePlate().text = name; // KIP-VERIFY: original read m_namePlate directly (inlined NamePlate)
			if (podiumSetup != null)
			{
				podiumSetup.UpdatePlayerName(index, name); // KIP-VERIFY: original wrote podiumSetup.m_nameLabels[index].text directly (inlined UpdatePlayerName)
			}
		}

		public void UpdatePlayerScore(int index, string score)
		{
			if (pipReferences != null)
			{
				if (pipReferences[index] != null)
				{
					pipReferences[index].ScoreLabel().SetLabel(score); // KIP-VERIFY: original wrote m_scoreLabel.m_label.text directly (inlined ScoreLabel/SetLabel)
				}
			}
			if (podiumSetup != null)
			{
				podiumSetup.UpdatePlayerScore(index, score); // KIP-VERIFY: original wrote podiumSetup.m_scoreLabels[index].text directly (inlined UpdatePlayerScore)
			}
		}

		public void UpdatePlayerPhoto(int index, global::UnityEngine.Texture2D playerPicture)
		{
			pipReferences[index].Photo().texture = playerPicture; // KIP-VERIFY: original read m_photo directly (inlined Photo)
			if (podiumSetup != null)
			{
				podiumSetup.UpdatePlayerPhoto(index, playerPicture); // KIP-VERIFY: original wrote podiumSetup.m_playerPhotos[index].texture directly (inlined UpdatePlayerPhoto)
			}
		}

		public void DoInitialise(int noPlayers)
		{
			InitializePodiums();
			Initialise(noPlayers);
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				UpdatePlayer(i);
			}
		}

		private void Initialise(int noPlayers)
		{
			for (int i = 0; i < 6; i++)
			{
				if (i < noPlayers)
				{
					pipReferences[i] = children[i].transform.GetComponent<global::KnowledgeIsPower.PipReferences>();
					global::TMPro.TextMeshProUGUI namePlate = pipReferences[i].NamePlate();
					global::KnowledgeIsPower.Label_Spacer scoreLabel = pipReferences[i].ScoreLabel();
					string uid = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID;
					podiumSetup.SetUpPodium(uid, namePlate.text, scoreLabel.GetLabel().text, m_playerImages[i]);
					children[i].gameObject.SetActive(false);
					children[i].transform.SetParent(transform, true);
					int gameScore = Singleton<KIPPlayerManager>.Instance.GetScoreForPlayer(uid, KIPClient.Score.ScoreType.kGameScore);
					UpdatePlayerScore(i, gameScore.ToString());
					OnClientUpToDate(uid);
				}
				else
				{
					children[i].gameObject.SetActive(false);
					children[i].transform.SetParent(transform.parent, true);
				}
			}
			ToggleAllPiPs(false);
		}

		private void Snap()
		{
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				UpdatePlayer(i);
			}
		}

		private void UpdatePlayers()
		{
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				UpdatePlayer(i);
			}
		}

		private void UpdatePlayer(int index)
		{
			global::Wish.PG.Client clientFromSlot = global::Wish.PG.IClients_ExtensionMethods.GetClientFromSlot(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, index);
			string uID = clientFromSlot.UID;
			string text = string.Empty;
			global::Wish.PG.Player player = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance.GetPlayer(uID);
			if (player != null)
			{
				text = player.Name;
			}
			pipReferences[index].NamePlate().text = text;
			SetPlayerName(index, text);
			player = global::Wish.Core.Singleton<global::Wish.PG.PlayerManager>.Instance.GetPlayer(uID);
			if (player == null)
			{
				m_playerImages[index] = null;
			}
			else
			{
				m_playerImages[index] = player.ProfileTexture; // KIP-VERIFY: original read m_ProfileSprite directly (inlined ProfileTexture getter)
			}
			UpdatePlayerPhoto(index, m_playerImages[index]);
		}

		public void ToggleAllPiPs(bool state)
		{
			global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.PlayerPipManager>(AnimatePiPSIn(state, null, false), global::CoroutineManager.GameState.kIngame);
		}

		private void Update()
		{
			if (testsPiPs && !previousState)
			{
				previousState = true;
				global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.PlayerPipManager>(AnimatePowerPlayPiPCentralPiP(1), global::CoroutineManager.GameState.kIngame);
			}
			else if (!testsPiPs && previousState)
			{
				previousState = false;
				global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.PlayerPipManager>(AnimatePowerPlayPiPs(1, 2, false, side), global::CoroutineManager.GameState.kIngame);
			}
		}

		public global::System.Collections.IEnumerator AnimatePowerPlayPiPCentralPiP(int player1Slot)
		{
			for (int i = 0; i < children.Length; i++)
			{
				if (i != player1Slot)
				{
					children[i].transform.SetParent(transform.parent, true);
				}
			}
			dummyPiPs[0].SetActive(true);
			dummyPiPs[0].transform.SetParent(transform, true);
			dummyPiPs[0].transform.SetAsFirstSibling();
			children[player1Slot].SetParent(transform, true);
			children[player1Slot].SetAsLastSibling();
			dummyPiPs[1].SetActive(true);
			dummyPiPs[1].transform.SetParent(transform, true);
			dummyPiPs[1].transform.SetAsLastSibling();
			yield return AnimatePiPSIn(true, new int[1] { player1Slot }, false);
		}

		public global::System.Collections.IEnumerator AnimatePowerPlayAssPiP(int player1Slot, int player2Slot)
		{
			side = player2Slot <= player1Slot;
			yield return AnimatePowerPlayPiPs(player1Slot, player2Slot, true, player2Slot <= player1Slot);
		}

		public global::System.Collections.IEnumerator AnimatePowerPlayPiPs(int player1Slot, int player2Slot, bool state, bool isLeft = true)
		{
			if (!state)
			{
				yield return AnimatePiPSIn(false, new int[2] { player1Slot, player2Slot }, false);
				dummyPiPs[0].SetActive(false);
				dummyPiPs[0].transform.SetParent(transform.parent, true);
				dummyPiPs[1].SetActive(false);
				dummyPiPs[1].transform.SetParent(transform.parent, true);
			}
			else
			{
				children[player2Slot].SetParent(transform, true);
				if (!isLeft)
				{
					dummyPiPs[1].transform.SetParent(transform.parent, true);
					dummyPiPs[1].SetActive(false);
					children[player2Slot].SetAsLastSibling();
				}
				else
				{
					dummyPiPs[0].transform.SetParent(transform.parent, true);
					dummyPiPs[0].SetActive(false);
					children[player2Slot].SetAsFirstSibling();
				}
				yield return AnimatePiPSIn(state, new int[1] { player2Slot }, false);
			}
		}

		public void ResetPiPsAfterPowerPlay()
		{
			dummyPiPs[0].SetActive(false);
			dummyPiPs[0].transform.SetParent(transform.parent, true);
			dummyPiPs[1].SetActive(false);
			dummyPiPs[1].transform.SetParent(transform.parent, true);
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				children[i].SetParent(transform, true);
				children[i].SetAsLastSibling();
				children[i].gameObject.SetActive(false);
			}
		}

		public void ResetBackgrounds()
		{
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				pipReferences[i].SwitchPanel(global::KnowledgeIsPower.PipReferences.PanelType.Standard); // KIP-VERIFY: original inlined PipReferences.SwitchPanel(Standard) (m_Panel/panel enables/material)
			}
		}

		public global::System.Collections.IEnumerator DisableAggressorPiP(int player1Slot, int player2Slot, float waitTime)
		{
			yield return global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(waitTime);
			side = player2Slot <= player1Slot;
			yield return AnimatePiPSIn(false, new int[1] { player2Slot }, true);
			if (!side)
			{
				dummyPiPs[1].transform.SetParent(transform, true);
				dummyPiPs[1].SetActive(true);
				dummyPiPs[1].transform.SetAsLastSibling();
			}
			else
			{
				dummyPiPs[0].transform.SetParent(transform, true);
				dummyPiPs[0].SetActive(true);
				dummyPiPs[0].transform.SetAsFirstSibling();
			}
			children[player2Slot].gameObject.SetActive(false);
			children[player2Slot].transform.SetParent(transform.parent, true);
		}

		public global::System.Collections.IEnumerator DisableVictimPiP(int player1Slot)
		{
			yield return AnimatePiPSIn(false, new int[1] { player1Slot }, true);
			dummyPiPs[0].transform.SetParent(transform.parent, true);
			dummyPiPs[0].SetActive(false);
			dummyPiPs[1].transform.SetParent(transform.parent, true);
			dummyPiPs[1].SetActive(false);
			children[player1Slot].gameObject.SetActive(false);
		}

		public global::System.Collections.IEnumerator AnimatePiPSIn(bool state, int[] childIndexes, bool dontdisable = false)
		{
			if (state)
			{
				for (int i = 0; i < m_animateIN.Length; i++)
				{
					global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.RegisterPausableComponent<global::UnityEngine.Animation>(m_animateIN[i]);
				}
			}
			int currentPlayers = global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount();
			if (childIndexes == null)
			{
				childIndexes = new int[currentPlayers];
				for (int j = 0; j < currentPlayers; j++)
				{
					childIndexes[j] = j;
				}
			}
			float length = 0f;
			for (int k = 0; k < childIndexes.Length; k++)
			{
				length = global::UnityEngine.Mathf.Max(AnimatePiP(children[childIndexes[k]].gameObject, childIndexes[k], state, currentPlayers), length);
			}
			yield return global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(length);
			if (!state)
			{
				if (!dontdisable)
				{
					for (int l = 0; l < childIndexes.Length; l++)
					{
						children[childIndexes[l]].gameObject.SetActive(state);
					}
				}
				if (!state)
				{
					for (int m = 0; m < m_animateIN.Length; m++)
					{
						global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.UnregisterPausableComponent<global::UnityEngine.Animation>(m_animateIN[m]);
					}
				}
			}
			yield return true;
		}

		private float AnimatePiP(global::UnityEngine.GameObject g, int index, bool state, int currentPlayers)
		{
			if (index < currentPlayers || !state)
			{
				if (g.activeSelf ^ state)
				{
					if (state)
					{
						g.SetActive(true);
					}
					m_animateIN[index].enabled = false;
					m_animateIN[index].enabled = true;
					if (state)
					{
						m_animateIN[index].Play(IN_AnimationName.name, global::UnityEngine.PlayMode.StopSameLayer);
						return IN_AnimationName.length;
					}
					m_animateIN[index].Play(OUT_AnimationName.name, global::UnityEngine.PlayMode.StopSameLayer);
					return OUT_AnimationName.length;
				}
			}
			return 0f;
		}

		public global::System.Collections.IEnumerator Pulse(string uid, bool correctlyAnswered, float duration)
		{
			for (int i = 0; i < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); i++)
			{
				if (string.Equals(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetNthClient(i).UID, uid))
				{
					int gameScore = Singleton<KIPPlayerManager>.Instance.GetScoreForPlayer(uid, KIPClient.Score.ScoreType.kGameScore);
					Pulse_internal(uid, correctlyAnswered, gameScore, duration); // KIP-VERIFY: original inlined Pulse_internal (gameScore > 0 && correctlyAnswered -> PulseScore)
					Singleton<GameAudioManager>.Instance.PlayAudio("ui_score_sweetener_play", 0f);
				}
			}
			yield return true;
		}

		private void Pulse_internal(string uid, bool correctlyAnswered, int gameScore, float duration)
		{
			if (gameScore > 0 && correctlyAnswered)
			{
				PulseScore(duration, gameScore, uid);
			}
		}

		private void PulseScore(float duration, int gameScore, string uid)
		{
			if (duration > 0f)
			{
				global::KnowledgeIsPower.Label_Spacer.NumberSpin(duration, gameScore, uid);
				global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.PlayerPipManager>(ResizeUI(uid, 1f, duration), global::CoroutineManager.GameState.kIngame);
				return;
			}
			global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
			int slotIndex = -1;
			if (client.player != null && client.player.PlayerSlot != null)
			{
				slotIndex = client.player.PlayerSlot.SlotIndex;
			}
			pipReferences[slotIndex].ScoreLabel().SetLabel(gameScore.ToString()); // KIP-VERIFY: original wrote m_scoreLabel.m_label.text directly (inlined ScoreLabel/SetLabel)
			if (podiumSetup != null)
			{
				podiumSetup.UpdatePlayerScore(slotIndex, gameScore.ToString()); // KIP-VERIFY: original wrote podiumSetup.m_scoreLabels[slot].text directly (inlined UpdatePlayerScore)
			}
		}

		private global::System.Collections.IEnumerator ResizeUI(string uid, float delay, float duration)
		{
			yield return new global::UnityEngine.WaitForSeconds(delay);
			global::UnityEngine.Vector3 oldUIScale = new global::UnityEngine.Vector3(1f, 1f, 1f);
			global::UnityEngine.Vector3 newUIScale = new global::UnityEngine.Vector3(1.1f, 1.1f, 1f);
			global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.PlayerPipManager>(GameObjectResize(uid, newUIScale, 0f), global::CoroutineManager.GameState.kIngame);
			global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.PlayerPipManager>(GameObjectResize(uid, oldUIScale, duration), global::CoroutineManager.GameState.kIngame);
		}

		private global::System.Collections.IEnumerator GameObjectResize(string uid, global::UnityEngine.Vector3 size, float duration)
		{
			yield return new global::UnityEngine.WaitForSeconds(duration);
			global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
			int index = -1;
			if (client.player != null && client.player.PlayerSlot != null)
			{
				index = client.player.PlayerSlot.SlotIndex;
			}
			pipReferences[index].ScoreLabel().GetLabel().transform.localScale = size; // KIP-VERIFY: original read m_scoreLabel.m_label directly (inlined ScoreLabel/GetLabel)
		}

		public global::KnowledgeIsPower.ScoreBalloonView[] SpawnBalloons()
		{
			balloons = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ScoreBalloonView>();
			int padding;
			switch (global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount()) // KIP-VERIFY: padding read from a lookup table at 0x1311aa0 indexed by (count + 10) & 0xF for 1..6 players; values read from the binary
			{
			case 1:
			case 2:
			case 3:
				padding = 2;
				break;
			case 4:
			case 5:
				padding = 1;
				break;
			default:
				padding = 0;
				break;
			}
			for (int i = 0; i < padding; i++)
			{
				balloons.Add(null);
			}
			for (int j = 0; j < global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance.GetCount(); j++)
			{
				global::KnowledgeIsPower.ScoreBalloonView item = SpawnBalloon(j);
				balloons.Add(item);
			}
			return balloons.ToArray();
		}

		public global::KnowledgeIsPower.ScoreBalloonView SpawnBalloon(int slotID)
		{
			global::Wish.PG.Client clientFromSlot = global::Wish.PG.IClients_ExtensionMethods.GetClientFromSlot(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, slotID);
			int scoreForPlayer = Singleton<KIPPlayerManager>.Instance.GetScoreForPlayer(clientFromSlot.UID, KIPClient.Score.ScoreType.kAnswerScore);
			if (scoreForPlayer == 0)
			{
				return null;
			}
			return Singleton<TriviaScoreBalloons>.Instance.GetScoreBalloon(slotID, scoreForPlayer);
		}

		private void CreateLabels()
		{
			for (int i = 0; i < 6; i++)
			{
				if (uiLabel[i] == null)
				{
					global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate<global::UnityEngine.GameObject>(ScorePrefab);
					gameObject.transform.SetParent(transform.parent, true);
					uiLabel[i] = gameObject.GetComponent<global::TMPro.TextMeshProUGUI>();
					uiLabel[i].enabled = false;
				}
			}
		}

		private void CreateDummys()
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate<global::UnityEngine.GameObject>(scoreBoardDummyObject);
			gameObject.transform.SetParent(transform.parent, true);
			gameObject.transform.localScale = new global::UnityEngine.Vector3(0f, 0f, 0f);
			gameObject.SetActive(false);
			dummyPiPs[0] = gameObject;
			global::UnityEngine.GameObject gameObject2 = global::UnityEngine.Object.Instantiate<global::UnityEngine.GameObject>(scoreBoardDummyObject);
			gameObject2.transform.SetParent(transform.parent, true);
			gameObject2.transform.localScale = new global::UnityEngine.Vector3(0f, 0f, 0f);
			gameObject2.SetActive(false);
			dummyPiPs[1] = gameObject2;
		}

		public void TurnOnPopScoreDetails(string uid, int score, float duration, global::UnityEngine.Vector3 position, global::UnityEngine.Camera worldSpaceCamera)
		{
			global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
			int num = -1;
			if (client.player != null && client.player.PlayerSlot != null)
			{
				num = client.player.PlayerSlot.SlotIndex;
			}
			uiLabel[num].gameObject.transform.position = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(worldSpaceCamera, position);
			uiLabel[num].text = score.ToString();
			uiLabel[num].enabled = true;
			global::CoroutineManager.FireCoroutine<global::KnowledgeIsPower.PlayerPipManager>(TurnOffScoreDetails(num, duration), global::CoroutineManager.GameState.kIngame);
		}

		private global::System.Collections.IEnumerator TurnOffScoreDetails(int index, float duration)
		{
			uiLabel[index].color = new global::UnityEngine.Color(uiLabel[index].color.r, uiLabel[index].color.g, uiLabel[index].color.b, 0f);
			yield return global::KnowledgeIsPower.Singleton<global::WishWait>.Instance.WaitForSeconds(duration * 0.75f);
			duration *= 0.25f;
			float time = duration;
			while (time > 0f)
			{
				float alpha = 1f - time / duration;
				uiLabel[index].color = new global::UnityEngine.Color(uiLabel[index].color.r, uiLabel[index].color.g, uiLabel[index].color.b, alpha);
				time -= global::UnityEngine.Time.deltaTime;
				yield return false;
			}
		}

		public global::System.Collections.IEnumerator Sparkles(string uid, bool correctlyAnswered, float dropMultiplier, global::UnityEngine.Camera worldCamera)
		{
			global::System.Collections.IEnumerator result = null;
			if (correctlyAnswered)
			{
				result = SparkleTimer(uid, dropMultiplier, worldCamera);
			}
			return result;
		}

		private global::System.Collections.IEnumerator SparkleTimer(string uid, float dropMultiplier, global::UnityEngine.Camera worldCamera)
		{
			global::Wish.PG.Client client = global::Wish.PG.IClients_ExtensionMethods.GetClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, uid);
			int index = -1;
			if (client.player != null && client.player.PlayerSlot != null)
			{
				index = client.player.PlayerSlot.SlotIndex;
			}
			uiLabel[index].color = new global::UnityEngine.Color(uiLabel[index].color.r, uiLabel[index].color.g, uiLabel[index].color.b, 1f);
			uiLabel[index].text = uiLabel[index].text; // KIP-VERIFY: pseudocode shows set_text(label, label's own text field); source of the assigned string is a self-assignment as decoded
			uiLabel[index].color = uiLabel[index].color; // KIP-VERIFY: pseudocode shows get_color then set_color on the same label with no visible argument change
			uiLabel[index].fontSize = uiLabel[index].fontSize; // KIP-VERIFY: inlined fontSize setter reading and writing the same label field (Ghidra names the field m_currentFontSize)
			uiLabel[index].enabled = true;
			float speed = 0f;
			global::UnityEngine.Vector2 overlayPosition = uiLabel[index].transform.position;
			float xDistance = overlayPosition.x - pipReferences[index].ScoreLabel().GetLabel().transform.position.x;
			float yDistance = overlayPosition.y - pipReferences[index].ScoreLabel().GetLabel().transform.position.y;
			float distanceRatio = xDistance / yDistance;
			while (true)
			{
				if (!global::KnowledgeIsPower.Singleton<global::PauseGame>.Instance.Paused)
				{
					float newY = uiLabel[index].transform.position.y - speed;
					global::UnityEngine.Vector3 pos1 = uiLabel[index].transform.position;
					global::UnityEngine.Vector3 pos2 = pipReferences[index].ScoreLabel().GetLabel().transform.position;
					uiLabel[index].transform.position = new global::UnityEngine.Vector3(uiLabel[index].transform.position.x - (uiLabel[index].transform.position.y - newY) * distanceRatio, newY, uiLabel[index].transform.position.z);
					speed += global::UnityEngine.Time.deltaTime * dropMultiplier * 9.8f;
					float alpha = uiLabel[index].transform.position.y / pipReferences[index].ScoreLabel().GetLabel().transform.position.y;
					uiLabel[index].color = new global::UnityEngine.Color(uiLabel[index].color.r, uiLabel[index].color.g, uiLabel[index].color.b, alpha * 0.15f);
					if (uiLabel[index].transform.position.y <= pipReferences[index].ScoreLabel().GetLabel().transform.position.y)
					{
						uiLabel[index].transform.position = pipReferences[index].ScoreLabel().GetLabel().transform.position;
						yield return true;
						break;
					}
					yield return false;
				}
				else
				{
					yield return null;
				}
			}
			uiLabel[index].enabled = false;
		}
	}
}
