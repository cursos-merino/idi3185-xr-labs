using System.Linq;
using NUnit.Framework;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace IDI3185.M1.EditModeTests
{
    public class M1SceneTests
    {
        const string ScenePath = "Assets/Scenes/M1.unity";
        Scene scene;

        [SetUp]
        public void LoadScene()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath), Is.Not.Null,
                "Save your scene as Assets/Scenes/M1.unity.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        T[] Components<T>() where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        [Test]
        public void SceneIsEnabledInBuildSettings()
        {
            Assert.That(EditorBuildSettings.scenes.Any(value => value.enabled && value.path == ScenePath), Is.True,
                "Add the M1 scene to the active Build Profile scene list.");
        }

        [Test]
        public void OriginHasATrackedCameraAndEnabledInputActions()
        {
            var origins = Components<XROrigin>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(origins, Has.Length.EqualTo(1), "Configure exactly one active XR Origin.");
            var origin = origins[0];
            Assert.That(origin.Camera, Is.Not.Null, "Assign the XR Origin camera.");
            Assert.That(origin.Camera.transform.IsChildOf(origin.transform), Is.True);
            var pose = origin.Camera.GetComponent<TrackedPoseDriver>();
            Assert.That(pose, Is.Not.Null, "Use Input System tracking for the camera.");
            Assert.That(pose.positionInput.action, Is.Not.Null);
            Assert.That(pose.rotationInput.action, Is.Not.Null);
            var managers = Components<InputActionManager>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(managers.Any(value => value.actionAssets != null && value.actionAssets.Any(asset => asset != null)), Is.True,
                "Enable the input actions with an Input Action Manager.");
        }

        [Test]
        public void SimulatorIsPresentAndEnabled()
        {
            var simulators = Components<XRDeviceSimulator>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(simulators, Has.Length.EqualTo(1), "Add one active XR Device Simulator prefab.");
        }

        [Test]
        public void BothControllersHaveTrackedRaysAndGrabInputs()
        {
            var rays = Components<XRRayInteractor>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(rays.Length, Is.GreaterThanOrEqualTo(2), "Configure a ray interactor for each controller.");
            var origin = Components<XROrigin>().FirstOrDefault(value => value.isActiveAndEnabled);
            Assert.That(origin, Is.Not.Null);
            foreach (var ray in rays)
            {
                Assert.That(ray.transform.IsChildOf(origin.transform), Is.True);
                Assert.That(ray.GetComponentInParent<TrackedPoseDriver>(), Is.Not.Null);
                Assert.That(ray.selectInput.ReadIsPerformed(), Is.False, "No grip should be held in EditMode.");
                var action = ray.selectInput.inputActionReferencePerformed != null
                    ? ray.selectInput.inputActionReferencePerformed.action
                    : ray.selectInput.inputActionPerformed;
                Assert.That(action, Is.Not.Null, "Bind Select to the controller's grip action.");
                Assert.That(action.bindings.Count, Is.GreaterThan(0), "Select needs at least one input binding.");
                Assert.That(ray.maxRaycastDistance, Is.GreaterThan(0.5f));
            }
        }

        [Test]
        public void CubeHasUsableGrabPhysics()
        {
            var cubes = Components<XRGrabInteractable>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(cubes, Has.Length.EqualTo(1), "Configure one active grabbable training cube.");
            var cube = cubes[0];
            var body = cube.GetComponent<Rigidbody>();
            Assert.That(body, Is.Not.Null);
            Assert.That(body.mass, Is.GreaterThan(0f));
            Assert.That(body.useGravity, Is.True);
            Assert.That(body.isKinematic, Is.False, "The unselected cube must respond to physics.");
            Assert.That(cube.GetComponentsInChildren<Collider>().Any(value => value.enabled && !value.isTrigger), Is.True);
            Assert.That(cube.GetComponentInChildren<Renderer>(), Is.Not.Null);
        }

        [Test]
        public void InteractionManagerConnectsInteractorsAndCube()
        {
            var managers = Components<XRInteractionManager>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(managers, Has.Length.EqualTo(1));
            var cube = Components<XRGrabInteractable>().FirstOrDefault(value => value.isActiveAndEnabled);
            Assert.That(cube, Is.Not.Null);
            Assert.That(cube.interactionManager, Is.EqualTo(managers[0]));
            foreach (var ray in Components<XRRayInteractor>().Where(value => value.isActiveAndEnabled))
            {
                Assert.That(ray.interactionManager, Is.EqualTo(managers[0]));
                Assert.That((ray.interactionLayers.value & cube.interactionLayers.value) != 0, Is.True,
                    "The controller and cube interaction layers must overlap.");
            }
        }
    }
}
