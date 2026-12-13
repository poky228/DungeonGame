namespace DungeonGame.Models
{
    public class Enemy : Character
    {
        public float Speed { get; }
        public int BiteCooldown { get; private set; }
        public bool IsHeavy { get; }

        public Enemy(float x, float y, bool isHeavy = false) : base(x, y, isHeavy? 64 : 48, isHeavy? 64 : 48, isHeavy? 100 : 50, isHeavy? 12 : 8)
        {
            IsHeavy = isHeavy;
            Speed = isHeavy ? 3f : 5f;
        }

        public void StartBiteCooldown()
        {
            BiteCooldown = 23;
        }

        public void TickBiteCooldown()
        {
            if (BiteCooldown > 0)
                BiteCooldown--;
        }
    }
}
