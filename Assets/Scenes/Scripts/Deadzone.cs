using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Deadzone : MonoBehaviour //스크립트(Deadzone.cs)랑 class명(Deadzone)이 다를 경우 에러가 남
{
    // 주석 : 프로그래밍이 읽지 않음, 코멘트 용도로 사용
    // 트리거 충돌 시 한 번 호출, 
    // 나와 충돌한 상대방 충돌체의 정보를 other에 전달해준다.
    private void OnTriggerEnter(Collider other) // 상대방의 tag가 word이면 상대방의 게임 오브젝트를 제거해라
    {
        if (other.CompareTag("Word"))
        {
            GameManager.Instance.LoseScore(100); // -100점
            // 실 사용 리스트에서 제거
            GameManager.Instance.wordList.Remove(other.GetComponent<TextMeshPro>());

            Destroy(other.gameObject);
        }
    }
}
