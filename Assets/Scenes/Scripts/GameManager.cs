using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TMP사용 위함
using System.IO; // 외부의 파일 관리 위함
using UnityEngine.UI; // ui관리
using UnityEngine.SceneManagement;

// 게임의 전반적인 흐름을 관리
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { private set; get; }

    public GameObject wordPrefab; // 생성할 단어 오브젝트

    // ui에 관련된 변수들
    public TMP_InputField tmpInput; // 단어 입력 창 
    public TextMeshProUGUI tmpTimer; // 타이머 텍스트
    public TextMeshProUGUI tmpScore; // 점수 텍스트
    public Slider sliderTimer; // 타이머 슬라이더

    public GameObject gameoverUI;
    public TextMeshProUGUI tmpLastScore;

    public int score; // 점수

    public float createInterval = 1f; // 단어 생성 간격 : 1초마다 단어 생성
    private float timerCreate; // 생성 시간
    private float gameTimer = 60; // 제한 시간 : 60초

    public float horizontalLimit = 7.5f; // x축 생성 제한(특정 공간 안에서 생성되도록 제한을 둠)
    public float createPosition = 6f; // 생성 높이

    private bool isGameover; // 게임오버 관리

    private List<string> initializeWord = new List<string>(); // 단어 세팅(initializeWord 여러 단어를 저장할 수 있는 컨테이너)
    public List<TextMeshPro> wordList = new List<TextMeshPro>(); // 실 사용 중인 단어 리스트

    public void LoseScore(int penalty)
    {
        score -= penalty;
        tmpScore.text = "Score : " + score.ToString();
    }    

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1;
    }

    // 타이머 기능
    private void Timer()
    {
        // 최초 60초에서부터 시간을 점차 감소
        gameTimer -= Time.deltaTime;

        // 감소된 시간을 UI에 표현
        sliderTimer.value = gameTimer / 60;
        tmpTimer.text = gameTimer.ToString("F2");

        // 시간이 남아있지 않다면
        if(gameTimer <= 0)
        {
            Gameover(); // 게임오버
        }
    }

    private void Gameover()
    {
        Time.timeScale = 0; // 시간을 정지하여 게임이 일지정지되도록 한다.
        isGameover = true;

        gameoverUI.SetActive(true);
        tmpLastScore.text = "Score : " + score;
    }

    // 바탕화면의 Word.txt 파일을 읽어서 리스트에 추가
    private void InitializeWords()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Words.txt");
        //string path = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop), "Words.txt");
        // 해당 경로에 실제로 파일이 존재하는지?
        if (File.Exists(path))
        {
            // 파일이 존재한다면 읽는다.
            string word = File.ReadAllText(path); // 불러와서 한줄로 만들고

            // , 단위로 구분지어놓은 문자열들을 다시 각각 하나의 단어로 분리하여 보관한다.
            string[] words = word.Split(',');

            // 구분지어놓은 단어들을 단어 리스트에 추가한다.
            foreach (string item in words)
            {
                initializeWord.Add(item);
            }
        }
        else // Words.txt 파일이 존재하지 않는다면
        {
            Debug.Log("바탕하면에 Words.txt 파일이 존재하지 않습니다.");
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        InitializeWords();

        // onSubmit : 입력이 완료되었을 때를 감지한다.
        // 안풋필드에 입력된 문자열을 전달해준다.
        tmpInput.onSubmit.AddListener(GetScore); // 엔터를 눌렀을 때 실행해라
    }

    // 점수를 얻는 기능
    private void GetScore(string text) // 플레이어가 입력한 텍스트를 가져옴
    {
        if (isGameover) return; // 게임오버 시 함수 실행하지 않음

        // 입력 후 인풋필드를 비워준다.
        tmpInput.text = string.Empty;

        foreach(TextMeshPro item in wordList) // 실사용 텍스트 리스트 중에 입력한 텍스트와 일치하는 게 있으면 점수 부여
        {
            if(item.text == text)
            {
                wordList.Remove(item);

                score += 100;
                tmpScore.text = "Score : " + score.ToString(); // UI에도 점수 갱신

                Destroy(item.gameObject); // 입력한 단어 삭제
                return;
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(isGameover)
        {
            if(Input.GetKeyDown(KeyCode.R)) // 게임 오버된 후 R 키를 눌러서 재시작
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);             
            }  
        }

        Timer();

        // 일정 시간마다 단어를 생성
        // 시간의 흐름을 정의
        timerCreate += Time.deltaTime;

        // 흘러간 시간이 생성 주기보다 크거나 같다면
        if(timerCreate >= createInterval)
        {
            timerCreate = 0; // 다시 타이머를 0으로 초기화

            GameObject word = Instantiate(wordPrefab);
            word.transform.position = new Vector3(Random.Range(-horizontalLimit, horizontalLimit), createPosition, 0);

            TextMeshPro tmp = word.GetComponent<TextMeshPro>();
            // 단어를 랜덤으로 꺼내온다.
            tmp.text = SelectWord();
            // 실 사용 리스트에 추가
            wordList.Add(tmp);
        }
    }

    // 단어를 랜덤으로 선택하여 꺼내오는 기능
    private string SelectWord()
    {
        // 만약 단어리스트에 단어가 하나도 없다면, 다시 단어를 추가한다.
        if (initializeWord.Count == 0) InitializeWords();

        // 랜덤의 단어를 선택하기 위한 인덱스 뽑기
        int randomIndex = Random.Range(0, initializeWord.Count);

        string word = initializeWord[randomIndex];

        // 단어풀에서 방금 뽑은 단어를 제거하여 중복 방지
        initializeWord.RemoveAt(randomIndex);

        return word; // 뽑은 랜덤단어를 반환
    }
}
