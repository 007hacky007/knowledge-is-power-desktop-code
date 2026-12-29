// translated from IL2CPP pseudocode
public class CreditsData : global::Sirenix.OdinInspector.SerializedScriptableObject
{
	public CreditsData()
	{

	}
	[global::Sirenix.Serialization.OdinSerializeAttribute]
	public global::System.Collections.Generic.List<global::ICreditsLine> Credits { get; set; }

	// KIP-COMPAT: the Odin runtime is not part of the port; read the Credits list from the Odin binary data with a minimal reader
	protected override void OnAfterDeserialize()
	{
		base.OnAfterDeserialize();
		global::Sirenix.Serialization.SerializationData sd = ((global::Sirenix.Serialization.ISupportsPrefabSerialization)this).SerializationData;
		if (Credits == null && sd.SerializedBytes != null)
		{
			Credits = global::KipPort.KipOdinCredits.ReadCredits(sd.SerializedBytes, sd.ReferencedUnityObjects);
		}
	}
}
