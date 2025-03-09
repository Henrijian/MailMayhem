using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraMenuMove : MonoBehaviour
{

    [SerializeField]
    GameObject cameraObject;
    [SerializeField]
    GameObject[] targetCameraPoints;
    public List<string> targetCameraNames = new List<string>();
    private int activeCameraNum;

    const float speedMoveStreet = 1.0f;
    const float speedRotateRotary = 5.0f;

    [SerializeField]
    GameObject targetCameraFlyingQueryChan;
    [SerializeField]
    GameObject targetCameraAIDrivingCar;


    // Use this for initialization
    void Start()
    {
        foreach (GameObject targetCameraPoint in targetCameraPoints)
        {
            targetCameraNames.Add(targetCameraPoint.name);
        }
        InvokeRepeating("NextCamera", 2.0f, 3.0f);
    }

    // Update is called once per frame
    void Update()
    {

        switch (activeCameraNum)
        {

            case 0:
                cameraObject.transform.Translate(Vector3.forward * Time.deltaTime * speedMoveStreet * 3);
                break;
            case 1:
                cameraObject.transform.Rotate(Vector3.forward * Time.deltaTime * speedRotateRotary);
                break;
            case 2:
                cameraObject.transform.Translate(Vector3.back * Time.deltaTime * speedMoveStreet * 3);
                break;
            case 3:
                cameraObject.transform.Translate(Vector3.left * Time.deltaTime * speedMoveStreet * 3);
                break;
            case 4:
                cameraObject.transform.Translate(Vector3.down * Time.deltaTime * speedMoveStreet * 3);
                break;
            case 5:
                cameraObject.transform.Translate(Vector3.forward * Time.deltaTime * speedMoveStreet * 3);
                if (cameraObject.transform.localPosition.z < -52.0f)
                {
                    ChangeCamera(5);
                }
                break;

            case 6:
                cameraObject.transform.Translate(Vector3.forward * Time.deltaTime * speedMoveStreet * 3);
                if (cameraObject.transform.localPosition.z > -15.0f)
                {
                    ChangeCamera(6);
                }
                break;

            case 7:
                cameraObject.transform.Translate(Vector3.forward * Time.deltaTime * speedMoveStreet * 3);
                if (cameraObject.transform.localPosition.z > -23.0f)
                {
                    ChangeCamera(7);
                }
                break;

            case 8:
                cameraObject.transform.Rotate(Vector3.up * Time.deltaTime * speedRotateRotary * 3);
                break;
        }



    }

    void NextCamera()
    {
        // int newCameraNum = (activeCameraNum + 1) % (targetCameraPoints.Length + 1);
        int newCameraNum = (activeCameraNum + 1) % targetCameraPoints.Length;
        ChangeCamera(newCameraNum);
    }

    public void ChangeCamera(int targetCameraNumber)
    {

        activeCameraNum = targetCameraNumber;
        // if (targetCameraNumber == targetCameraPoints.Length)
        // {
        //     // cameraObject.transform.parent = targetCameraAIDrivingCar.transform;
        //     // cameraObject.transform.localPosition = new Vector3(0, 1.3f, -2.42f);
        //     // cameraObject.transform.localEulerAngles = new Vector3(0, 0, 0);
        //     activeCameraNum = -1;
        // }
        if (targetCameraNumber < 100)
        {
            cameraObject.transform.parent = null;
            cameraObject.transform.localPosition = targetCameraPoints[targetCameraNumber].transform.localPosition;
            cameraObject.transform.localEulerAngles = targetCameraPoints[targetCameraNumber].transform.localEulerAngles;
        }
        else if (targetCameraNumber == 100)
        {
            cameraObject.transform.parent = targetCameraFlyingQueryChan.transform;
            cameraObject.transform.localPosition = new Vector3(0, 0, 0);
            cameraObject.transform.localEulerAngles = new Vector3(0, 0, 0);
        }
        else if (targetCameraNumber == 200)
        {
            cameraObject.transform.parent = targetCameraAIDrivingCar.transform;
            cameraObject.transform.localPosition = new Vector3(0, 0, 0);
            cameraObject.transform.localEulerAngles = new Vector3(0, 0, 0);
        }
    }
}
