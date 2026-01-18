using BepInEx;
using HHTools.Navigation;
using UnityEngine.SceneManagement;

namespace DevModalAccess
{
    [BepInPlugin(ModGuid, ModName, ModVersion)]
    public class DevModalAccess : BaseUnityPlugin
    {
        private const string ModGuid = "com.tothforgony.devmodalaccess";
        private const string ModName = "Dev Modal Access";
        private const string ModVersion = "1.0.0";

        private void Awake()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "Main")
            {
                GameController.Instance.NavigationService.CreateModal<HacksModal>(NavModals.HACKS, false);
            }
        }
    }
}