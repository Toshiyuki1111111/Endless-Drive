using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    public Transform[] wheelMeshes;
    public WheelCollider[] wheelColliders;
    public int rotateSpeed;
    public int wheelRotateSpeed;

    public Transform[] grassEffects;
    public Transform[] skidMarkPoints;


    public GameObject skidMark;
    public int rotationAngle;
    private int targetRotation;

    public float skidMarkDelay;
    public float skidMarkSize;
    public WorldGenerator generator;
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Rigidbody>().centerOfMass = new Vector3(0, -0.5f, 0);
        generator = GameObject.FindObjectOfType<WorldGenerator>();
        StartCoroutine(SkidMark());
    }



    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        //更新车轮痕迹和粒子特效
        UpdateEffects();
    }

    void LateUpdate()
    {
        float maxTiltAngle = 45f;
        Vector3 currentEuler = transform.eulerAngles;

        if (Mathf.Abs(currentEuler.z) > maxTiltAngle || Mathf.Abs(currentEuler.x) > maxTiltAngle)
        {
            // 强制回正车辆
            Quaternion targetRotation = Quaternion.Euler(0, currentEuler.y, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 2f);
        }


        for (int i = 0; i < wheelMeshes.Length; i++)
        {
            Quaternion quat;
            Vector3 pos;
            wheelColliders[i].GetWorldPose(out pos,out quat);

            wheelMeshes[i].position = pos;
            wheelMeshes[i].Rotate(Vector3.right * Time.deltaTime * wheelRotateSpeed);
        
            
        }

        if (Input.GetMouseButtonDown(0)||Input.GetAxis("Horizontal")!=0)
        {
            UpdateTargetRotation();
        }
        else if(targetRotation!=0)
        {
            targetRotation = 0;
        }

        Vector3 rotation=new Vector3(transform.localEulerAngles.x,targetRotation,transform.localEulerAngles.z);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(rotation), rotateSpeed * Time.deltaTime);
    }

    //更新车的角度
    void UpdateTargetRotation()
    {
        if(Input.GetAxis("Horizontal") == 0)
        {
            if (Input.mousePosition.x > Screen.width * 0.5f)
            {
                //右转
                targetRotation = rotationAngle;
            }
            else
            {
                //左转
                targetRotation = -rotationAngle;
            }
        }
        else
        {
            //按住AD或箭头
            targetRotation = (int)(rotationAngle * Input.GetAxis("Horizontal"));
        }
    }

    IEnumerator SkidMark()
    {
        

        while (true)
        {
            yield return new WaitForSeconds(skidMarkDelay);

            for(int i = 0;i< skidMarkPoints.Length; i++)
            {
                GameObject newskidMark = Instantiate(skidMark, skidMarkPoints[i].position, skidMarkPoints[i].rotation);
                newskidMark.transform.parent = generator.GetWorldPiece();
                newskidMark.transform.localScale = new Vector3(1, 1, 4) * skidMarkSize;
            }
        }
    }

    void UpdateEffects()
    {

    }



}
