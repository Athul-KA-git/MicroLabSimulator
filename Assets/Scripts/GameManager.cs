using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum Step
{
    Start,
    Filled,
    InitialSet,
    IndicatorAdded,
    Titrating,
    Completed
}

public class GameManager : MonoBehaviour
{
    [Header("Step Control")]
    public Step currentStep = Step.Start;

    [Header("UI Text")]
    public TextMeshProUGUI stepText;
    public TextMeshProUGUI readingText;

    [Header("Panels")]
    public GameObject startPanel;
    public GameObject mainUI;
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    [Header("Buttons")]
    public Button fillButton;
    public Button setInitialButton;
    public Button indicatorButton;
    public Button titrateButton;

    [Header("Controls")]
    public Slider flowSlider;

    [Header("Volumes")]
    public float buretteVolume = 0f;
    public float usedVolume = 0f;

    [Header("Readings")]
    public float initialReading;
    public float finalReading;

    [Header("Titration")]
    public float flowRate = 0f;
    public float threshold = 18.6f;

    [Header("Result Delay")]
    public float resultDelay = 2f;

    [Header("Indicator Material")]
    public Material indicatorMaterial;
    public Color startColor = new Color(1f, 0.6f, 0.2f);
    public Color endColor = new Color(0.3f, 0.6f, 1f);

    [Header("Emission")]
    public Color emissionStart = new Color(0.2f, 0.1f, 0f);
    public Color emissionEnd = new Color(0.2f, 0.5f, 1.2f);

    [Header("Fluid Visuals")]
    public SkinnedMeshRenderer buretteFluid;
    public SkinnedMeshRenderer flaskIndicator;

    // ----------------  CAMERA ----------------
    [Header("Camera")]
    public Transform mainCamera;
    public Transform defaultView;
    public Transform flaskView;
    public Transform buretteView;
    public float cameraSpeed = 3f;
    private Coroutine camRoutine;

    // ----------------  AUDIO ----------------
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip buttonClickSound;
    public AudioClip dripSound;
    public AudioClip resultSound;
    public AudioClip backgroundMusic;

    private AudioSource dripSource;

    private bool endpointReached = false;
    private bool resultShown = false;

    void Start()
    {
        ResetAll();

        // Drip Audio Setup
        dripSource = gameObject.AddComponent<AudioSource>();
        dripSource.clip = dripSound;
        dripSource.loop = true;
        dripSource.playOnAwake = false;

        // Background Music
        if (audioSource != null && backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    void Update()
    {
        if (currentStep == Step.Titrating && flowRate > 0 && !endpointReached)
        {
            float delta = flowRate * Time.deltaTime * 5f;

            usedVolume += delta;
            buretteVolume -= delta;

            usedVolume = Mathf.Clamp(usedVolume, 0, 50);
            buretteVolume = Mathf.Clamp(buretteVolume, 0, 50);

            UpdateReadingUI();
            UpdateFluidVisuals();
            UpdateFlowAnimation(true);

            float t = Mathf.Clamp01(usedVolume / threshold);
            UpdateIndicatorVisual(t);

            if (!dripSource.isPlaying)
                dripSource.Play();

            dripSource.volume = Mathf.Lerp(0.1f, 0.6f, flowRate);
            dripSource.pitch = 0.8f + flowRate * 0.4f;

            CheckEndpoint();
        }
        else
        {
            UpdateFlowAnimation(false);
            if (dripSource.isPlaying)
                dripSource.Stop();
        }
    }

    // ---------------- CAMERA ----------------

    void MoveCamera(Transform target)
    {
        if (camRoutine != null)
            StopCoroutine(camRoutine);

        camRoutine = StartCoroutine(SmoothMove(target));
    }

    IEnumerator SmoothMove(Transform target)
    {
        float t = 0;

        Vector3 startPos = mainCamera.position;
        Quaternion startRot = mainCamera.rotation;

        while (t < 1)
        {
            t += Time.deltaTime * cameraSpeed;

            mainCamera.position = Vector3.Lerp(startPos, target.position, t);
            mainCamera.rotation = Quaternion.Slerp(startRot, target.rotation, t);

            yield return null;
        }
    }

    // ---------------- AUDIO ----------------

    void PlayClickSound()
    {
        if (audioSource != null && buttonClickSound != null)
            audioSource.PlayOneShot(buttonClickSound);
    }

    // ---------------- STEP FUNCTIONS ----------------

    public void StartExperiment()
    {
        PlayClickSound();

        startPanel.SetActive(false);
        mainUI.SetActive(true);

        currentStep = Step.Filled;

        MoveCamera(defaultView);

        UpdateUI();
        UpdateButtons();
    }

    public void FillBurette()
    {
        if (currentStep != Step.Filled) return;

        PlayClickSound();

        buretteVolume = 50f;
        usedVolume = 0f;

        buretteFluid.enabled = true;
        buretteFluid.SetBlendShapeWeight(0, 0f);

        UpdateReadingUI();
        UpdateButtons();
    }

    public void SetInitialReading()
    {
        if (currentStep != Step.Filled) return;

        PlayClickSound();

        initialReading = buretteVolume;
        currentStep = Step.InitialSet;

        UpdateReadingUI();
        UpdateUI();
        UpdateButtons();
    }

    public void AddIndicator()
    {
        if (currentStep != Step.InitialSet) return;

        PlayClickSound();

        currentStep = Step.IndicatorAdded;

        flaskIndicator.enabled = true;
        flaskIndicator.SetBlendShapeWeight(0, 100f);

        indicatorMaterial.color = startColor;
        indicatorMaterial.EnableKeyword("_EMISSION");
        indicatorMaterial.SetColor("_EmissionColor", emissionStart);

        MoveCamera(flaskView); //  ZOOM TO FLASK

        UpdateUI();
        UpdateButtons();
    }

    public void StartTitration()
    {
        if (currentStep != Step.IndicatorAdded) return;

        PlayClickSound();

        currentStep = Step.Titrating;

        MoveCamera(buretteView); //  ZOOM TO BURETTE

        UpdateUI();
        UpdateButtons();
    }

    public void OnSliderChange(float value)
    {
        flowRate = value;
    }

    // ---------------- VISUALS ----------------

    void UpdateFluidVisuals()
    {
        float buretteBlend = (1f - (buretteVolume / 50f)) * 100f;
        buretteFluid.SetBlendShapeWeight(0, buretteBlend);

        float flaskBlend = (1f - (usedVolume / 50f)) * 100f;
        flaskIndicator.SetBlendShapeWeight(0, flaskBlend);
    }

    void UpdateIndicatorVisual(float t)
    {
        indicatorMaterial.color = Color.Lerp(startColor, endColor, t);
        indicatorMaterial.SetColor("_EmissionColor",
            Color.Lerp(emissionStart, emissionEnd, t));
    }

    void UpdateFlowAnimation(bool isFlowing)
    {
        buretteFluid.SetBlendShapeWeight(1, isFlowing ? 100f : 0f);
    }

    // ---------------- ENDPOINT ----------------

    void CheckEndpoint()
    {
        if (usedVolume >= threshold && !endpointReached)
        {
            endpointReached = true;

            flowRate = 0f;
            flowSlider.value = 0f;

            dripSource.Stop();

            finalReading = buretteVolume;
            currentStep = Step.Completed;

            UpdateUI();
            UpdateButtons();

            StartCoroutine(ShowResultWithDelay());
        }
    }

    IEnumerator ShowResultWithDelay()
    {
        if (resultShown) yield break;

        resultShown = true;

        yield return new WaitForSeconds(resultDelay);

        ShowResult();
    }

    void ShowResult()
    {
        float volumeUsed = initialReading - finalReading;

        resultPanel.SetActive(true);
        mainUI.SetActive(false);

        resultText.text =
            "Titration Complete\n\n" +
            "Initial: " + initialReading.ToString("F2") + " mL\n" +
            "Final: " + finalReading.ToString("F2") + " mL\n" +
            "Used: " + volumeUsed.ToString("F2") + " mL";

        if (audioSource != null && resultSound != null)
            audioSource.PlayOneShot(resultSound);
    }

    // ---------------- BUTTON CONTROL ----------------

    void UpdateButtons()
    {
        fillButton.interactable = (currentStep == Step.Filled);
        setInitialButton.interactable = (currentStep == Step.Filled);
        indicatorButton.interactable = (currentStep == Step.InitialSet);
        titrateButton.interactable = (currentStep == Step.IndicatorAdded);
    }

    // ---------------- UI ----------------

    void UpdateUI()
    {
        stepText.text = "Step: " + currentStep.ToString();
    }

    void UpdateReadingUI()
    {
        readingText.text =
            "Burette: " + buretteVolume.ToString("F2") + " mL\n" +
            "Used: " + usedVolume.ToString("F2") + " mL\n" +
            "Initial: " + initialReading.ToString("F2") + " mL";
    }

    // ---------------- RESET ----------------

    public void ResetAll()
    {
        PlayClickSound();

        currentStep = Step.Start;

        buretteVolume = 0f;
        usedVolume = 0f;

        initialReading = 0f;
        finalReading = 0f;

        flowRate = 0f;
        endpointReached = false;
        resultShown = false;

        buretteFluid.enabled = false;
        buretteFluid.SetBlendShapeWeight(0, 100f);
        buretteFluid.SetBlendShapeWeight(1, 0f);

        flaskIndicator.enabled = false;
        flaskIndicator.SetBlendShapeWeight(0, 100f);

        flowSlider.value = 0f;

        dripSource?.Stop();

        resultPanel.SetActive(false);

        startPanel.SetActive(true);
        mainUI.SetActive(false);

        MoveCamera(defaultView); //  RESET CAMERA

        UpdateUI();
        UpdateReadingUI();
        UpdateButtons();
    }
}