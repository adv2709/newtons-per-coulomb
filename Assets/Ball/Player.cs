using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;
public class Player : MonoBehaviour
{
    //rigidbody
    Rigidbody2D rb;
    //when we start, we start on setting the angle\
    public int level = 0;
    bool onAngle = true;
    bool onPlace = false;
    public bool simulationStarted = false;
    public bool isClickingOnBoard = true;
    public float coulombK;
    //initial launch arrow variables
    float lockedAngle;
    float lockedVel;
    public float rotationSpeed = 500f;
    public float scaleSpeed = 10f;
    Vector2 ballToMouse;
    Vector2 mousePosition = new Vector2();
    bool isArrow = true;
    bool arrowLocked = false;
    float angle;
    //gameobjects
    public GameObject arrow;
    public GameObject arrowhead;
    public GameObject line;
    public GameObject goal;
    public GameObject chooseCharges;
    public GameObject thingsToHide;
    //wire gameobjects
    public GameObject AngleWire;
    public GameObject AngleRim;
    public GameObject PlaceWire;
    public GameObject PlaceRim;
    public GameObject Switch;
    public GameObject PlayButton;
    public GameObject ResetButton;
    public GameObject NextButton;
    //charges
    public GameObject positiveCharge1;
    public Vector3 P1Pos;
    public GameObject positiveCharge2;
    public Vector3 P2Pos;
    public GameObject negativeCharge1;
    public Vector3 N1Pos;
    public GameObject negativeCharge2;
    public Vector3 N2Pos;
    List<GameObject> boardCharges = new List<GameObject>();
    //public materials
    public Material defaultMat;
    public Material glow;

    //LEVEL STUFF

    Vector3 activeLevelPos = new Vector3(0,0,0);
    Vector3 offLevelPos = new Vector3(30,0,0);
    public GameObject LevelObj;
    public GameObject LevelTextHider;
    public GameObject MainMenu;
    public GameObject MainMenuButton;
    public bool ShouldLoadFresh = true;
    public GameObject Resetcharges;
    public GameObject LevelSelect;

    //LEVELS
    public GameObject Level0;
    public GameObject Level1;
    public GameObject Level2;
    public GameObject Level3;
    public GameObject Level4;
    public GameObject Level5;
    public GameObject Level6;
    public GameObject Level7;
    public GameObject Level8;
    public GameObject Level9;
    public GameObject Level10;
    public GameObject Level11;
    public GameObject Level12;
    public GameObject Level13;
    public GameObject Level14;
    public GameObject Level15;
    public GameObject Level16;
    public GameObject Level17;
    public GameObject Level18;
    public GameObject Level19;
    public GameObject Level20;
    public GameObject Level21;
    public GameObject Level22;
    public GameObject Level23;
    public GameObject Level24;
    public GameObject Level25;
    public GameObject Level26;
    public GameObject Level27;
    public GameObject Level28;
    public GameObject Level29;
    public GameObject Level30;
    public GameObject Level31;
    public GameObject Level32;
    public GameObject Level33;
    public GameObject Level34;
    public GameObject Level35;
    public GameObject Level36;
    public GameObject Level37;
    public GameObject Level38;
    public GameObject Level39;
    public GameObject Level40;
    public GameObject Level41;
    public List<GameObject> Levels;

    //stuff on first level or menu screen (so like hide it maybe)
    void Start()
    {
        Screen.SetResolution(1920, 1080, true);
        MainMenu.SetActive(true);
        LevelSelect.SetActive(false);
        Levels = new List<GameObject>() 
        { Level0,
        Level1,
        Level2,
        Level3,
        Level4,
        Level5,
        Level6,
        Level7,
        Level8,
        Level9,
        Level10,
        Level11,
        Level12,
        Level13,
        Level14,
        Level15,
        Level16,
        Level17,
        Level18,
        Level19,
        Level20,
        Level21,
        Level22,
        Level23,
        Level24,
        Level25,
        Level26,
        Level27,
        Level28,
        Level29,
        Level30,
        Level31,
        Level32,
        Level33,
        Level34,
        Level35,
        Level36,
        Level37,
        Level38,
        Level39,
        Level40,
        Level41};
        rb = GetComponent<Rigidbody2D>();
        P1Pos = positiveCharge1.transform.position;
        P2Pos = positiveCharge2.transform.position;
        N1Pos = negativeCharge1.transform.position;
        N2Pos = negativeCharge2.transform.position;

    }

    public void StartGame()
    {
        LevelSelect.SetActive(true);
        //LoadLevel(Levels[level].transform.Find("playerLoc").localPosition, Levels[level].transform.Find("goalLoc").localPosition, level, ShouldLoadFresh);
        MainMenu.SetActive(false);
    }

    public void MainMenuPressed()
    {
        OpenMainMenu(false);
        LevelSelect.SetActive(false);
        ShouldLoadFresh = false;
    }

    public void OpenMainMenu(bool GameOver)
    {
        if(GameOver)
        {
            level = 0;
            ShouldLoadFresh = true;

        }
        MainMenu.SetActive(true);
    }

    public bool GetPlace()
    {
        return onPlace;
    }

    void Update()
    {

        if (!arrowLocked && isArrow)
        {
            arrowMovement();
        }
        if (Mouse.current.leftButton.wasPressedThisFrame && isArrow && isClickingOnBoard)
        {
            arrowLockLogic();
        }
        if (onPlace)
        {
            bool P1CheckIfBounds = positiveCharge1.transform.position.x < chooseCharges.transform.position.x + 0.75f
                                && positiveCharge1.transform.position.x > chooseCharges.transform.position.x - 0.75f
                                && positiveCharge1.transform.position.y < chooseCharges.transform.position.y + 0.75
                                && positiveCharge1.transform.position.y > chooseCharges.transform.position.y - 0.75f;
            bool P2CheckIfBounds = positiveCharge2.transform.position.x < chooseCharges.transform.position.x + 0.75f
                    && positiveCharge2.transform.position.x > chooseCharges.transform.position.x - 0.75f
                    && positiveCharge2.transform.position.y < chooseCharges.transform.position.y + 0.75
                    && positiveCharge2.transform.position.y > chooseCharges.transform.position.y - 0.75f;
            bool N1CheckIfBounds = negativeCharge1.transform.position.x < chooseCharges.transform.position.x + 0.75f
                    && negativeCharge1.transform.position.x > chooseCharges.transform.position.x - 0.75f
                    && negativeCharge1.transform.position.y < chooseCharges.transform.position.y + 0.75
                    && negativeCharge1.transform.position.y > chooseCharges.transform.position.y - 0.75f;
            bool N2CheckIfBounds = negativeCharge2.transform.position.x < chooseCharges.transform.position.x + 0.75f
                    && negativeCharge2.transform.position.x > chooseCharges.transform.position.x - 0.75f
                    && negativeCharge2.transform.position.y < chooseCharges.transform.position.y + 0.75
                    && negativeCharge2.transform.position.y > chooseCharges.transform.position.y - 0.75f;
            if (!positiveCharge1.GetComponent<Dragging>().getDragging() && P1CheckIfBounds)
            {
                positiveCharge1.transform.position = P1Pos;
                positiveCharge1.GetComponent<Dragging>().SetTouched(false);
            }
            if (!positiveCharge2.GetComponent<Dragging>().getDragging() && P2CheckIfBounds)
            {
                positiveCharge2.transform.position = P2Pos;
                positiveCharge2.GetComponent<Dragging>().SetTouched(false);
            }
            if (!negativeCharge1.GetComponent<Dragging>().getDragging() && N1CheckIfBounds)
            {
                negativeCharge1.transform.position = N1Pos;
                negativeCharge1.GetComponent<Dragging>().SetTouched(false);
            }
            if (!negativeCharge2.GetComponent<Dragging>().getDragging() && N2CheckIfBounds && !simulationStarted)
            {
                negativeCharge2.transform.position = N2Pos;
                negativeCharge2.GetComponent<Dragging>().SetTouched(false);
            }
        }

        //simulation physics
        if (simulationStarted)
        {
            MainMenuButton.SetActive(false);
            Resetcharges.SetActive(false);
            if(Vector2.Distance(transform.position, goal.transform.position)<.5f)
            {
                transform.position = Vector3.MoveTowards(transform.position,goal.transform.position, 5*Time.deltaTime);
                rb.bodyType = RigidbodyType2D.Static;
                NextButton.SetActive(true);
                PlayButton.SetActive(false);
                ResetButton.SetActive(false);
            }

        }
        else
        {
            MainMenuButton.SetActive(true);
            Resetcharges.SetActive(true);
        }
    }

    private void FixedUpdate()
    {
        if (!simulationStarted) return;

        foreach (GameObject charge in boardCharges)
        {
            float distance = Vector2.Distance(transform.position, charge.transform.position);

            if (distance < 0.01f) continue; // prevent explosion

            Vector2 direction = (charge.transform.position - transform.position).normalized;

            float forceMagnitude = coulombK / (distance * distance);

            if (charge.CompareTag("Positive"))
            {
                rb.AddForce(-direction * forceMagnitude);
            }
            else if (charge.CompareTag("Negative"))
            {
                rb.AddForce(direction * forceMagnitude);
            }
        }
    }

    public void QuitGame()
    {
        UnityEngine.Application.Quit();
    }

    public void AllChargesOff()
    {
        positiveCharge1.transform.position = P1Pos;
        positiveCharge1.GetComponent<Dragging>().SetTouched(false);
        positiveCharge2.transform.position = P2Pos;
        positiveCharge2.GetComponent<Dragging>().SetTouched(false);
        negativeCharge1.transform.position = N1Pos;
        negativeCharge1.GetComponent<Dragging>().SetTouched(false);
        negativeCharge2.transform.position = N2Pos;
        negativeCharge2.GetComponent<Dragging>().SetTouched(false);
        boardCharges.Clear();
        if(onAngle)
        {
            positiveCharge1.SetActive(false);
            negativeCharge1.SetActive(false);

            positiveCharge2.SetActive(false);
            negativeCharge2.SetActive(false);

        }
    }
    void arrowLockLogic()
    {
        if (arrowLocked)
        {
            arrowLocked = false;
            line.GetComponent<SpriteRenderer>().color = Color.yellow;
            arrowhead.GetComponent<SpriteRenderer>().color = Color.yellow;
        }
        else
        {
            arrowLocked = true;
            line.GetComponent<SpriteRenderer>().color = Color.green;
            arrowhead.GetComponent<SpriteRenderer>().color = Color.green;
        }
    }
    public void SwitchClicked()
    {
        if (onAngle && (Switch.transform.position.y == 4.193f || Switch.transform.position.y == 3.5f))
        {
            SetModePlace();
        }
        else if (onPlace && (Switch.transform.position.y == 4.193f || Switch.transform.position.y == 3.5f))
        {
            SetModeAngle();
        }
    }
    public void SetModePlace()
    {
        StartCoroutine(TimerForPlace());
    }
    public void SetModeAngle()
    {
        StartCoroutine(TimerForAngle());
    }
    IEnumerator TimerForAngle()
    {
        

        yield return StartCoroutine(SwitchMoveOverTime(new Vector2(6.21f, 4.193f), 0.8f));
        PlayButton.SetActive(false);
        isArrow = true;
        arrow.SetActive(true);
        onAngle = true;
        onPlace = false;
        chooseCharges.SetActive(false);



        PlaceWire.GetComponent<Renderer>().material = defaultMat;
        PlaceRim.GetComponent<Renderer>().material = defaultMat;
        AngleWire.GetComponent<Renderer>().material = glow;
        AngleRim.GetComponent<Renderer>().material = glow;




        if (!positiveCharge1.GetComponent<Dragging>().hasBeenTouched)
        {
            positiveCharge1.SetActive(false);
        }
        if (!positiveCharge2.GetComponent<Dragging>().hasBeenTouched)
        {
            positiveCharge2.SetActive(false);
        }
        if (!negativeCharge1.GetComponent<Dragging>().hasBeenTouched)
        {
            negativeCharge1.SetActive(false);
        }
        if (!negativeCharge2.GetComponent<Dragging>().hasBeenTouched)
        {
            negativeCharge2.SetActive(false);
        }
    }
    IEnumerator TimerForPlace()
    {

        


        yield return StartCoroutine(SwitchMoveOverTime(new Vector2(6.21f, 3.5f), 0.8f));
        isArrow = false;
        arrow.SetActive(true);
        //we keep this as false because when we click it will change the arrow either way
        arrowLocked = false;
        arrowLockLogic();
        onPlace = true;
        onAngle = false;
        chooseCharges.SetActive(true);
        //wiring information


       

        PlaceWire.GetComponent<Renderer>().material = glow;
        PlaceRim.GetComponent<Renderer>().material = glow;
        AngleWire.GetComponent<Renderer>().material = defaultMat;
        AngleRim.GetComponent<Renderer>().material = defaultMat;


        positiveCharge1.SetActive(true);
        positiveCharge2.SetActive(true);
        negativeCharge1.SetActive(true);
        negativeCharge2.SetActive(true);
        PlayButton.SetActive(true);
    }
    IEnumerator SwitchMoveOverTime(Vector2 targetPos, float duration)
    {
        float elapsedTime = 0f;
        Vector2 startPos = Switch.transform.position;
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            Switch.transform.position = Vector2.Lerp(startPos, targetPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        Switch.transform.position = targetPos;

    }
    public void LoadLevel(Vector2 pCoords, Vector2 gCoords, int levelNum, bool newLevel)
    {
        LevelSelect.SetActive(false);
        level = levelNum;
        string goalText = "";
        goalText = "Reach the Goal";

        for (int i = 0; i < Levels.Count; i++)
        {
            if (i == level)
            {
                Levels[i].transform.position = activeLevelPos;
                Levels[i].SetActive(true);
            }
            else
            {
                Levels[i].transform.position = offLevelPos;
                Levels[i].SetActive(false);
            }
        }
        NextButton.SetActive(false);
        rb.bodyType = RigidbodyType2D.Static;
        simulationStarted = false;
        transform.position = pCoords;
        goal.transform.position = gCoords;
        line.GetComponent<SpriteRenderer>().color = Color.yellow;
        arrowhead.GetComponent<SpriteRenderer>().color = Color.yellow;
        PlayButton.SetActive(false);
        thingsToHide.SetActive(true);
        isArrow = true;
        arrow.SetActive(true);
        arrowLocked = false;
        onAngle = true;
        onPlace = false;
        SetModeAngle();
        chooseCharges.SetActive(false);
        positiveCharge1.GetComponent<CircleCollider2D>().isTrigger = true;
        positiveCharge2.GetComponent<CircleCollider2D>().isTrigger = true;
        negativeCharge1.GetComponent<CircleCollider2D>().isTrigger = true;
        negativeCharge2.GetComponent<CircleCollider2D>().isTrigger = true;
        if (newLevel)
        {
            LevelObj.GetComponent<TextMeshProUGUI>().text = "Level " + (level+1) + "\n" + goalText;
            LevelObj.GetComponent<TextMeshProUGUI>().color = new Color(255, 255, 255, 0);
            LevelObj.SetActive(true);
            LevelTextHider.SetActive(false);
            StartCoroutine(LevelFadeIn());
            positiveCharge1.transform.position = P1Pos;
            positiveCharge2.transform.position = P2Pos;
            negativeCharge1.transform.position = N1Pos;
            negativeCharge2.transform.position = N2Pos;
            positiveCharge1.GetComponent<Dragging>().SetTouched(false);
            positiveCharge2.GetComponent<Dragging>().SetTouched(false);
            negativeCharge1.GetComponent<Dragging>().SetTouched(false);
            negativeCharge2.GetComponent<Dragging>().SetTouched(false);
            positiveCharge1.SetActive(false);
            positiveCharge2.SetActive(false);
            negativeCharge1.SetActive(false);
            negativeCharge2.SetActive(false);
            boardCharges.Clear();
        }
        PlaceWire.GetComponent<Renderer>().material = defaultMat;
        PlaceRim.GetComponent<Renderer>().material = defaultMat;
        AngleWire.GetComponent<Renderer>().material = glow;
        AngleRim.GetComponent<Renderer>().material = glow;

        ResetButton.SetActive(false);
        
    }

    private IEnumerator LevelFadeIn()
    {
        LevelObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-89,0);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        TextMeshProUGUI levelText = LevelObj.GetComponent<TextMeshProUGUI>();
        float timer = 0f;
        Color startColor = Color.white;
        Color targetColor = new Color(startColor.r, startColor.g, startColor.b, 1f);

        while (timer < 2f)
        {
            timer += Time.deltaTime;
            float newAlpha = Mathf.Lerp(0f, 1f, timer / 2f);

            levelText.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            yield return null;
        }
        levelText.color = targetColor;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        StartCoroutine(LevelTextMove());
    }

    private IEnumerator LevelTextMove()
    {
        float duration = 0.5f;
        RectTransform levelLoc = LevelObj.GetComponent<RectTransform>();
        Vector2 startPos = new Vector2(-89, 0);
        Vector2 targetPos = new Vector2(-833, -433);
        float timeElapsed = 0;

        while(timeElapsed<duration)
        {
            float t = timeElapsed / duration;
            levelLoc.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        LevelTextHider.SetActive(true);

    }

    void arrowMovement()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        ballToMouse.Set(mousePosition.x - transform.position.x, mousePosition.y - transform.position.y);
        arrow.transform.position = transform.position;
        if (Cursor.lockState!=CursorLockMode.Locked)
        {
            angle = Mathf.Atan(Mathf.Abs(ballToMouse.y) / Mathf.Abs(ballToMouse.x)) * Mathf.Rad2Deg;
            if (ballToMouse.y > 0 && ballToMouse.x < 0)
            {
                angle = 180 - angle;
            }
            else if (ballToMouse.y < 0 && ballToMouse.x > 0)
            {
                angle = 360 - angle;
            }
            else if (ballToMouse.y < 0 && ballToMouse.x < 0)
            {
                angle += 180;
            }
            line.transform.position.Set((line.transform.localScale.x / 2) + line.transform.position.x, 0, 0);
            Vector3 newScale = new Vector3(ballToMouse.magnitude, 5, 5);
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
            if (ballToMouse.magnitude / 5 > 0.3)
            {
                newScale = new Vector3(0.3f * 5, 5, 5);
            }
            if (ballToMouse.magnitude / 5 < 0.1)
            {
                newScale = new Vector3(0.1f * 5, 5, 5);
            }
            //arrow.transform.localScale = newScale / 5;
            arrow.transform.localScale = Vector3.Lerp(arrow.transform.localScale, newScale / 5, scaleSpeed * Time.deltaTime);
            arrow.transform.rotation = Quaternion.RotateTowards(arrow.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

    }
    public void StartSimulation()
    {
        boardCharges.Clear();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.angularVelocity = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.rotation = 0f;
        rb.Sleep();
        rb.WakeUp();
        //get the angle of initial velocity
        lockedAngle = arrow.transform.eulerAngles.z;
        lockedVel = 10 * arrow.transform.localScale.x;
        //hide any unused Charges or add used charges to a list
        if (positiveCharge1.transform.position == P1Pos)
        {
            positiveCharge1.SetActive(false);
        }
        else
        {
            boardCharges.Add(positiveCharge1);
        }
        if (positiveCharge2.transform.position == P2Pos)
        {
            positiveCharge2.SetActive(false);
        }
        else
        {
            boardCharges.Add(positiveCharge2);
        }
        if (negativeCharge1.transform.position == N1Pos)
        {
            negativeCharge1.SetActive(false);
        }
        else
        {
            boardCharges.Add(negativeCharge1);
        }
        if (negativeCharge2.transform.position == N2Pos)
        {
            negativeCharge2.SetActive(false);
        }
        else
        {
            boardCharges.Add(negativeCharge2);
        }
        thingsToHide.SetActive(false);
        arrow.SetActive(false);
        PlayButton.SetActive(false);
        ResetButton.SetActive(true);
        NextButton.SetActive(false);

        onAngle = false;
        onPlace = false;
        //now that the simulation is started, we need to change the charges from being buttons to now physical things
        positiveCharge1.GetComponent<CircleCollider2D>().isTrigger = false;
        positiveCharge2.GetComponent<CircleCollider2D>().isTrigger = false;
        negativeCharge1.GetComponent<CircleCollider2D>().isTrigger = false;
        negativeCharge2.GetComponent<CircleCollider2D>().isTrigger = false;

        float AngleInRad = lockedAngle * (Mathf.PI / 180f);
        rb.AddForce(new Vector2(lockedVel * Mathf.Cos(AngleInRad), lockedVel * Mathf.Sin(AngleInRad)), ForceMode2D.Impulse);
        simulationStarted = true;
    }

    public void ResetSimulation()
    {
        LoadLevel(Levels[level].transform.Find("playerLoc").localPosition, Levels[level].transform.Find("goalLoc").localPosition, level, false);
    }

}