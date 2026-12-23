using System.Collections.Generic;
using Gameplay.Particles;

namespace Gameplay.Objects
{
	public class ObjectParticleMaps
	{
		public static readonly Dictionary<(ObjectType type, int volume), ParticleType> TntExplodeParticles;

		public static readonly Dictionary<(ObjectType type, int volume), ParticleType> PlayParticles;
	}
}
