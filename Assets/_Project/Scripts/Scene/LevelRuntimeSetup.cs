using UnityEngine;
using UnityEngine.SceneManagement;

namespace SciFiDungeon.Core
{
    public static class LevelRuntimeSetup
    {
        private const float LevelCameraSize = 7f;
        private const float PlayerScale = 0.8f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ConfigureLoadedLevel()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.name != "Level_01_CrystalCaves")
                return;

            GameObject player = FindPlayer();
            Transform playerStart = GameObject.Find("PlayerStart")?.transform;

            if (player != null)
            {
                ConfigurePlayer(player, playerStart);
            }

            RuntimeGameplayHud hud = RuntimeGameplayHud.Ensure();
            hud.BindPlayerHealth(player != null ? player.GetComponent<PlayerHealth>() : null);
            hud.SetObjective("Obiectiv: exploreaza pestera", true);

            ScoreManager.ResetScore();
            ConfigureCamera(player);
        }

        private static GameObject FindPlayer()
        {
            GameObject player = null;

            try
            {
                player = GameObject.FindGameObjectWithTag("Player");
            }
            catch (UnityException)
            {
                player = null;
            }

            return player != null ? player : GameObject.Find("Player");
        }

        private static void ConfigurePlayer(GameObject player, Transform playerStart)
        {
            if (player.GetComponent<PlayerHealth>() == null)
                player.AddComponent<PlayerHealth>();

            if (playerStart != null)
            {
                Vector3 position = playerStart.position;
                position.z = 0f;
                player.transform.position = position;
            }

            player.transform.localScale = Vector3.one * PlayerScale;

            int playerLayer = LayerMask.NameToLayer("Player");
            if (playerLayer >= 0)
                player.layer = playerLayer;

            int wallLayer = LayerMask.NameToLayer("Wall");
            if (playerLayer >= 0 && wallLayer >= 0)
                Physics2D.IgnoreLayerCollision(playerLayer, wallLayer, false);

            RaisePlayerSorting(player);

            try
            {
                player.tag = "Player";
            }
            catch (UnityException)
            {
                // The project already defines the tag in normal setup; this keeps fallback scenes resilient.
            }
        }

        private static void ConfigureCamera(GameObject player)
        {
            Camera camera = Camera.main;
            if (camera == null)
                return;

            camera.orthographic = true;
            camera.orthographicSize = LevelCameraSize;

            if (camera.GetComponent<AudioListener>() == null)
                camera.gameObject.AddComponent<AudioListener>();

            FollowCamera followCamera = camera.GetComponent<FollowCamera>();
            if (followCamera == null)
                followCamera = camera.gameObject.AddComponent<FollowCamera>();

            if (player != null)
                followCamera.SetTarget(player, true);
        }

        private static void RaisePlayerSorting(GameObject player)
        {
            foreach (SpriteRenderer renderer in player.GetComponentsInChildren<SpriteRenderer>(true))
            {
                int minimumOrder = renderer.gameObject.name.Contains("Weapon") ? 100 : 20;
                renderer.sortingOrder = Mathf.Max(renderer.sortingOrder, minimumOrder);
            }
        }
    }
}
