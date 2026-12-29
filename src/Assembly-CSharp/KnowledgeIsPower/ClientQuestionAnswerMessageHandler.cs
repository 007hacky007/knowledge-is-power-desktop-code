namespace KnowledgeIsPower
{
	public class ClientQuestionAnswerMessageHandler : object, global::IJSONHandler
	{
		public ClientQuestionAnswerMessageHandler() { }
		public bool HandleJSON(global::System.Type messageType, string json, string senderPlayerUID)
		{
			return _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientTriviaAnswer>(messageType, json, HandleClientTriviaAnswerMessage, senderPlayerUID)
				|| _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientGuesstimateAnswer>(messageType, json, HandleClientGuesstimateAnswerMessage, senderPlayerUID)
				|| _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientSortingAnswer>(messageType, json, HandleClientSortingAnswerMessage, senderPlayerUID)
				|| _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientChallengeIntermediateAnswer>(messageType, json, HandleClientChallengeIntermediateAnswer, senderPlayerUID)
				|| _onlineJSONReceive.TryHandleClientMsgAndRelay<global::KnowledgeIsPower.ClientLinkingAnswer>(messageType, json, HandleClientLinkingAnswerMessage, senderPlayerUID);
		}
		private void HandleClientTriviaAnswerMessage(global::KnowledgeIsPower.ClientTriviaAnswer message, string senderPlayerUID)
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.SetTimedAnswer(senderPlayerUID, message);
		}
		private void HandleClientGuesstimateAnswerMessage(global::KnowledgeIsPower.ClientGuesstimateAnswer message, string senderPlayerUID)
		{
			_ = global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance; // KIP-VERIFY: Instance result unused in the original binary, getter call kept
			float clientGuesstimateAnswerValue = message.ClientGuesstimateAnswerValue;
			global::KnowledgeIsPower.KIPClient kipClient = global::KnowledgeIsPower.Clients_KIPExtensionMethods.GetKIPClient(global::Wish.Core.Singleton<global::Wish.PG.Clients>.Instance, senderPlayerUID);
			if (kipClient != null)
			{
				kipClient.GuesstimateAnswerValue = clientGuesstimateAnswerValue; // KIP-VERIFY: original wrote m_GuesstimateAnswerValue directly (inlined setter)
			}
		}
		private void HandleClientLinkingAnswerMessage(global::KnowledgeIsPower.ClientLinkingAnswer message, string senderPlayerUID)
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.SetLinkingAnswer(senderPlayerUID, message);
		}
		private void HandleClientSortingAnswerMessage(global::KnowledgeIsPower.ClientSortingAnswer message, string senderPlayerUID)
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.SetSortingAnswer(senderPlayerUID, message);
		}
		private void HandleClientChallengeIntermediateAnswer(global::KnowledgeIsPower.ClientChallengeIntermediateAnswer message, string senderPlayerUID)
		{
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.KIPPlayerManager>.Instance.SetFuzzyChallengeAnswer(senderPlayerUID, message.Correct);
		}
		public global::OnlineJSONReceive _onlineJSONReceive { private get; set; }
	}
}
