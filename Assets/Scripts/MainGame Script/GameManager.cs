//using TMPro;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;

//public class GameManager : MonoBehaviour
//{
//    public KnifeUI knifeUI;

//    public static GameManager Instance;

//    [Header("Level Settings")]
//    public int totalKnives;
//    public int usedKnives = 0;

//    [Header("Score")]
//    public int score = 0;

//    [Header("UI")]
//    public TMPro.TextMeshProUGUI scoreText;
//    public TMPro.TextMeshProUGUI knifeText;

//    [Header("Game Over UI")]
//    public GameObject restartBtn;

//    private bool isGameOver = false;

//    void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//            DontDestroyOnLoad(gameObject);
//            SceneManager.sceneLoaded += OnSceneLoaded;
//        }

//        else
//            Destroy(gameObject);
//    }

//    void Start()
//    {
//        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
//    }

//    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
//    {
//        StartCoroutine(AssignUIAfterSceneLoad());
//    }

//    private System.Collections.IEnumerator AssignUIAfterSceneLoad()
//    {
//        yield return null; // wait one frame

//        knifeUI = FindAnyObjectByType<KnifeUI>();
//        scoreText = GameObject.Find("Score")?.GetComponent<TextMeshProUGUI>();
//        knifeText = GameObject.Find("KnifeCount")?.GetComponent<TextMeshProUGUI>();
//        restartBtn = GameObject.Find("RestartBtn");

//        InitLevel();
//    }

//    void InitLevel()
//    {
//        usedKnives = 0;
//        totalKnives = Random.Range(5, 10);
//        knifeUI?.SetUp(totalKnives);
//        UpdateUI();
//        Time.timeScale = 1f;
//        isGameOver = false;

//        if (restartBtn == null || !restartBtn.activeInHierarchy)
//            restartBtn = GameObject.Find("RestartBtn"); // In case it's lost on reload

//        if (restartBtn != null)
//            restartBtn.SetActive(false); // Hide it on level restart
//    }
//    public void KnifeHit()
//    {
//        score++;
//        usedKnives++;

//        UpdateUI();
//        knifeUI?.UseKnife(usedKnives);

//        if (usedKnives >= totalKnives)
//        {
//            ThrowOffKnives();
//            Invoke(nameof(LoadNextLevel), 1.5f); // Delay to show final hit
//        }
//    }

//    public void GameOver()
//    {
//        if (isGameOver) return;

//        isGameOver = true;
//        Time.timeScale = 0f;

//        FindAnyObjectByType<KnifeThrow>()?.SetGameOver();

//        Debug.Log("Game Over");
//        // You can also show a Game Over UI

//        if (restartBtn != null)
//            restartBtn.SetActive(true);

//        score = 0;
//    }

//    void LoadNextLevel()
//    {
//        Debug.Log("Next Level");
//        // Reset for demo: reload same scene
//        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
//        //Time.timeScale = 1f;
//    }

//    void UpdateUI()
//    {
//        if (scoreText != null)
//            scoreText.text = "Score: " + score;

//        if (knifeText != null)
//            knifeText.text = $"Knives: {usedKnives}/{totalKnives}";
//    }

//    private void OnDestroy()
//    {
//        SceneManager.sceneLoaded -= OnSceneLoaded;
//    }

//    private void ThrowOffKnives()
//    {
//        GameObject log = GameObject.FindWithTag("Log");

//        if (log == null) return;

//        var knives = log.GetComponentsInChildren<Transform>();
//        foreach (var knife in knives)
//        {
//            if (knife.CompareTag("Knife"))
//            {
//                knife.SetParent(null);
//                Rigidbody2D rb = knife.GetComponent<Rigidbody2D>();
//                if (rb == null) rb = knife.gameObject.AddComponent<Rigidbody2D>();

//                rb.bodyType = RigidbodyType2D.Dynamic;
//                rb.gravityScale = 1f;

//                rb.linearVelocity = Vector2.zero;
//                rb.angularVelocity = 0f;

//                Vector2 forceDir = (Vector2.up + Random.insideUnitCircle.normalized).normalized;
//                rb.AddForce(forceDir * Random.Range(5f, 10f), ForceMode2D.Impulse);
//                rb.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);


//            }
//        }
//    }

//    public void RestartButton()
//    {
//        Time.timeScale = 1f;
//        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
//    }
//}


    using TMPro;
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using UnityEngine.UI;

    public class GameManager : MonoBehaviour
    {
        public KnifeUI knifeUI;

        public static GameManager Instance;

        [Header("Level Settings")]
        public int totalKnives;
        public int usedKnives = 0;

        [Header("Score")]
        public int score = 0;

        [Header("UI")]
        public TMPro.TextMeshProUGUI scoreText;
        public TMPro.TextMeshProUGUI knifeText;

        [Header("Game Over UI")]
        public GameObject restartBtn;

        private bool isGameOver = false;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                SceneManager.sceneLoaded += OnSceneLoaded;
            }

            else
                Destroy(gameObject);
        }

    void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            //StartCoroutine(AssignUIAfterSceneLoad());
            knifeUI = FindAnyObjectByType<KnifeUI>();
            scoreText = GameObject.Find("Score")?.GetComponent<TextMeshProUGUI>();
            knifeText = GameObject.Find("KnifeCount")?.GetComponent<TextMeshProUGUI>();
            //float timeout = 1f;
            //float timer = 0f;

            if (restartBtn == null /*&& timer < timeout*/)
            {
                restartBtn = GameObject.Find("RestartBtn");
                //timer += Time.unscaledDeltaTime;
            
            }

            if (restartBtn != null)
            {
                restartBtn.GetComponent<Button>().onClick.RemoveAllListeners(); // Remove old ones
                restartBtn.GetComponent<Button>().onClick.AddListener(RestartButton);
            }

            InitLevel();
        }

        //private System.Collections.IEnumerator AssignUIAfterSceneLoad()
        //{
        //    yield return new WaitForSeconds(0.1f); // Let the UI load

        //    knifeUI = FindAnyObjectByType<KnifeUI>();
        //    scoreText = GameObject.Find("Score")?.GetComponent<TextMeshProUGUI>();
        //    knifeText = GameObject.Find("KnifeCount")?.GetComponent<TextMeshProUGUI>();

        //    float timeout = 1f;
        //    float timer = 0f;

        //    while (restartBtn == null && timer < timeout)
        //    {
        //        restartBtn = GameObject.Find("RestartBtn");
        //        timer += Time.unscaledDeltaTime;
        //        yield return null;
        //    }

        //    if (restartBtn != null)
        //    {
        //        restartBtn.GetComponent<Button>().onClick.RemoveAllListeners(); // Remove old ones
        //        restartBtn.GetComponent<Button>().onClick.AddListener(RestartButton);
        //    }

        //    InitLevel();
        //}


        void InitLevel()
        {
            Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Knife"), LayerMask.NameToLayer("Log"), false);
            usedKnives = 0;
            totalKnives = Random.Range(5, 10);
            knifeUI?.SetUp(totalKnives);
            UpdateUI();
            Time.timeScale = 1f;
            isGameOver = false;

            if (restartBtn == null)
                restartBtn = GameObject.Find("RestartBtn"); // In case it's lost on reload

            if (restartBtn != null)
                restartBtn.SetActive(false); // Hide it on level restart
        }
        public void KnifeHit()
        {
            score++;
            usedKnives++;

            UpdateUI();
            knifeUI?.UseKnife(usedKnives);

            if (usedKnives >= totalKnives)
            {
                ThrowOffKnives();
                Invoke(nameof(LoadNextLevel), 1.5f); // Delay to show final hit
            }
        }

        public void GameOver()
        {
            if (isGameOver) return;

            isGameOver = true;
            Time.timeScale = 0f;

            FindAnyObjectByType<KnifeThrow>()?.SetGameOver();

            Debug.Log("Game Over");
            // You can also show a Game Over UI

            if (restartBtn != null)
                restartBtn.SetActive(true);

            score = 0;
        }

        void LoadNextLevel()
        {
            Debug.Log("Next Level");
            // Reset for demo: reload same scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            //Time.timeScale = 1f;
        }

        void UpdateUI()
        {
            if (scoreText != null)
                scoreText.text = "Score: " + score;

            if (knifeText != null)
                knifeText.text = $"Knives: {usedKnives}/{totalKnives}";
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void ThrowOffKnives()
        {
            GameObject log = GameObject.FindWithTag("Log");

            if (log == null) return;

            var knives = log.GetComponentsInChildren<Transform>();
            foreach (var knife in knives)
            {
                if (knife.CompareTag("Knife"))
                {
                    knife.SetParent(null);
                    Rigidbody2D rb = knife.GetComponent<Rigidbody2D>();
                    if (rb == null) rb = knife.gameObject.AddComponent<Rigidbody2D>();

                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.gravityScale = 1f;

                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;

                    Vector2 forceDir = (Vector2.up + Random.insideUnitCircle.normalized).normalized;
                    rb.AddForce(forceDir * Random.Range(5f, 10f), ForceMode2D.Impulse);
                    rb.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);


                }
            }
        }

        public void RestartButton()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
