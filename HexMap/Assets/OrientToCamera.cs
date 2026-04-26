using System.Data;
using UnityEngine;

public class OrientToCamera : MonoBehaviour
{
    [SerializeField] GameObject cameraControl;
    [SerializeField] float xRotationCoef = .25f;



    private void Awake()
    {
        cameraControl = GameObject.Find("CameraControl");
    }
    void Update()
    {

        Quaternion camRot = cameraControl.transform.rotation;
        Vector3 rot = transform.rotation.eulerAngles;
        
        rot.x= camRot.eulerAngles.x*xRotationCoef;
        rot.y = camRot.eulerAngles.y;
        //Debug.Log(rot.y);

        transform.rotation = Quaternion.Euler(rot);
    }
}
