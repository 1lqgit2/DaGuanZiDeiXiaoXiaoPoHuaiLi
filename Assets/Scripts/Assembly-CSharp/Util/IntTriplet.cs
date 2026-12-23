using System;

namespace Util
{
	[Serializable]
	public struct IntTriplet : IEquatable<IntTriplet>
	{
		public int x;

		public int y;

		public int z;

		public IntTriplet(int x, int y, int z)
		{
			this.x = 0;
			this.y = 0;
			this.z = 0;
		}

		public bool Equals(IntTriplet other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public int GetVolume()
		{
			return 0;
		}

		public static bool operator ==(IntTriplet a, IntTriplet b)
		{
			return false;
		}

		public static bool operator !=(IntTriplet a, IntTriplet b)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
