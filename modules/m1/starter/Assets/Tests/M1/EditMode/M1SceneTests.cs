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
                "Guarda tu escena como Assets/Scenes/M1.unity.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        T[] Components<T>() where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        [Test]
        public void SceneIsEnabledInBuildSettings()
        {
            Assert.That(EditorBuildSettings.scenes.Any(value => value.enabled && value.path == ScenePath), Is.True,
                "Agrega y habilita la escena M1 en la lista de escenas del Build Profile activo.");
        }

        [Test]
        public void OriginHasATrackedCameraAndEnabledInputActions()
        {
            var origins = Components<XROrigin>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(origins, Has.Length.EqualTo(1), "Configura exactamente un XR Origin activo en la escena.");
            var origin = origins[0];
            Assert.That(origin.Camera, Is.Not.Null, "Asigna la cámara en el campo Camera del XR Origin.");
            Assert.That(origin.Camera.transform.IsChildOf(origin.transform), Is.True,
                "La cámara del XR Origin debe estar dentro de la jerarquía del XR Origin.");
            var pose = origin.Camera.GetComponent<TrackedPoseDriver>();
            Assert.That(pose, Is.Not.Null, "Agrega a la cámara un Tracked Pose Driver (Input System).");
            Assert.That(pose.positionInput.action, Is.Not.Null,
                "Asigna una acción de posición al Tracked Pose Driver de la cámara.");
            Assert.That(pose.rotationInput.action, Is.Not.Null,
                "Asigna una acción de rotación al Tracked Pose Driver de la cámara.");
            var managers = Components<InputActionManager>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(managers.Any(value => value.actionAssets != null && value.actionAssets.Any(asset => asset != null)), Is.True,
                "Agrega un Input Action Manager activo con al menos un Input Action Asset asignado.");
        }

        [Test]
        public void SimulatorIsPresentAndEnabled()
        {
            var simulators = Components<XRDeviceSimulator>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(simulators, Has.Length.EqualTo(1), "Agrega a la escena un único prefab XR Device Simulator activo.");
        }

        [Test]
        public void BothControllersHaveTrackedRaysAndGrabInputs()
        {
            var rays = Components<XRRayInteractor>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(rays.Length, Is.GreaterThanOrEqualTo(2), "Configura un XR Ray Interactor activo en cada uno de los dos controladores.");
            var origin = Components<XROrigin>().FirstOrDefault(value => value.isActiveAndEnabled);
            Assert.That(origin, Is.Not.Null, "Configura un XR Origin activo en la escena.");
            foreach (var ray in rays)
            {
                Assert.That(ray.transform.IsChildOf(origin.transform), Is.True,
                    $"El rayo {ray.name} debe estar dentro de la jerarquía del XR Origin.");
                Assert.That(ray.GetComponentInParent<TrackedPoseDriver>(), Is.Not.Null,
                    $"El controlador del rayo {ray.name} necesita un Tracked Pose Driver.");
                Assert.That(ray.selectInput.ReadIsPerformed(), Is.False, $"El Select del rayo {ray.name} no debería estar activo en EditMode.");
                var action = ray.selectInput.inputActionReferencePerformed != null
                    ? ray.selectInput.inputActionReferencePerformed.action
                    : ray.selectInput.inputActionPerformed;
                Assert.That(action, Is.Not.Null, $"Asigna al Select del rayo {ray.name} la acción de grip del controlador.");
                Assert.That(action.bindings.Count, Is.GreaterThan(0), $"La acción Select del rayo {ray.name} necesita al menos un binding.");
                Assert.That(ray.maxRaycastDistance, Is.GreaterThan(0.5f),
                    $"La distancia máxima del rayo {ray.name} debe ser mayor que 0,5 m.");
            }
        }

        [Test]
        public void CubeHasUsableGrabPhysics()
        {
            var cubes = Components<XRGrabInteractable>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(cubes, Has.Length.EqualTo(1), "Configura un único cubo activo con XR Grab Interactable.");
            var cube = cubes[0];
            var body = cube.GetComponent<Rigidbody>();
            Assert.That(body, Is.Not.Null, "Agrega un Rigidbody al cubo agarrable.");
            Assert.That(body.mass, Is.GreaterThan(0f), "La masa del Rigidbody del cubo debe ser mayor que 0.");
            Assert.That(body.useGravity, Is.True, "Activa Use Gravity en el Rigidbody del cubo.");
            Assert.That(body.isKinematic, Is.False, "Desactiva Is Kinematic: el cubo sin agarrar debe responder a la física.");
            Assert.That(cube.GetComponentsInChildren<Collider>().Any(value => value.enabled && !value.isTrigger), Is.True,
                "El cubo necesita un Collider activo que no sea trigger.");
            Assert.That(cube.GetComponentInChildren<Renderer>(), Is.Not.Null, "El cubo necesita un Renderer para ser visible.");
        }

        [Test]
        public void InteractionManagerConnectsInteractorsAndCube()
        {
            var managers = Components<XRInteractionManager>().Where(value => value.isActiveAndEnabled).ToArray();
            Assert.That(managers, Has.Length.EqualTo(1), "Configura exactamente un XR Interaction Manager activo.");
            var cube = Components<XRGrabInteractable>().FirstOrDefault(value => value.isActiveAndEnabled);
            Assert.That(cube, Is.Not.Null, "Configura un cubo activo con XR Grab Interactable.");
            Assert.That(cube.interactionManager, Is.EqualTo(managers[0]),
                "El cubo debe usar el XR Interaction Manager de la escena.");
            foreach (var ray in Components<XRRayInteractor>().Where(value => value.isActiveAndEnabled))
            {
                Assert.That(ray.interactionManager, Is.EqualTo(managers[0]),
                    $"El rayo {ray.name} debe usar el XR Interaction Manager de la escena.");
                Assert.That((ray.interactionLayers.value & cube.interactionLayers.value) != 0, Is.True,
                    $"Las Interaction Layers del rayo {ray.name} y del cubo deben coincidir en al menos una capa.");
            }
        }
    }
}
