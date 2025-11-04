using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{


    public Transform camTarget;
    public float height = 5f;
    public float rotationDamping = 1f;
    public float heightDamping = 0.5f;
    public float distance = 6f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate()
    {
        if (camTarget==null)
        {
            return;
        }

        //取一些值，将要旋转和定位
        float wantedRotationAngle = camTarget.eulerAngles.y;
        float wantedHeight = camTarget.position.y + height;
        float currentRotationAngle = transform.eulerAngles.y;
        float currentHeight = transform.position.y;

        currentRotationAngle = Mathf.LerpAngle(currentRotationAngle, wantedRotationAngle, rotationDamping * Time.deltaTime);
        currentHeight = Mathf.Lerp(currentHeight, wantedHeight, heightDamping * Time.deltaTime);

        Quaternion currentRotation=Quaternion.Euler(0,currentRotationAngle, 0);

        //把摄像机移动到观察者位置
        transform.position = camTarget.position;
        //被观察者基础上，向后偏移
        transform.position -= currentRotation * Vector3.forward * distance;
        //重置下相机高度
        transform.position=new Vector3(transform.position.x, currentHeight,transform.position.z);


        transform.LookAt(camTarget);
    }
}
