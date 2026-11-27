using Unity.Netcode;
using UnityEngine;

namespace NetworkSimple
{
	/// <summary>
	/// Add this component to the same GameObject as
	/// the NetworkManager component.
	/// It will apply the network mode selected in the menu.
	/// </summary>
	
	[RequireComponent(typeof(NetworkManager))]
	public class NetworkApply : MonoBehaviour
	{
		private NetworkManager m_NetworkManager;

		private void Start()
		{
			m_NetworkManager = GetComponent<NetworkManager>();
			if (SettingsStore.netHosting)
				m_NetworkManager.StartHost();
			else
				m_NetworkManager.StartClient();
		}
	}
}
