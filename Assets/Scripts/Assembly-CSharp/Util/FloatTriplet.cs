using System;

namespace Util
{
	[Serializable]
	public struct FloatTriplet : IEquatable<FloatTriplet>
	{
		public float x;

		public float y;

		public float z;

		private const float HashPrecision = 0.0001f;

		public FloatTriplet(float x, float y, float z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		private static int Quantize(float v)
		{
			return MathfRoundToInt(v / HashPrecision);
		}

		private static int MathfRoundToInt(float v)
		{
			return (int)System.Math.Round(v);
		}

		public override int GetHashCode()
		{
			unchecked
			{
				int hash = 17;
				hash = hash * 31 + Quantize(x);
				hash = hash * 31 + Quantize(y);
				hash = hash * 31 + Quantize(z);
				return hash;
			}
		}

		public float GetVolume()
		{
			return System.Math.Abs(x * y * z);
		}

		public bool Equals(FloatTriplet other)
		{
			return AlmostEqual(x, other.x) && AlmostEqual(y, other.y) && AlmostEqual(z, other.z);
		}

		public override bool Equals(object obj)
		{
			return obj is FloatTriplet other && Equals(other);
		}

		public static bool operator ==(FloatTriplet a, FloatTriplet b)
		{
			return a.Equals(b);
		}

		public static bool operator !=(FloatTriplet a, FloatTriplet b)
		{
			return !a.Equals(b);
		}

		public override string ToString()
		{
			return $"({x}, {y}, {z})";
		}

		private static bool AlmostEqual(float a, float b)
		{
			return System.Math.Abs(a - b) <= HashPrecision * 2f;
		}
	}
}
