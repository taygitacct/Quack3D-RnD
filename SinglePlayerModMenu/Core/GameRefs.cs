using UnityEngine;
using UnityEngine.SceneManagement;

namespace SinglePlayerModMenu.Core
{
    public static class GameRefs
    {
        public static Camera MainCamera { get; private set; }
        public static GameObject PlayerObject { get; private set; }
        public static Transform PlayerTransform { get; private set; }
        public static Rigidbody PlayerRigidbody { get; private set; }
        public static CharacterController PlayerCharacterController { get; private set; }
        public static string ActiveSceneName { get; private set; }

        public static string PlayerMoverType
        {
            get
            {
                if (PlayerTransform == null) return "None";
                if (PlayerCharacterController != null) return "CharacterController";
                if (PlayerRigidbody != null) return "Rigidbody";
                return "Transform only";
            }
        }

        public static void Refresh()
        {
            ActiveSceneName = SceneManager.GetActiveScene().name;

            if (MainCamera == null)
            {
                MainCamera = Camera.main;
            }

            if (PlayerObject == null)
            {
                GameObject tagged = null;
                try
                {
                    tagged = GameObject.FindWithTag("Player");
                }
                catch
                {
                    tagged = null;
                }

                if (tagged != null)
                {
                    AssignPlayer(tagged);
                }
            }
        }

        public static bool TryFindCharacterControllerFallback()
        {
            CharacterController cc = Object.FindObjectOfType<CharacterController>();
            if (cc != null)
            {
                AssignPlayer(cc.gameObject);
                return true;
            }
            return false;
        }

        private static void AssignPlayer(GameObject source)
        {
            if (source == null) return;

            CharacterController cc = source.GetComponentInParent<CharacterController>();
            Rigidbody rb = source.GetComponentInParent<Rigidbody>();

            if (cc != null)
            {
                PlayerObject = cc.gameObject;
                PlayerTransform = cc.transform;
            }
            else if (rb != null)
            {
                PlayerObject = rb.gameObject;
                PlayerTransform = rb.transform;
            }
            else
            {
                PlayerObject = source;
                PlayerTransform = source.transform;
            }

            PlayerCharacterController = cc;
            PlayerRigidbody = rb;
        }

        public static void Clear()
        {
            MainCamera = null;
            PlayerObject = null;
            PlayerTransform = null;
            PlayerRigidbody = null;
            PlayerCharacterController = null;
        }
    }
}
