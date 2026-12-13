namespace DungeonGame.Models
{
    public class Player : Character
    {
        public Player() : base(928, 1006, 64, 64, 100, 10)
        {
        }

        public void Heal(int amount)
        {
            if (amount <= 0)
                return;
            Health = Math.Min(100, Health + amount);
        }
    }
}
