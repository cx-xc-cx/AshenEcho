using System;

namespace AshenEcho.Core
{
    public sealed class RoomRuntimeState
    {
        public RoomRuntimeState(int enemyCount)
        {
            RemainingEnemies = Math.Max(0, enemyCount);
        }

        public int RemainingEnemies { get; private set; }
        public bool ExitOpen => RemainingEnemies == 0;

        public void RegisterEnemyDefeated()
        {
            RemainingEnemies = Math.Max(0, RemainingEnemies - 1);
        }
    }
}
