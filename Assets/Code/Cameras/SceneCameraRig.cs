using UnityEngine;

namespace Code.Cameras
{
    public class SceneCameraRig
    {
        private const string PlayerCamName = "PlayerCam";
        private const string AquariumCamName = "AquariumCam";

        public Camera Activate(bool aquariumScene)
        {
            return aquariumScene ? ActivateAquariumCam() : ActivatePlayerCam();
        }

        public Camera Resolve(bool aquariumScene)
        {
            if (aquariumScene)
                return Camera.main;

            var playerCam = GameObject.Find(PlayerCamName);
            return playerCam != null ? playerCam.GetComponent<Camera>() : Camera.main;
        }

        private Camera ActivateAquariumCam()
        {
            Switch(PlayerCamName, false);
            Switch(AquariumCamName, true);
            return Camera.main;
        }

        private Camera ActivatePlayerCam()
        {
            var playerCam = Switch(PlayerCamName, true);
            Switch(AquariumCamName, false);
            return playerCam != null ? playerCam.GetComponent<Camera>() : Camera.main;
        }

        private static GameObject Switch(string objectName, bool active)
        {
            var target = GameObject.Find(objectName);
            if (target == null) return null;

            target.tag = active ? "MainCamera" : "Untagged";
            target.SetActive(active);
            return target;
        }
    }
}
