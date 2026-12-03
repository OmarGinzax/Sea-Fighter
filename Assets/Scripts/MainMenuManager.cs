using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Elements")]
    [SerializeField] private RectTransform playButtonRect;
    [SerializeField] private RectTransform exitButtonRect;
    [SerializeField] private Image playButtonImage;
    [SerializeField] private Image exitButtonImage;
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private float selectionInput;

    [Header("Feedback Settings")]
    [SerializeField] private float loadDelay = 0.5f;
    [SerializeField] private float scaleMult = 1.2f;
    [SerializeField] private float scaleSpeed = 10f;
    [SerializeField] private Color pressedColor = new(0.5f, 0.5f, 0.5f, 1f);
    private Vector3 playBaseScale = Vector3.one;
    private Vector3 exitBaseScale = Vector3.one;

    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "Main Game";
    
    private int selectedIndex = -1; // -1: None, 0: Play, 1: Exit
    private bool isTransitioning = false;

    private void Awake()
    {
        if (playButtonRect != null) playBaseScale = playButtonRect.localScale;
        if (exitButtonRect != null) exitBaseScale = exitButtonRect.localScale;
    }

    private void Start()
    {
        if (playButton == null && playButtonRect != null) playButton = playButtonRect.GetComponent<Button>();
        if (exitButton == null && exitButtonRect != null) exitButton = exitButtonRect.GetComponent<Button>();

        if (playButton != null) playButton.onClick.AddListener(OnPlayButtonClicked);
        if (exitButton != null) exitButton.onClick.AddListener(OnExitButtonClicked);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayMainMenuBGM();
        }
    }
    
    private void OnEnable()
    {
        InputManager.Instance.OnMove += OnMove;
        InputManager.Instance.OnConfirm += OnConfirm;
    }

    private void OnDisable()
    {
        InputManager.Instance.OnMove -= OnMove;
        InputManager.Instance.OnConfirm -= OnConfirm;
    }

    private void Update()
    {
        if (isTransitioning) return;

        ApplyVisualFeedback();
    }

    private void OnConfirm()
    {
        switch (selectedIndex)
        {
            case 0: StartCoroutine(PlayGameRoutine()); break;
            case 1: StartCoroutine(ExitGameRoutine()); break;
            default: return;
        }
    }

    private void OnMove()
    {
        selectionInput = InputManager.Instance.MoveInput.y;

        if (selectionInput > 0) selectedIndex = 0;
        if (selectionInput < 0) selectedIndex = 1;

        Debug.Log("Selected: " + (selectedIndex == 0 ? "Play" : "Exit"));
    }

    private void ApplyVisualFeedback()
    {
        if (Application.platform == RuntimePlatform.Android) return;
        if (playButtonRect == null || exitButtonRect == null) return;

        // Calculate target scale relative to the initial scene scale
        Vector3 playTargetScale = (selectedIndex == 0) ? (playBaseScale * scaleMult) : playBaseScale;
        Vector3 exitTargetScale = (selectedIndex == 1) ? (exitBaseScale * scaleMult) : exitBaseScale;

        playButtonRect.localScale = Vector3.Lerp(playButtonRect.localScale, Vector3.Scale(Vector3.one, playTargetScale), Time.deltaTime * scaleSpeed);
        exitButtonRect.localScale = Vector3.Lerp(exitButtonRect.localScale, Vector3.Scale(Vector3.one, exitTargetScale), Time.deltaTime * scaleSpeed);
    }

    private IEnumerator PlayGameRoutine()
    {
        isTransitioning = true;
        if (playButtonImage != null) playButtonImage.color = pressedColor;

        yield return new WaitForSeconds(loadDelay);
        Debug.Log("Starting Game...");

        SceneManager.LoadScene(gameSceneName);
    }

    private IEnumerator ExitGameRoutine()
    {
        isTransitioning = true;
        if (exitButtonImage != null) exitButtonImage.color = pressedColor;

        yield return new WaitForSeconds(loadDelay);
        Debug.Log("Exiting Game...");

        #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public void OnPlayButtonClicked()
    {
        if (isTransitioning) return;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayTouchSFX();
        selectedIndex = 0;
        ApplyVisualFeedback();
        StartCoroutine(PlayGameRoutine());
    }

    public void OnExitButtonClicked()
    {
        if (isTransitioning) return;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayTouchSFX();
        selectedIndex = 1;
        ApplyVisualFeedback();
        StartCoroutine(ExitGameRoutine());
    }
}
