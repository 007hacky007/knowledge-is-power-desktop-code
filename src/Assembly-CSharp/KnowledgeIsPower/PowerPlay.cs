namespace KnowledgeIsPower
{
	[global::System.Serializable]
	public class PowerPlay : object
	{
		public int m_ID;
		public global::KnowledgeIsPower.PowerPlay.PowerType m_Type;
		public global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlay.PowerType> m_ClientEffects;
		public global::KnowledgeIsPower.PowerPlay.PowerTarget m_Target;
		public string m_SFX;
		[global::UnityEngine.SerializeField]
		private string m_displayId;
		public int m_NumberOfTargets;
		public int m_Magnitude;
		public global::UnityEngine.GameObject m_DisplayEffectPrefab;
		public global::UnityEngine.GameObject m_FinaleDisplayEffectPrefab;
		public global::KnowledgeIsPower.PowerPlay.HitPoint m_HitPoint;
		public global::KnowledgeIsPower.PowerPlay.HitPoint m_AttachPoint;
		public bool m_ShouldRotateRoot;
		public bool m_ShouldRotateEffectInFinale;
		public global::KnowledgeIsPower.PowerPlayBullet m_Bullet;
		public global::KnowledgeIsPower.PowerPlayBullet[] m_FinaleBullet;
		public global::UnityEngine.AnimationCurve m_BulletCurve;
		public global::UnityEngine.AnimationCurve m_FinaleBulletCurve;
		public float[] m_BulletStartRotation;
		public float[] m_BulletEndRotation;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite m_Sprite;
		public PowerPlay()
		{
			m_ID = -1;
			m_Type = global::KnowledgeIsPower.PowerPlay.PowerType.kInvalid;
			m_ClientEffects = new global::System.Collections.Generic.List<global::KnowledgeIsPower.PowerPlay.PowerType> { global::KnowledgeIsPower.PowerPlay.PowerType.kInvalid };
			m_Target = global::KnowledgeIsPower.PowerPlay.PowerTarget.kInvalid;
			m_SFX = "ui_powerplay_";
			m_displayId = string.Empty;
			m_HitPoint = global::KnowledgeIsPower.PowerPlay.HitPoint.kInvalid;
			m_AttachPoint = global::KnowledgeIsPower.PowerPlay.HitPoint.kInvalid;
			m_FinaleBullet = new global::KnowledgeIsPower.PowerPlayBullet[6];
			m_BulletStartRotation = new float[3];
			m_BulletEndRotation = new float[3];
		}
		public global::UnityEngine.Sprite Sprite
		{
			get
			{
				return m_Sprite;
			}
		}
		public string DisplayId
		{
			get
			{
				return m_displayId;
			}
		}
		public string DisplayLocalisedText
		{
			get
			{
				return global::Localisation.GetString(m_displayId);
			}
		}

		public enum PowerType : int
		{
			kInvalid = -1,
			kBet = 1,
			kDuel = 2,
			kBuddyup = 3,
			kFreeze = 4,
			kBomb = 5,
			kOverload = 6,
			kPaint = 7,
			kFlashpoints = 8,
			kMask = 9,
			kGloop_Freeze = 10,
			kFreeze_Bomb = 11,
			kGloop_Nibblers = 12,
		}

		public enum PowerTarget : int
		{
			kInvalid = -1,
			kSelf = 1,
			kOthers = 2,
			kAny = 3,
			kAll = 4,
			kAllOthers = 5,
			kAnyOthers = 6,
			kMultipleOthers = 7,
		}

		public enum HitPoint : int
		{
			kBomb = 1,
			kHead = 2,
			kLow = 4,
			kRoot = 8,
			kInvalid = -1,
		}
	}
}
