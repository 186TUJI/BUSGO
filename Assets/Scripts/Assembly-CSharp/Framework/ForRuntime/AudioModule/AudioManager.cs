using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Framework.ForRuntime.AudioModule
{
	[JACIKKAPNDK("Audio")]
	public class AudioManager : MonoSingleton<AudioManager>
	{
		private sealed class KNLGCEDEMOG
		{
			public AudioManager _003C_003E4__this;

			public EEABPIIPCDF InKey;

			public float InFadeTime;

			internal void ENNPCOFBLMD(AudioClip InClip, int _)
			{
			}
		}

		private sealed class NEAIJOIDNHK
		{
			public AudioManager _003C_003E4__this;

			public HPPEGCMPBAF InKey;

			internal void BKHKDKJLNLD(AudioClip InClip, int InLoadTIme)
			{
			}
		}

		private sealed class EAELGBAANKE
		{
			public AudioManager _003C_003E4__this;

			public HPPEGCMPBAF InKey;

			internal void EPKEMAHIAKE(AudioClip InClip, int InLoadTIme)
			{
			}
		}

		private sealed class NMFMCDOEGEH : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Action<AudioClip, int> InResult;

			public string InAudioName;

			private DateTime _003Cnow_003E5__2;

			private AsyncOperationHandle<AudioClip> _003Chandle_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public NMFMCDOEGEH(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const string FCNOGAFEBKF = "MusicSwitchKey";

		private const string EIBCCIGJGFH = "MusicVolumeKey";

		private bool GCJJGBOIHOC;

		private int CHDPDNAGOEH;

		private AudioSource EACKFGCJEJH;

		private EEABPIIPCDF DIMNDCFPEPB;

		private readonly string[] DKEIPMFCGPM;

		private Coroutine OMAIGOPOEFI;

		private const string OCFJIKBOLFD = "SoundSwitchKey";

		private const string KMMBFEKKOON = "SoundVolumeKey";

		private bool KFKKFFLJOCE;

		private int LGFJGADPAJB;

		private readonly Dictionary<HPPEGCMPBAF, AudioClip> MKCBGBOLLCL;

		private readonly List<AudioSource> LNJDOOBIDDI;

		private readonly Dictionary<HPPEGCMPBAF, AudioSource> BFCOLOOFAAA;

		private readonly string[] FCIAAHLJDNH;

		public bool MusicSwitch
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int MusicVolume
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool SoundSwitch
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int SoundVolume
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public void PlayLoopSound(HPPEGCMPBAF DBHHJGAHNKO)
		{
		}

		private AudioSource BJDFKJKGMMD()
		{
			return null;
		}

		public void PlaySound(HPPEGCMPBAF DBHHJGAHNKO)
		{
		}

		[IteratorStateMachine(typeof(NMFMCDOEGEH))]
		private IEnumerator KDCBEPIIGKG(string NBMMGMAOODJ, Action<AudioClip, int> EIGKKCNMOLM)
		{
			return null;
		}

		public void StopLoopSound(HPPEGCMPBAF AAJHLLMHMBM)
		{
		}

		public void StopMusic()
		{
		}

		private bool OELBAAEDBPP(HPPEGCMPBAF CNHHGNDMPDN, out AudioSource OBMPPMLILIH)
		{
			OBMPPMLILIH = null;
			return false;
		}

		public void PlayMusic(EEABPIIPCDF DBHHJGAHNKO, float NLLBKFGBBPG = 0f)
		{
		}

		public void UnPauseMusic()
		{
		}

		public void Initialize()
		{
		}

		public void StopSound()
		{
		}

		public void PauseMusic()
		{
		}
	}
}
