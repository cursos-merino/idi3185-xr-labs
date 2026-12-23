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
                "Agrega y habilita Assets/Scenes/M1.unity en la lista de escenas del Build Profile activo.");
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

        static XRGrabInteractable Cube()
        {
            var cubes = Object.FindObjectsByType<XRGrabInteractable>(FindObjectsSortMode.None);
            Assert.That(cubes, Has.Length.EqualTo(1), "La escena debe tener un único cubo activo con XR Grab Interactable.");
            return cubes[0];
        }

        static XRRayInteractor Ray()
        {
            var rays = Object.FindObjectsByType<XRRayInteractor>(FindObjectsSortMode.None);
            Assert.That(rays, Is.Not.Empty, "La escena debe tener al menos un XR Ray Interactor activo.");
            return rays[0];
        }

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
                "El XR Ray Interactor debe detectar el cubo con un raycast físico real.");
            Assert.That(hit.collider.GetComponentInParent<XRGrabInteractable>(), Is.EqualTo(cube),
                "El rayo debe impactar el collider del cubo agarrable.");
            Object.Destroy(probe.gameObject);
        }

        [UnityTest]
        public IEnumerator SelectingMovingAndReleasingChangesTheCubeState()
        {
            var cube = Cube();
            var ray = Ray();
            ray.StartManualInteraction((IXRSelectInteractable)cube);
            yield return null;
            Assert.That(cube.isSelected, Is.True, "El cubo debe quedar seleccionado al agarrarlo con el rayo.");
            Assert.That(cube.interactorsSelecting.Contains(ray), Is.True,
                "El rayo que agarra el cubo debe figurar entre sus interactores.");
            var target = cube.transform.position + new Vector3(0.25f, 0.4f, 0f);
            ray.attachTransform.position = target;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(Vector3.Distance(cube.transform.position, ray.attachTransform.position), Is.LessThan(0.15f),
                "El cubo agarrado debe seguir el punto de anclaje del controlador.");
            ray.EndManualInteraction();
            yield return null;
            Assert.That(cube.isSelected, Is.False, "El cubo debe soltarse al terminar la selección.");
            var body = cube.GetComponent<Rigidbody>();
            Assert.That(body, Is.Not.Null, "Agrega un Rigidbody al cubo agarrable.");
            Assert.That(body.isKinematic, Is.False, "Al soltarlo, el cubo debe volver a responder a la física.");
            body.linearVelocity = Vector3.zero;
            var releaseHeight = body.position.y;
            yield return new WaitForSeconds(0.2f);
            Assert.That(body.position.y, Is.LessThan(releaseHeight), "El cubo soltado debe caer por efecto de la gravedad.");
        }
    }
}
