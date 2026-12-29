using System;

namespace Petrecord.Definition
{
    /// <summary>Unity非依存の2次元座標</summary>
    public readonly struct Vector2 : IEquatable<Vector2>
    {
        public readonly float X;
        public readonly float Y;

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public bool Equals(Vector2 other) => X.Equals(other.X) && Y.Equals(other.Y);

        public override bool Equals(object obj) => obj is Vector2 other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Y);

        public static bool operator ==(Vector2 left, Vector2 right) => left.Equals(right);

        public static bool operator !=(Vector2 left, Vector2 right) => !left.Equals(right);

        public static Vector2 operator +(Vector2 left, Vector2 right) =>
            new(left.X + right.X, left.Y + right.Y);

        public static Vector2 operator -(Vector2 left, Vector2 right) =>
            new(left.X - right.X, left.Y - right.Y);

        public static Vector2 operator *(Vector2 vector, float scalar) =>
            new(vector.X * scalar, vector.Y * scalar);

        public static Vector2 operator *(float scalar, Vector2 vector) => vector * scalar;

        /// <summary>
        /// ２つのベクトルを結んだベクトルの大きさを求めるメソッド
        /// </summary>
        /// <param name="start">始点</param>
        /// <param name="end">終点</param>
        /// <returns>２つのベクトルを結んだベクトルの大きさ</returns>
        public static float Magnitude(Vector2 start, Vector2 end) =>
            (float)Math.Sqrt(SquaredDistance(start, end));

        /// <summary>
        /// ２つのベクトルを結んだベクトルの２乗の大きさを求めるメソッド
        /// </summary>
        /// <param name="start">始点</param>
        /// <param name="end">終点</param>
        /// <returns>２つのベクトルを結んだベクトルの２乗の大きさ</returns>
        public static float SqrMagnitude(Vector2 start, Vector2 end) =>
            (float)SquaredDistance(start, end);

        private static double SquaredDistance(Vector2 start, Vector2 end)
        {
            var differenceX = (double)start.X - end.X;
            var differenceY = (double)start.Y - end.Y;
            return differenceX * differenceX + differenceY * differenceY;
        }

        public static Vector2 Zero => new(0, 0);
        public static Vector2 One => new(1, 1);
        public static Vector2 Right => new(1, 0);
        public static Vector2 Up => new(0, 1);

        /// <summary>
        /// ベクトルを正規化するメソッド
        /// </summary>
        /// <param name="vector">正規化するベクトル</param>
        /// <returns>正規化されたベクトル。入力がゼロベクトルならゼロベクトル。</returns>
        public static Vector2 Normalized(Vector2 vector)
        {
            var magnitude = Math.Sqrt(SquaredDistance(Zero, vector));
            if (magnitude == 0)
                return Zero;

            return new Vector2((float)(vector.X / magnitude), (float)(vector.Y / magnitude));
        }

        /// <summary>
        /// ランダムな正規化されたベクトルを返すメソッド
        /// </summary>
        /// <param name="random">ランダムクラス</param>
        /// <returns>正規化されたベクトル</returns>
        public static Vector2 RandomNormalizedDirection(Random random)
        {
            if (random == null) return Right;
            var degree = random.NextDouble() * 360.0;
            var radians = degree * (Math.PI / 180.0);

            return new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians));
        }
    }
}
