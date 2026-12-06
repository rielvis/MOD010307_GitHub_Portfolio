using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI; // why do we have to specify this

namespace MicrogameCourse.Framework
{
    public class MicrogameSession : MonoBehaviour
    {
        private Camera cam;
        private enum Phase {Ready, Playing, Paused, Result}
            [SerializeField] private Phase currentPhase;
        
        [SerializeField] private MicrogameBehaviour game; // the "game manager"
        [SerializeField] private GameObject gameTitlePanel;
        [SerializeField] private Text gameTitleTextObject;
        [SerializeField] private string gameTitleText;
        [SerializeField] public Color primaryGameColor;
        [SerializeField] private Color secondaryGameColor;

        [Header("Ready Phase")] // visible during Phase.Ready
        [SerializeField] private GameObject readyPanel;
            [SerializeField] private Text readyTextObject;
            [TextArea(3, 10)][SerializeField] private string readyText;

        [Header("Paused Phase")] // visible during Phase.Paused
        [SerializeField] private GameObject pausePanel;
            [SerializeField] private Text pauseText;

        [Header("Playing Phase")] // visible during Phase.Playing
        [SerializeField] public GameObject playArea;
        [SerializeField] public GameObject playUI;
            [SerializeField] public GameObject leftPanel;
            [SerializeField] public Text leftPanelTextObject;
            [SerializeField] public string leftPanelText;
            [SerializeField] public GameObject rightPanel;
            [SerializeField] public Text rightPanelTextObject;
            [SerializeField] public string rightPanelText;
        [SerializeField] public GameObject player;

        [Header("Result Phase")] // visible during Phase.Result
        [SerializeField] private GameObject resultPanel; 
            [SerializeField] private GameObject innerResultPanel;
            [SerializeField] private Text resultText;
            [TextArea(3, 10)][SerializeField] public string winningText;
            [TextArea(3, 10)][SerializeField] public string losingText;


        public virtual void Awake()
        {
            cam = Camera.main;
            SetCameraSize();

            currentPhase = Phase.Ready;
            gameTitlePanel.GetComponent<Image>().color = secondaryGameColor;
            gameTitleTextObject.text = gameTitleText;
            leftPanelTextObject.text = leftPanelText;
            rightPanelTextObject.text = rightPanelText;
            Camera.main.backgroundColor = primaryGameColor;

            readyPanel.GetComponent<Image>().color = secondaryGameColor;
            readyPanel.SetActive(true);
            readyTextObject.text = readyText;

            pausePanel.GetComponent<Image>().color = secondaryGameColor;
            pauseText.text = "Game is paused.";
            pausePanel.SetActive(false);

            leftPanel.GetComponent<Image>().color = secondaryGameColor;
            rightPanel.GetComponent<Image>().color = secondaryGameColor;
            playArea.SetActive(false);
            playUI.SetActive(false);
            player.SetActive(false);

            resultPanel.GetComponent<Image>().color = secondaryGameColor;
            innerResultPanel.GetComponent<Image>().color = secondaryGameColor;
            resultPanel.SetActive(false);
        }

        public virtual void SetCameraSize()
        {
            Resolution actualResolution = Screen.currentResolution;
            int actualScreenWidth = actualResolution.width;
            int actualScreenHeight = actualResolution.height;
            int actualScreenArea = actualScreenWidth * actualScreenHeight;

            int referenceScreenWidth = 1080;
            int referenceScreenHeight = 1920;
            int referenceScreenArea = referenceScreenWidth * referenceScreenHeight; // 2,073,600
            float referenceCamSize = 5;

            // screen:camera size ratio is 2,073,600:5
                // ...414,720:1
            
            cam.orthographicSize = (referenceCamSize / referenceScreenArea) * actualScreenArea;

        }

        public virtual void StartGame()
        {
            if (currentPhase != Phase.Ready || game == null) return;

            currentPhase = Phase.Playing;

            readyPanel.SetActive(false);

            pausePanel.SetActive(false);

            playArea.SetActive(true);
            playUI.SetActive(true);
            player.SetActive(true);

            resultPanel.SetActive(false);
            
            game.Begin(this);
        }

        public virtual void PauseGame()
        {
            currentPhase = Phase.Paused;

            readyPanel.SetActive(false);

            pausePanel.SetActive(true);

            playArea.SetActive(false);
            playUI.SetActive(false);
            player.SetActive(false);

            resultPanel.SetActive(false);

            game.IsRunning = false;
        }

        public virtual void ResumeGame()
        {
            currentPhase = Phase.Playing;

            readyPanel.SetActive(false);

            pausePanel.SetActive(false);

            playArea.SetActive(true);
            playUI.SetActive(true);
            player.SetActive(true);

            resultPanel.SetActive(false);
            
            game.IsRunning = true;
        }

        public virtual void Update()
        {
            if (currentPhase != Phase.Playing) return;
        }

        public virtual void Finish(bool won)
        {
            if (currentPhase != Phase.Playing) return;

            currentPhase = Phase.Result;

            readyPanel.SetActive(false);

            pausePanel.SetActive(false);

            playArea.SetActive(false);
            playUI.SetActive(false);
            player.SetActive(false);
            
            resultPanel.SetActive(true);

            game.End();
            resultText.text = won ? winningText : losingText;
            resultPanel.GetComponent<Image>().color = won ? new Color(0f, 1f, 0f) : new Color(1f, 0f, 0f);
        }
    }
}