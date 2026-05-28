using Photon.Pun;
using ResourceAssets;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VoidManager.CustomGUI;

namespace ChooseYourLoadout
{
    internal class GUI : ModSettingsMenu
    {
        public override void Draw()
        {
            if (!PhotonNetwork.IsMasterClient)
            {
                GUILayout.Label("Must be host");
                return;
            }
            if (!GameSessionManager.InHub)
            {
                GUILayout.Label("Must be in hub");
                return;
            }

            HubShipManager.Instance.Ship
            foreach()
        }

        public override string Name()
        {
            return MyPluginInfo.PLUGIN_NAME;
        }

        List<ShipLoadoutDataDef> ShipLoadouts;

        public override void OnClose()
        {
            ShipLoadouts.Clear();
        }

        public override void OnOpen()
        {
            ShipLoadouts = ShipLoadoutDataContainer.Instance.RuntimeDescriptions.Select(t => t.)
        }
    }
}
