using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Voxta.Model.Shared;

namespace Voxta.GameEngine.Tests
{
    public sealed class VoxtaCompanionPrefabTests
    {
        [UnityTest]
        public IEnumerator PrefabContainsBoundComponentsWithSafeDefaults()
        {
            var prefab = Resources.Load<GameObject>("VoxtaCompanion");
            Assert.That(prefab, Is.Not.Null);

            var instance = Object.Instantiate(prefab);
            yield return null;

            var companion = instance.GetComponent<VoxtaCompanion>();
            var speechPlayer = instance.GetComponent<VoxtaSpeechPlayer>();
            var microphone = instance.GetComponent<VoxtaMicrophone>();
            var actions = instance.GetComponent<VoxtaActions>();
            var audioSource = instance.GetComponent<AudioSource>();

            Assert.That(companion, Is.Not.Null);
            Assert.That(speechPlayer, Is.Not.Null);
            Assert.That(microphone, Is.Not.Null);
            Assert.That(actions, Is.Not.Null);
            Assert.That(audioSource, Is.Not.Null);
            Assert.That(companion.SpeechPlayer, Is.SameAs(speechPlayer));
            Assert.That(companion.Microphone, Is.SameAs(microphone));
            Assert.That(companion.Actions, Is.SameAs(actions));
            Assert.That(speechPlayer.AudioSource, Is.SameAs(audioSource));
            Assert.That(actions.ContextKey, Is.EqualTo("Unity"));
            Assert.That(companion.enabled, Is.False);
            Assert.That(microphone.enabled, Is.False);
            Assert.That(audioSource.playOnAwake, Is.False);
            Assert.That(instance.GetComponent<AudioListener>(), Is.Null);
            var localServerAudioInput = (bool)typeof(VoxtaCompanion)
                .GetField("localServerAudioInput", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .GetValue(companion);
            Assert.That(localServerAudioInput, Is.False);

            Object.Destroy(instance);
        }

        [Test]
        public void AudioInputIsDisabledWithoutUnityMicrophoneUnlessTheServerMicrophoneIsChosen()
        {
            Assert.That(VoxtaCompanion.AudioInputFor(true, false), Is.EqualTo(AudioInputClientCapabilities.WebSocketStream));
            Assert.That(VoxtaCompanion.AudioInputFor(true, true), Is.EqualTo(AudioInputClientCapabilities.WebSocketStream));
            // None would make a local server record from its own microphone.
            Assert.That(VoxtaCompanion.AudioInputFor(false, false), Is.EqualTo(AudioInputClientCapabilities.Disabled));
            Assert.That(VoxtaCompanion.AudioInputFor(false, true), Is.EqualTo(AudioInputClientCapabilities.None));
        }

        [Test]
        public void SetCharacterIdAcceptsOnlyGuids()
        {
            var gameObject = new GameObject("Companion");
            gameObject.SetActive(false);
            try
            {
                var companion = gameObject.AddComponent<VoxtaCompanion>();
                Assert.Throws<System.ArgumentException>(() => companion.SetCharacterId(""));
                Assert.Throws<System.ArgumentException>(() => companion.SetCharacterId("not-a-guid"));

                const string id = "11111111-2222-3333-4444-555555555555";
                companion.SetCharacterId(id);
                Assert.That(companion.CharacterId, Is.EqualTo(id));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void ComponentAccessorsResolveBeforeCompanionAwake()
        {
            var gameObject = new GameObject("Companion");
            gameObject.SetActive(false);
            try
            {
                var companion = gameObject.AddComponent<VoxtaCompanion>();
                var actions = gameObject.AddComponent<VoxtaActions>();
                var microphone = gameObject.AddComponent<VoxtaMicrophone>();

                Assert.That(companion.Actions, Is.SameAs(actions));
                Assert.That(companion.Microphone, Is.SameAs(microphone));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }
    }
}
