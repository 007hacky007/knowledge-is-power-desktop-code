namespace KnowledgeIsPower
{
	public class ColateTransitionNodes : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::KnowledgeIsPower.ColateTransitionNodes.Transition> m_Transitions;
		public ColateTransitionNodes()
		{
			m_Transitions = new global::System.Collections.Generic.List<global::KnowledgeIsPower.ColateTransitionNodes.Transition>();
		}
		public bool GetTransform(int index, out global::UnityEngine.Transform startNode, out global::UnityEngine.Transform endNode)
		{
			startNode = null;
			endNode = null;
			if (index < 1 || m_Transitions.Count < index)
			{
				return false;
			}
			global::KnowledgeIsPower.ColateTransitionNodes.Transition transition = m_Transitions[index - 1];
			startNode = transition.m_Start.m_Node;
			endNode = transition.m_End.m_Node;
			return true;
		}
		private void Awake()
		{
			global::Wish.Core.ComponentLookup.FindChildRecursive(gameObject, "Locators"); // KIP-VERIFY: result unused in the original binary, call kept
			for (int i = 1; i < 7; i++)
			{
				global::KnowledgeIsPower.ColateTransitionNodes.Transition transition = new global::KnowledgeIsPower.ColateTransitionNodes.Transition();
				transition.m_Name = "P" + i + "Transition";
				global::KnowledgeIsPower.ColateTransitionNodes.Node node = new global::KnowledgeIsPower.ColateTransitionNodes.Node();
				node.m_Name = "Start_P" + i;
				node.m_Node = global::Wish.Core.ComponentLookup.FindChildRecursive(gameObject, node.m_Name);
				transition.m_Start = node;
				global::KnowledgeIsPower.ColateTransitionNodes.Node node2 = new global::KnowledgeIsPower.ColateTransitionNodes.Node();
				node2.m_Name = "End_P" + i;
				node2.m_Node = global::Wish.Core.ComponentLookup.FindChildRecursive(gameObject, node2.m_Name);
				transition.m_End = node2;
				m_Transitions.Add(transition);
			}
		}

		[global::System.Serializable]
		public class Node : object
		{
			public string m_Name;
			public global::UnityEngine.Transform m_Node;
			public Node()
			{
				m_Name = string.Empty;
			}
		}

		[global::System.Serializable]
		public class Transition : object
		{
			public string m_Name;
			public global::KnowledgeIsPower.ColateTransitionNodes.Node m_Start;
			public global::KnowledgeIsPower.ColateTransitionNodes.Node m_End;
			public Transition()
			{
				m_Name = string.Empty;
			}
		}
	}
}
