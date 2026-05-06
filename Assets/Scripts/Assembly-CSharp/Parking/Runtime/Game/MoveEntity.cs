using System.Collections.Generic;
using Framework.ForRuntime.PoolModule;
using UnityEngine;

namespace Parking.Runtime.Game
{
	public abstract class MoveEntity : GameObjPoolBase
	{
		private float OLPDNLPAMNK;

		private float JNACBEIBBIO;

		private bool OHFCDABBEPO;

		private List<Vector3> PNPCCKFDKJK;

		private int ILPCLEFJBEF;

		private bool GIJNLCOBMEC;

		private int GAFDHCAHJLF;

		private int KBLGGKANIDH;

		private Vector3 KKAIDELEJHI;

		private Vector3 FIBLNNGIMLN;

		private bool KGMGHIJLJLN;

		private Quaternion CBFBBKNEBBA;

		private bool BCGKHGKLFLC;

		public bool IsMoving => false;

		protected virtual void Update()
		{
		}

		protected abstract void CFLBIDLANMA(int CHBKGAADGBO, int MCOANMJICAE);

		protected abstract void LIHGNEGOOCJ(float OBNCOIHFOKM);

		protected virtual float LECMEHOCEOL(float PIAFEHBOMJN, float AMKDBFMNKCL)
		{
			return 0f;
		}

		public void PopulateData(List<Vector3> JHCPHCFEIIK, bool FNCHKMEGGCH = true, bool KEKJJMOAOAI = true)
		{
		}

		protected abstract void EHDKPDIICEA(float HIDJPEINKJB);

		protected void FCHLNFEBKJI(float AMKDBFMNKCL, float BILPOOCAIJK)
		{
		}

		protected virtual void EJABDIBPNDF()
		{
		}

		protected override void KBHHOGGBECO()
		{
		}
	}
}
