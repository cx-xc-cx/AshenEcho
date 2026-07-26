using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Room")]
    public sealed class RoomConfig : StableConfig
    {
        [SerializeField] private string sceneName = "Room_01_Entrance";
        [SerializeField, Min(0)] private int enemyCount = 1;

        public string SceneName => sceneName;
        public int EnemyCount => enemyCount;
    }
}
