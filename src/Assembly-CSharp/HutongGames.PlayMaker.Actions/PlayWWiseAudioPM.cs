namespace HutongGames.PlayMaker.Actions
{
	public class PlayWWiseAudioPM : global::HutongGames.PlayMaker.FsmStateAction
	{
		[global::HutongGames.PlayMaker.RequiredFieldAttribute]
		public global::HutongGames.PlayMaker.FsmString eventName;
		public PlayWWiseAudioPM() { }
		public override void Reset()
		{
			eventName = string.Empty;
		}
		public override void OnEnter()
		{
			global::KnowledgeIsPower.Singleton<global::WwiseAudioManager>.Instance.PlayAudio(eventName.Value);
			Finish();
		}
	}
}
