using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    public Rigidbody rb;
    public Transform[] wheelMeshes;
    public WheelCollider[] wheelColliders;
    public int rotateSpeed;
    public int wheelRotateSpeed;

    public Transform[] grassEffects;
    public Transform[] skidMarkPoints;
    public float grassEffectOffset;
    public Transform back;
    public float constantBackForce;

    public GameObject skidMark;
    public int rotationAngle;
    private int targetRotation;

    public float skidMarkDelay;
    public float minRotationDifference;

    public float skidMarkSize;
    public WorldGenerator generator;
    private float lastRotation;
    private bool skidMarkRoutine;
    public GameObject ragdoll;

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

    public void FallApart()
    {
        Instantiate(ragdoll,transform.position,transform.rotation);
        gameObject.SetActive(false);
    }

    IEnumerator SkidMark()
    {
        

        while (true)
        {
            yield return new WaitForSeconds(skidMarkDelay);

            if (skidMarkRoutine)
            {
                for (int i = 0; i < skidMarkPoints.Length; i++)
                {
                    GameObject newskidMark = Instantiate(skidMark, skidMarkPoints[i].position, skidMarkPoints[i].rotation);
                    newskidMark.transform.parent = generator.GetWorldPiece();
                    newskidMark.transform.localScale = new Vector3(1, 1, 4) * skidMarkSize;
                }
            }
        }
    }
 
    void UpdateEffects()
    {
        //轮子在地面，需要加上轮胎动力，不在则不加
        bool addForce = true;
        //判断是否在旋转
        bool rotated = Mathf.Abs(lastRotation - transform.localEulerAngles.y) > minRotationDifference;

        for(int i = 0; i < 2; i++)
        {
            Transform wheelMesh = wheelMeshes[i + 2];
            if(Physics.Raycast(wheelMesh.position,Vector3.down,grassEffectOffset*1.5f))
            {
                //粒子如果没显示，则显示
                if (!grassEffects[i].gameObject.activeSelf)
                {
                    grassEffects[i].gameObject.SetActive(true);
                }
                //更新粒子位置和高度

                float effectHeight = wheelMesh.position.y - grassEffectOffset;
                Vector3 targetPosition =new Vector3(grassEffects[i].position.x,effectHeight,wheelMesh.position.z);
                grassEffects[i].position = targetPosition;

                //修改后
                Vector3 skidMarkPos = skidMarkPoints[i].position;
                skidMarkPos.y = effectHeight;
                skidMarkPoints[i].position = skidMarkPos;

                addForce = false;
            }
            else if (grassEffects[i].gameObject.activeSelf)
            {
                grassEffects[i].gameObject.SetActive(false);
            }
        }

        if (addForce)
        {
            rb.AddForceAtPosition(back.position, Vector3.down * constantBackForce);
            skidMarkRoutine = false;
        }
        else
        {
            if (targetRotation != 0)
            {
                if (rotated && !skidMarkRoutine)
                {
                    skidMarkRoutine = true;
                }
                else if(!rotated && skidMarkRoutine)
                {
                    skidMarkRoutine= false;
                }
            }
            else
            {
                //直走不需要
                skidMarkRoutine = false;
            }
        }

        lastRotation = transform.localEulerAngles.y;

    }



}
