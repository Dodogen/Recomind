using System.Collections;
using System.Collections.Generic;
using _Recomind.Scripts.Configs;
using _Recomind.Scripts.Core;
using UnityEngine;

namespace _Recomind.Scripts.InitableSystems
{
    public class AudioManager : InitializableMonoBehaviour
    {
        [SerializeField] private SoundConfig soundConfig;
        [SerializeField] private int audioSourcesPoolSize;
        
        private Queue<AudioSource> _audioSources;
        private Dictionary<SoundId, AudioSource> _alreadyPlayingAudioSources;
        private Dictionary<SoundId, AudioSource> _pausedAudioSources;
        
        public override void Initialize()
        {
            _audioSources = new (audioSourcesPoolSize);
            _alreadyPlayingAudioSources = new ();
            _pausedAudioSources = new();  
            
            for (int i = 0; i < audioSourcesPoolSize; i++)
            {
                var go = new GameObject($"AudioSource_{i}");
                go.transform.SetParent(transform);
                var audioSource = go.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0f;
                audioSource.loop = false;
                _audioSources.Enqueue(audioSource);
            }
        }

        public IEnumerator PlayOnceById(SoundId soundId)
        {
            var source = GetConfiguredAudioSourceForAudio(soundId);
            
            _alreadyPlayingAudioSources.Add(soundId, source);

            source.Play();
            
            while(source.isPlaying) yield return null;

            foreach (var s in _alreadyPlayingAudioSources)
            {
                if(s.Value == source) _alreadyPlayingAudioSources.Remove(s.Key);
                break;
            }

            _audioSources.Enqueue(source);
        }

        public IEnumerator PlayLoopedById(SoundId soundId)
        {
            var source = GetConfiguredAudioSourceForAudio(soundId);
            source.loop = true;
            
            _alreadyPlayingAudioSources.Add(soundId, source);
            
            source.Play();
            
            while(source.isPlaying) yield return null;
            
            foreach (var s in _alreadyPlayingAudioSources)
            {
                if(s.Value == source) _alreadyPlayingAudioSources.Remove(s.Key);
                break;
            }
            
            _audioSources.Enqueue(source);
        }

        public void StopById(SoundId soundId)
        {
            if (_alreadyPlayingAudioSources.TryGetValue(soundId, out var source))
            {
                source.Stop();
                _pausedAudioSources.Remove(soundId);
                _audioSources.Enqueue(source);
            }
            else
            {
                Debug.LogError($"AudioManager::StopById: SoundId {soundId} does not playing now");
            }
        }

        public void PauseById(SoundId soundId)
        {
            if (_alreadyPlayingAudioSources.TryGetValue(soundId, out var source))
            {
                source.Pause();
                _pausedAudioSources.Add(soundId, source);
            }
            else
            {
                Debug.LogError($"AudioManager::PauseById: SoundId {soundId} does not playing now");
            }
        }

        public void ResumeById(SoundId soundId)
        {
            if (_pausedAudioSources.TryGetValue(soundId, out var source))
            {
                source.UnPause();
                _pausedAudioSources.Remove(soundId);
            }
            else
            {
                Debug.LogError($"AudioManager::PauseById: SoundId {soundId} does not in paused list");
            }
        }

        public void SetVolumeForAudioType(SoundType type, float value)
        {
            switch (type)
            {
                case SoundType.Master: soundConfig.MasterVolume = value; break;
                case SoundType.Sfx: soundConfig.SfxVolume = value; break;
                default: Debug.LogError($"Sound type: {type} does not configured"); break;
            }
        }

        //TODO add limited growth of pool if needed
        private AudioSource GetConfiguredAudioSourceForAudio(SoundId soundId)
        {
            var soundItem = soundConfig.GetSoundItemById(soundId);

            if (soundItem == null)
            {
                Debug.LogError($"AudioManager: Could not find sound item with id {soundId}");
                return null;
            }

            if (soundItem.AudioClip == null)
            {
                Debug.LogError($"AudioManager: Could not find audio clip for id {soundId}");
            }

            if (!_audioSources.TryDequeue(out var audioSource))
            {
                Debug.LogError($"AudioManager: Could not find any audio source for sound item with id {soundId}");
                return null;
            }
            
            audioSource.clip = soundItem.AudioClip;
            audioSource.volume = soundItem.Volume;
            audioSource.loop = false;
            
            return audioSource;
        }
    }
}