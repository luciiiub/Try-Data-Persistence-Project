using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;
    public Text ScoreText;  
    public Text HighScoreText;  //AÑADIDO
    public GameObject GameOverText;

    private bool m_Started = false;
    private int m_Points;
    private bool m_GameOver = false;

    void Start()
    {
        //AÑADIDO- Mostrar High Score y nombre guardado
        HighScoreText.text = $"Best Score : {ScoreData.Instance.HighScoreName} : {ScoreData.Instance.HighScore}";

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);
        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }

        ScoreText.text = $"Player: {ScoreData.Instance.PlayerName} | Score : 0";  //CAMBIADO - antes mostraba solo score
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Player: {ScoreData.Instance.PlayerName} | Score : {m_Points}"; //CAMBIADO - antes mostraba solo score
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);

        // AÑADIDO-Guardar High Score si es nuevo récord
        if (m_Points > ScoreData.Instance.HighScore)
        {
            ScoreData.Instance.HighScore = m_Points;
            ScoreData.Instance.HighScoreName = ScoreData.Instance.PlayerName;
            ScoreData.Instance.SaveHighScore();
        }
    }
}
