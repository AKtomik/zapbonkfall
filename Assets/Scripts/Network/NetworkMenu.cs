using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NetworkSimple
{
	/// <summary>
	/// Menu selection for network
	/// </summary>
	
	public class NetworkMenu : MonoBehaviour
	{
		[SerializeField] string playSceneName = "Assets/Scenes/Proto/MultiplayerDev.unity";

		private void Awake() {}

		public void PlayClient()
		{
			SettingsStore.netHosting = false;
			SceneManager.LoadScene(playSceneName);
		}
		
		public void PlayHost()
		{
			SettingsStore.netHosting = true;
			SceneManager.LoadScene(playSceneName);
		}
	}
}
