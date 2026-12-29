namespace KnowledgeIsPower
{
	public class InitialisationFlow : global::KnowledgeIsPower.FlowBase
	{
		public InitialisationFlow() { }
		public static global::System.Collections.IEnumerator InitialisationFlow_Internal()
		{
			FlowBase.Initialise();
			while (!global::KnowledgeIsPower.Singleton<global::GameMemorySave>.Instance.initialised)
			{
				yield return null;
			}
			SetSavedRTPCValues();
			global::KnowledgeIsPower.SimpleSingleton<global::KnowledgeIsPower.QuestionDataImporter>.Instance.Initialise();
			global::KnowledgeIsPower.Singleton<global::KnowledgeIsPower.QuestionManager>.Instance.Initialise();
		}
		private static void SetSavedRTPCValues()
		{
			global::GameMemorySave instance = global::KnowledgeIsPower.Singleton<global::GameMemorySave>.Instance;
			global::WwiseAudioManager instance2 = global::KnowledgeIsPower.Singleton<global::WwiseAudioManager>.Instance;
			global::System.Collections.Generic.Dictionary<string, int> audioSettings = instance.data.AudioSettings;
			float level;
			if (audioSettings.ContainsKey("mix_music_volume"))
			{
				level = audioSettings["mix_music_volume"];
			}
			else
			{
				audioSettings.Add("mix_music_volume", 10);
				level = 10f;
			}
			instance2.SetRTPCLevel("mix_music_volume", level, 0); // KIP-VERIFY: original called AkSoundEngine.SetRTPCValue(name, level, null, 0, 4, true) directly after a single WwiseAudioManager Instance fetch; assumed the SetRTPCLevel wrapper
			if (audioSettings.ContainsKey("mix_sound_volume"))
			{
				level = audioSettings["mix_sound_volume"];
			}
			else
			{
				audioSettings.Add("mix_sound_volume", 10);
				level = 10f;
			}
			instance2.SetRTPCLevel("mix_sound_volume", level, 0);
			if (audioSettings.ContainsKey("mix_voice_volume"))
			{
				level = audioSettings["mix_voice_volume"];
			}
			else
			{
				audioSettings.Add("mix_voice_volume", 10);
				level = 10f;
			}
			instance2.SetRTPCLevel("mix_voice_volume", level, 0);
			instance.MemorySave();
			global::MenuAudioSetting[] componentsInChildren = global::UnityEngine.GameObject.Find("Menu/MenuHierarchy/Main_Page/AudioSettings_Object/AudioSettings_Page").GetComponentsInChildren<global::MenuAudioSetting>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetupAudioSetting();
			}
		}
	}
}
