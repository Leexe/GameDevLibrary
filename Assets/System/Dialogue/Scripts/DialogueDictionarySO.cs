using System.Collections.Generic;
using FMODUnity;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(
	fileName = "DialogueDictionary",
	menuName = "ScriptableObjects/Dialogue/DialogueDictionary",
	order = 1
)]
public class DialogueDictionarySO : SerializedScriptableObject
{
	[SerializeField]
	public Dictionary<string, EventReference> MusicMap = new();

	[SerializeField]
	public Dictionary<string, EventReference> SFXMap = new();

	[SerializeField]
	public Dictionary<string, EventReference> AmbienceMap = new();

	[SerializeField]
	public Dictionary<string, Sprite> CharacterSpriteMap = new();

	[SerializeField]
	public Dictionary<string, Sprite> BackgroundSpriteMap = new();

	[SerializeField]
	public Dictionary<string, VoiceSO> VoicesMap = new();
}
