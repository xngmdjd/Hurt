using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : SingletonMonobehaviour<TimeManager>, ISaveable
{
    //private int gameYear = 1;
    //private Season gameSeason = Season.Spring;
    private int gameDay = 1;
    private int gameHour = 6;
    private int gameMinute = 30;
    private int gameSecond = 0;
    //private string gameDayOfWeek = "Mon";

    //private bool isGameEnded = false;
    private bool isSleeping = false;
    public bool IsSleeping => isSleeping;


    private bool gameClockPaused = false;

    private float gameTick = 0f;

    private string _iSaveableUniqueID;

    public string ISaveableUniqueID { get => _iSaveableUniqueID; set => _iSaveableUniqueID = value; }

    private GameObjectSave _gameObjectSave;

    public GameObjectSave GameObjectSave { get => _gameObjectSave; set => _gameObjectSave = value; }

    protected override void Awake()
    {
        base.Awake();

        ISaveableUniqueID = GetComponent<GenerateGUID>().GUID;
        GameObjectSave = new GameObjectSave();
    }

    private void OnEnable()
    {
        ISaveableRegister();

        EventHandler.BeforeSceneUploadEvent += BeforeSceneUnLoadFadeOut;
        EventHandler.AfterSceneLoadEvent += AfterSceneLoadFadeIn;
    }
    private void OnDisable()
    {
        ISaveableDeregister();

        EventHandler.BeforeSceneUploadEvent -= BeforeSceneUnLoadFadeOut;
        EventHandler.AfterSceneLoadEvent -= AfterSceneLoadFadeIn;
    }

    private void BeforeSceneUnLoadFadeOut()
    {
        gameClockPaused = true;
    }

    private void AfterSceneLoadFadeIn()
    {
        gameClockPaused = false;
    }

    private void Start()
    {
        EventHandler.CallAdvanceGameMinuteEvent(gameDay, gameHour, gameMinute, gameSecond);
    }

    private void Update()
    {
        if (!gameClockPaused)
        {
            GameTick();
        }
    }

    private void GameTick()
    {
        gameTick += Time.deltaTime;
        if(gameTick >= Settings.secondsPerGameSecond)
        {
            gameTick -= Settings.secondsPerGameSecond;
            UpdateGameSecond();
        }
    }

    private void UpdateGameSecond()
    {
        gameSecond++;

        if(gameSecond > 59)
        {
            gameSecond = 0;
            gameMinute++;

            if(gameMinute > 59)
            {
                gameMinute = 0;
                gameHour++;

                if(gameHour > 23)
                {
                    gameHour = 0;
                    gameDay++;
                    
                    EventHandler.CallAdvanceGameDayEvent(gameDay, gameHour, gameMinute, gameSecond);
                }

                EventHandler.CallAdvanceGameHourEvent(gameDay, gameHour, gameMinute, gameSecond);
            }

            EventHandler.CallAdvanceGameMinuteEvent(gameDay, gameHour, gameMinute, gameSecond);
        }
    }


    public void SleepUntilNextMorningWithSceneFade()
    {
        StartCoroutine(SleepRoutineWithSceneFade());
    }

    private IEnumerator SleepRoutineWithSceneFade()
    {
        if (isSleeping) yield break;

        isSleeping = true;
        gameClockPaused = true;

        gameDay++;

        EventHandler.CallBeforeSceneUploadFadeOutEvent();
        yield return StartCoroutine(SceneControllerManager.Instance.Fade(1f));

        gameHour = 6;
        gameMinute = 30;
        gameSecond = 0;
        gameTick = 0f;

        EventHandler.CallAdvanceGameDayEvent(gameDay, gameHour, gameMinute, gameSecond);
        EventHandler.CallAdvanceGameHourEvent(gameDay, gameHour, gameMinute, gameSecond);
        EventHandler.CallAdvanceGameMinuteEvent(gameDay, gameHour, gameMinute, gameSecond);

        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(SceneControllerManager.Instance.Fade(0f));

        EventHandler.CallAfterSceneLoadFadeInEvent();

        gameClockPaused = false;
        isSleeping = false;
    }

    public void TestAdvanceGameDay()
    {
        for (int i = 0; i < 86400; i++)
        {
            UpdateGameSecond();
        }
    }

    public void ISaveableRegister()
    {
        SaveLoadManager.Instance.iSaveableObjectList.Add(this);
    }
    public void ISaveableDeregister()
    {
        SaveLoadManager.Instance.iSaveableObjectList.Remove(this);
    }

    public GameObjectSave ISaveableSave()
    {
        GameObjectSave.sceneData.Remove(Settings.PersistentScene);

        SceneSave sceneSave = new SceneSave();

        sceneSave.intDictionary = new Dictionary<string, int>();


        sceneSave.intDictionary.Add("gameDay", gameDay);
        sceneSave.intDictionary.Add("gameHour", gameHour);
        sceneSave.intDictionary.Add("gameMinute", gameMinute);
        sceneSave.intDictionary.Add("gameSecond", gameSecond);

        GameObjectSave.sceneData.Add(Settings.PersistentScene, sceneSave);
        return GameObjectSave;
    }

    public void ISaveableLoad(GameSave gameSave)
    {
        if(gameSave.gameObjectData.TryGetValue(ISaveableUniqueID, out GameObjectSave gameObjectSave))
        {
            GameObjectSave = gameObjectSave;

            if(GameObjectSave.sceneData.TryGetValue(Settings.PersistentScene, out SceneSave sceneSave))
            {
                if(sceneSave.intDictionary != null)
                {
                    if(sceneSave.intDictionary.TryGetValue("gameDay", out int savedGameDay))
                    {
                        gameDay = savedGameDay;
                    }

                    if (sceneSave.intDictionary.TryGetValue("gameHour", out int savedGameHour))
                    {
                        gameHour = savedGameHour;
                    }

                    if (sceneSave.intDictionary.TryGetValue("gameMinute", out int savedGameMinute))
                    {
                        gameMinute = savedGameMinute;
                    }

                    if (sceneSave.intDictionary.TryGetValue("gameSecond", out int savedGameSecond))
                    {
                        gameSecond = savedGameSecond;
                    }

                    gameTick = 0f;

                    EventHandler.CallAdvanceGameMinuteEvent(gameDay, gameHour, gameMinute, gameSecond);
                }
            }
        }
    }

    public void ISaveableStoreScene(string sceneName)
    {

    }
    public void ISaveableRestoreScene(string sceneName)
    {

    }
}
