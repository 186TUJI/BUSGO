using UnityEngine;

namespace Parking.Runtime.Game
{
	public class GameEffectPoolItemParticle : GameEffectPoolItem
	{
		[SerializeField]
		private ParticleSystem m_Particle;

		public ParticleSystem Particle => null;
	}
}
