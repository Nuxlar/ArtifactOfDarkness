using UnityEngine;
using RoR2;

namespace ArtifactOfDarkness
{
    public class FlashlightRotator : MonoBehaviour
    {
        GameObject camera;

        private void Start()
        {
            camera = GameObject.Find("Main Camera(Clone)");
        }

        private void FixedUpdate()
        {
            if (camera)
            {
                this.transform.localEulerAngles = new Vector3(camera.transform.localEulerAngles.x + 30f, camera.transform.localEulerAngles.y, camera.transform.localEulerAngles.z);
            }
        }
    }
}