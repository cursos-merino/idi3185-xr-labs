using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace IDI3185.M1.PlayModeTests
{
    public class M1InteractionTests
    {
        readonly List<InputDevice> testDevices = new List<InputDevice>();

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            // A batch editor has no native keyboard/mouse, while the sample HUD
            // expects those bindings to resolve before its Start method runs.
            if (Keyboard.current == null)
                testDevices.Add(InputSystem.AddDevice<Keyboard>());
            if (Mouse.current == null)
                testDevices.Add(InputSystem.AddDevice<Mouse>());
            InputSystem.Update();
            Assert.That(Application.CanStreamedLevelBeLoaded("M1"), Is.True,
                "Enable Assets/Scenes/M1.unity in the Build Profile scene list.");
            yield return SceneManager.LoadSceneAsync("M1", LoadSceneMode.Single);
            yield return null;
            yield return new WaitForFixedUpdate();
        }

        [UnityTearDown]
        public IEnumerator UnloadSceneAndRemoveTestDevices()
        {
            // Stop the sample UI before removing the devices its actions reference.
            var scene = SceneManager.GetActiveScene();
            if (scene.name == "M1")
            {
                var cleanup = SceneManager.CreateScene("M1 Test Cleanup");
                SceneManager.SetActiveScene(cleanup);
                yield return SceneManager.UnloadSceneAsync(scene);
            }
            foreach (var device in testDevices)
                if (device.added)
                    InputSystem.RemoveDevice(device);
            testDevices.Clear();
        }

        static XRGrabInteractable Cube() => Object.FindObjectsByType<XRGrabInteractable>(FindObjectsSortMode.None).Single();
        static XRRayInteractor Ray() => Object.FindObjectsByType<XRRayInteractor>(FindObjectsSortMode.None).First();

        [UnityTest]
        public IEnumerator RayActuallyHitsTheGrabbableCube()
        {
            var cube = Cube();
            var ray = Ray();
            var probe = new GameObject("M1 Test Ray Origin").transform;
            probe.position = cube.transform.position + Vector3.back;
            probe.rotation = Quaternion.LookRotation(Vector3.forward);
            ray.rayOriginTransform = probe;
            Physics.SyncTransforms();
            yield return null;
            yield return null;
            Assert.That(ray.TryGetCurrent3DRaycastHit(out var hit), Is.True,
                "The XR Ray Interactor must perform a real physics raycast.");
            Assert.That(hit.collider.GetComponentInParent<XRGrabInteractable>(), Is.EqualTo(cube));
            Object.Destroy(probe.gameObject);
        }

        [UnityTest]
        public IEnumerator SelectingMovingAndReleasingChangesTheCubeState()
        {
            var cube = Cube();
            var ray = Ray();
            ray.StartManualInteraction((IXRSelectInteractable)cube);
            yield return null;
            Assert.That(cube.isSelected, Is.True);
            Assert.That(cube.interactorsSelecting.Contains(ray), Is.True);
            var target = cube.transform.position + new Vector3(0.25f, 0.4f, 0f);
            ray.attachTransform.position = target;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(Vector3.Distance(cube.transform.position, ray.attachTransform.position), Is.LessThan(0.15f),
                "A selected cube must follow the interactor attachment point.");
            ray.EndManualInteraction();
            yield return null;
            Assert.That(cube.isSelected, Is.False);
            var body = cube.GetComponent<Rigidbody>();
            Assert.That(body.isKinematic, Is.False);
            body.linearVelocity = Vector3.zero;
            var releaseHeight = body.position.y;
            yield return new WaitForSeconds(0.2f);
            Assert.That(body.position.y, Is.LessThan(releaseHeight), "The released cube must respond to gravity.");
        }
    }
}
