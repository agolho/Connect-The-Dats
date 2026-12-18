using UnityEngine;

namespace ConnectTheDats.Audio
{
    /// <summary>
    /// Plays the game's sound effects from a small, fixed set of audio sources (round robin),
    /// instead of creating and destroying a GameObject per sound.
    /// </summary>
    public sealed class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioClip connectClip;
        [SerializeField] private AudioClip[] mergeClips = new AudioClip[0];
        [SerializeField, Range(1, 16)] private int voices = 6;
        [Tooltip("Pitch added per dot in the chain, so longer chains sound higher.")]
        [SerializeField] private float pitchStep = 0.1f;

        private AudioSource[] _sources;
        private int _next;

        private void Awake()
        {
            _sources = new AudioSource[voices];
            for (var i = 0; i < voices; i++)
            {
                _sources[i] = gameObject.AddComponent<AudioSource>();
                _sources[i].playOnAwake = false;
            }
        }

        /// <param name="chainLength">How many dots the chain has now, starting at 1.</param>
        public void PlayConnect(int chainLength) => Play(connectClip, 1f + (chainLength - 1) * pitchStep);

        public void PlayMerge()
        {
            if (mergeClips.Length == 0) return;
            Play(mergeClips[Random.Range(0, mergeClips.Length)], 1f);
        }

        private void Play(AudioClip clip, float pitch)
        {
            if (clip == null) return;
            var source = _sources[_next];
            _next = (_next + 1) % _sources.Length;

            source.Stop();
            source.clip = clip;
            source.pitch = pitch;
            source.Play();
        }
    }
}
