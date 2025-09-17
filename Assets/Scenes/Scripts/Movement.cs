using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 10f; //이동속도
    public Vector3 moveDirection; //이동방향
    
    // Start is called before the first frame update
    void Start() //시작 한번만
    {
        moveDirection = Vector3.down; //운동 방향 아래로
    }

    // Update is called once per frame
    void Update() //무한 반복 업데이트
    {
        transform.position += moveDirection * Time.deltaTime * moveSpeed; 
    }
    //아래방향으로 초당 10만큼 움직임
}
