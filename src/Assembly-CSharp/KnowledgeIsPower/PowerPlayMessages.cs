namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public static class PowerPlayMessages : object
	{
		private static global::Wish.Core.TypeFactory s_Factory;
		private static bool s_Initialised;
		static PowerPlayMessages()
		{
			s_Factory = new global::Wish.Core.TypeFactory();
			s_Initialised = false;
		}

		public static global::KnowledgeIsPower.PowerPlayMessages.PowerPlay GetPowerPlayMember()
		{
			Initialise();
			return s_Factory.GetMember<global::KnowledgeIsPower.PowerPlayMessages.PowerPlay>();
		}
		public static global::KnowledgeIsPower.PowerPlayMessages.PowerPlayPlayer GetPowerPlayPlayerMember()
		{
			Initialise();
			return s_Factory.GetMember<global::KnowledgeIsPower.PowerPlayMessages.PowerPlayPlayer>();
		}
		public static void ReturnMember<T>(T item) where T : global::Wish.Core.IPoolItem
		{
			s_Factory.ReturnMember(item);
		}
		private static void Initialise()
		{
			if (!s_Initialised)
			{
				s_Factory.AddPool<global::KnowledgeIsPower.PowerPlayMessages.PowerPlay>(6);
				s_Factory.AddPool<global::KnowledgeIsPower.PowerPlayMessages.PowerPlayPlayer>(12);
				s_Initialised = true;
			}
		}

		[global::System.Serializable]
		public class PowerPlay : object, global::Wish.Core.IPoolItem
		{
			public int DisplayIndex;
			public global::KnowledgeIsPower.PowerPlay.PowerType PowerType;
			public global::KnowledgeIsPower.PowerPlay.PowerTarget PowerTarget;
			public global::System.Collections.Generic.List<int> PowerPlayTargets;
			public bool New;
			public int TargetCount;
			public PowerPlay()
			{
				DisplayIndex = -1;
				PowerType = global::KnowledgeIsPower.PowerPlay.PowerType.kInvalid;
				PowerTarget = global::KnowledgeIsPower.PowerPlay.PowerTarget.kInvalid;
				PowerPlayTargets = new global::System.Collections.Generic.List<int>();
				TargetCount = -1;
			}
			public bool GetIsValid()
			{
				return DisplayIndex != -1;
			}

			public void Reset()
			{
				DisplayIndex = -1;
				PowerType = global::KnowledgeIsPower.PowerPlay.PowerType.kInvalid;
				PowerTarget = global::KnowledgeIsPower.PowerPlay.PowerTarget.kInvalid;
				PowerPlayTargets.Clear();
				New = false;
				TargetCount = -1;
			}
		}

		[global::System.Serializable]
		public class PowerPlayPlayer : object, global::Wish.Core.IPoolItem
		{
			public int SlotIndex;
			public string Name;
			public string ImageGUID;
			public global::UnityEngine.Color32 Colour;
			public bool Self;
			public bool Away;
			public PowerPlayPlayer()
			{
				SlotIndex = -1;
				Name = string.Empty;
				ImageGUID = string.Empty;
				Colour = new global::UnityEngine.Color(1f, 1f, 1f, 1f);
			}
			public bool GetIsValid()
			{
				if (SlotIndex != -1 && !string.Equals(Name, string.Empty))
				{
					return !string.Equals(ImageGUID, string.Empty);
				}
				return false;
			}

			public void Reset()
			{
				SlotIndex = -1;
				Name = string.Empty;
				ImageGUID = string.Empty;
				Colour = new global::UnityEngine.Color(1f, 1f, 1f, 1f);
				Self = false;
				Away = false;
			}
		}
	}
}
