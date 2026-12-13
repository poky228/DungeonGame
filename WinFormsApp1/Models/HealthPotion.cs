namespace DungeonGame.Models
{
    public class HealthPotion
    {
        public float X { get; }
        public float Y { get; }
        public int HealAmount { get; } = 20;

        public HealthPotion(float x, float y)
        {
            X = x;
            Y = y;
        }
    }
}
