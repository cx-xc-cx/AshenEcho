using AshenEcho.Gameplay;
using AshenEcho.Infrastructure;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenEcho.UI
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class ExitPortal : MonoBehaviour
    {
        [SerializeField] private RoomController room;
        [SerializeField] private WaveRoomController waveRoom;
        [SerializeField] private string destinationScene = "Title";
        [SerializeField] private bool requireRoomReward;
        private bool loading;

        public void Configure(RoomController configuredRoom)
        {
            room = configuredRoom;
            waveRoom = null;
        }

        public void Configure(
            WaveRoomController configuredRoom,
            string configuredDestination,
            bool configuredRequireRoomReward = false)
        {
            waveRoom = configuredRoom;
            room = null;
            destinationScene = configuredDestination;
            requireRoomReward = configuredRequireRoomReward;
        }

        public void ConfigureDestination(string configuredDestination)
        {
            destinationScene = configuredDestination;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            bool canExit = (room != null && room.ExitOpen) ||
                           (waveRoom != null && waveRoom.ExitOpen);
            if (canExit && requireRoomReward && waveRoom != null)
            {
                canExit = RunProgress.Session.HasClaimedRoomReward(waveRoom.RoomId);
            }

            if (canExit && !loading &&
                other.GetComponentInParent<PlayerController2D>() != null)
            {
                loading = true;
                if (HotUpdateRuntime.AssetService.IsInitialized)
                {
                    StartCoroutine(HotUpdateRuntime.LoadSceneAsync(
                        destinationScene,
                        () => { },
                        error =>
                        {
                            loading = false;
                            Debug.LogError(error);
                        }));
                }
                else
                {
                    SceneManager.LoadScene(destinationScene);
                }
            }
        }
    }
}
