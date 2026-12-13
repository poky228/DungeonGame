namespace DungeonGame.Models
{
    public abstract class Character
    {
        public float X { get; protected set; }
        public float Y { get; protected set; }
        public int Width { get; protected set; }
        public int Height { get; protected set; }
        public int Health { get; protected set; }
        public int Damage { get; protected set; }
        public RectangleF Bounds => new RectangleF(X, Y, Width, Height);
        public float CenterX => X + Width / 2f;
        public float CenterY => Y + Height / 2f;


        protected Character(float x, float y, int width, int height, int health, int damage)
        {
                        X = x;
            Y = y;
            Width = width;
            Height = height;
            Health = health;
            Damage = damage;
        }

        public void Move(float deltaX, float deltaY)
        {
            X += deltaX;
            Y += deltaY;
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0)
                return;
            Health -= damage;
            if (Health < 0)
                Health = 0;
        }
    }
}
