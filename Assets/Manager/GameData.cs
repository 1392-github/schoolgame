using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

[Flags]
public enum TutorialState
{
    SCHOOL_FIRST = 1
}
[Serializable]
public class StartGrade
{
    public int[] studyExp;
    public int[] stat;
    public (int[], int[]) GetStart()
    {
        int mul = UniversityManager.universityCount[2] >= 1 ? 9 : 8;
        return (studyExp.Select(x => x * mul / 10).ToArray(), stat.Select(x => x == 0 ? 0 : ((x + 1) * mul / 10 - 1)).ToArray());
    }
}
public static class GameData
{
    #region 저장 데이터
    public static string name;
    public static string school;
    public static int birth;
    public static int playthrough;
    public static long exp;
    public static int money;
    public static DateTime time;
    public static TimeSpan timeSpeed;
    public static bool inClass;
    public static bool inSchool;
    public static string currentScene;
    public static int mapArgs;
    public static long[] studyExp;
    public static int schedule;
    public static bool[] achCompleted;
    public static int clas;
    public static List<int> inventory;
    public static int[] stat;
    public static List<Experimental> experimental;
    public static DateTime startTime;
    public static TimeSpan totalPlayTime;
    public static List<Quest> quest;
    public static Quest1[] pendingQuest;
    public static TutorialState tutorialState;
    public static bool hiddenLevelMode;
    public static bool[] worldBookUnlocked;
    public static StartGrade[] startGrade;

    public static bool init;
    public static List<Item> items;
    public static List<StatType> statTypes;

    public static float x; // 이건 처음 넘겨줄 때만 씀
    public static float y; // 이것도 마찬가지
    #endregion
    #region 저장 데이터가 아닌 변수들
    public static int startYear;
    public static SuneungDays suneungDays;
    public static DateTime firstDay;
    public static string saveName;
    public static int grade => time.Year - startYear + (time.Month <= 2 ? 0 : 1);
    public static int semester => (time.Month <= 2 || time.Month >= 9 ? 2 : 1);
    public static bool nextDayOnHome;
    public static HomeUIManager uiManager;
    public static QuestPreview questPreview;
    public static bool weekendOrVacation
    {
        get
        {
            DayOfWeek dayOfWeek = time.DayOfWeek;
            int month = time.Month;
            return month <= 2 || month == 8 || dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday;
        }
    }
    public static Curriculum curriculum;
    public static ExamType[] type1Exams;
    public static DateTime[] type1ExamDate;
    public static DateTime[] type2ExamDate;
    public static bool pause;
    public static DateTime graduationDate;
    public static bool newGradeStart;
    static readonly int[] firstWed = { 3, 2, 1, 0, 6, 5, 4 };
    static readonly int[] lastWed = { -4, -5, -6, 0, -  1, -2, -3 };
    static readonly int[] thirdThu = { 18, 17, 16, 15, 14, 20, 19 };
    #endregion
    #region 상수들
    public const int worldBookCount = 4;
    public static readonly char[] bannedCharInSaveName = { '\\', '/', ':', '*', '?', '"', '<', '>', '|' };
    #endregion
    #region 강화 정보 속성
    public static long needExpForLvUP => (long)(30 * Mathf.Pow(1.07f, stat[0]));
    public static float studyLvBonus => Mathf.Pow(1.03f, stat[0]) * UniversityManager.studyLvBonus;
    public static int LvIncome => (int)(10000 * Mathf.Pow(1.025f, stat[1]) * UniversityManager.incomeMul);
    public static int maxQuest => ((hiddenLevelMode ? stat[3] / 10 : stat[2]) + 1) * UniversityManager.questMaxMul;
    public static int questTime
    {
        get
        {
            if (hiddenLevelMode)
            {
                return stat[3] / 10 * UniversityManager.questDurMul;
            }
            else
            {
                if (stat[3] >= 20)
                {
                    return (stat[3] * 3 - 27) * UniversityManager.questDurMul;
                }
                else if (stat[3] >= 10)
                {
                    return (stat[3] * 2 - 8) * UniversityManager.questDurMul;
                }
                else
                {
                    return (stat[3] + 1) * UniversityManager.questDurMul;
                }
            }
        }
    }
    #endregion
    public static Player player;
    public static void Load(SaveFile8 save)
    {
        time = DateTime.ParseExact(save.time, "yyyy-MM-dd HH:mm:ss", null);
        timeSpeed = TimeSpan.Parse(save.timeSpeed);
        name = save.name;
        school = save.school;
        birth = save.birth;
        playthrough = save.playthrough;
        exp = save.exp;
        money = save.money;
        studyExp = save.studyExp;
        schedule = save.schindex;
        inClass = save.inclass;
        inSchool = save.inschool;
        clas = save.clas;
        inventory = save.inventory;
        achCompleted = save.achCompleted;
        experimental = save.experimental;
        currentScene = save.map;
        mapArgs = save.mapextra;
        stat = save.stat;
        x = save.x;
        y = save.y;
        startTime = DateTime.ParseExact(save.startTime, "yyyy-MM-dd HH:mm:ss", null);
        totalPlayTime = TimeSpan.ParseExact(save.totalPlayTime, "d\\:hh\\:mm\\:ss", null);
        quest = save.quest;
        pendingQuest = save.pendingQuest;
        hiddenLevelMode = save.hiddenLevelMode;
        ExamManager.type1Exam = save.type1Exam;
        ExamManager.type2Exam = save.type2Exam;
        ExamManager.currentExamType = save.currentExamType;
        ExamManager.currentExam = save.currentExam;
        worldBookUnlocked = save.worldBookUnlocked;
        UniversityManager.universityCount = save.universityCount;
        UniversityManager.admissionType = save.admissionType;
        UniversityManager.appliedUniversities = save.appliedUniversities;
        UniversityManager.appliedUniversityCount = save.appliedUniversityCount;
        UniversityManager.applicationPassed = save.applicationPassed;
        UniversityManager.universityAdmissionInfo = save.universityAdmissionInfo;
        UniversityManager.announcementOpened = save.announcementOpened;
        UniversityManager.finalUniversity = save.finalUniversity;
        startGrade = save.startGrade;
        if (save.introCompleted) Load2();
    }
    public static void Load2()
    {
        startYear = birth + 16;
        firstDay = new DateTime(startYear, 3, 2, 8, 0, 0);
        if (firstDay.DayOfWeek == DayOfWeek.Saturday) firstDay = firstDay.AddDays(2);
        if (firstDay.DayOfWeek == DayOfWeek.Sunday) firstDay = firstDay.AddDays(1);
        if (time == default)
        {
            time = firstDay;
        }
        Array.Resize(ref stat, statTypes.Count);
        Array.Resize(ref startGrade[0].stat, statTypes.Count);
        Array.Resize(ref startGrade[1].stat, statTypes.Count);
        graduationDate = new DateTime(startYear + 2, 12, 31);
        if (graduationDate.DayOfWeek == DayOfWeek.Saturday) graduationDate = graduationDate.AddDays(-1);
        if (graduationDate.DayOfWeek == DayOfWeek.Sunday) graduationDate = graduationDate.AddDays(-2);
        type1ExamDate = new DateTime[type1Exams.Length];
        for (int i = 0; i < type1Exams.Length; i++)
        {
            if (type1Exams[i].dateType == ExamType.DateType.BEFORE_GRADUATION)
            {
                type1ExamDate[i] = graduationDate.AddDays(-1);
            }
            else
            {
                type1ExamDate[i] = new DateTime(startYear + type1Exams[i].grade - 1, type1Exams[i].month, DateTime.DaysInMonth(1, type1Exams[i].month)); // DaysInMonth에서 month는 2가 아니기에(2월에 시험없고 방학임) year 값은 상관없어서 1 넣음
            }
            if (type1ExamDate[i].DayOfWeek == DayOfWeek.Saturday) type1ExamDate[i] = type1ExamDate[i].AddDays(-1);
            if (type1ExamDate[i].DayOfWeek == DayOfWeek.Sunday) type1ExamDate[i] = type1ExamDate[i].AddDays(-2);
        }
        type2ExamDate = new DateTime[curriculum.type2Exam.Length];
        for (int i = 0; i < curriculum.type2Exam.Length; i++)
        {
            DateTime c;
            switch (curriculum.type2Exam[i].dateType)
            {
                case ExamType.DateType.FIRST_WEDNESDAY:
                    c = new DateTime(startYear + curriculum.type2Exam[i].grade - 1, curriculum.type2Exam[i].month, 1);
                    type2ExamDate[i] = c.AddDays(firstWed[(int)c.DayOfWeek]);
                    break;
                case ExamType.DateType.LAST_WEDNESDAY:
                    c = new DateTime(startYear + curriculum.type2Exam[i].grade - 1, curriculum.type2Exam[i].month, DateTime.DaysInMonth(1, curriculum.type2Exam[i].month));
                    type2ExamDate[i] = c.AddDays(lastWed[(int)c.DayOfWeek]);
                    break;
                case ExamType.DateType.LAST_WEEKDAY:
                    // Type 1에서만 쓰는 거라 구현안함
                    break;
                case ExamType.DateType.BEFORE_GRADUATION:
                    // Type 1에서만 쓰는 거라 구현안함
                    break;
                case ExamType.DateType.SUNEUNG:
                    if (curriculum.type2Exam[i].grade != 3 || curriculum.type2Exam[i].month != 11) throw new ArgumentException("ExamType.DateType.SUNEUNG only availble in 3rd grade november type 2 exam.");
                    if (startYear >= 1991 && startYear - 1991 < suneungDays.days.Length)
                    {
                        type2ExamDate[i] = DateTime.ParseExact(suneungDays.days[startYear - 1991], "yyyy-MM-dd", null);
                    }
                    else
                    {
                        c = new DateTime(startYear + 2, 11, 1);
                        type2ExamDate[i] = c.AddDays(thirdThu[(int)c.DayOfWeek]);
                    }
                    break;
            }
        }
        StudentCard.LoadPhoto();
        Array.Resize(ref worldBookUnlocked, worldBookCount);
        UniversityManager.Init();
    }
    public static void Save()
    {
        SaveFile8 save = new SaveFile8();
        save.version = 8;
        save.versionName = "21";
        save.time = time.ToString("yyyy-MM-dd HH:mm:ss");
        save.timeSpeed = timeSpeed.ToString();
        save.name = name;
        save.school = school;
        save.birth = birth;
        save.playthrough = playthrough;
        save.exp = exp;
        save.money = money;
        save.studyExp = studyExp;
        save.map = currentScene;
        save.mapextra = mapArgs;
        if (currentScene != "Home")
        {
            Transform playerTransform = player.transform;
            save.x = playerTransform.position.x;
            save.y = playerTransform.position.y;
        }
        save.schindex = schedule;
        save.inclass = inClass;
        save.inschool = inSchool;
        save.achCompleted = achCompleted;
        save.clas = clas;
        save.inventory = inventory;
        save.stat = stat;
        save.experimental = experimental;
        save.startTime = startTime.ToString("yyyy-MM-dd HH:mm:ss");
        save.totalPlayTime = totalPlayTime.ToString("d\\:hh\\:mm\\:ss");
        save.tutorialState = tutorialState;
        save.quest = quest;
        save.pendingQuest = pendingQuest;
        save.hiddenLevelMode = hiddenLevelMode;
        save.introCompleted = true;
        save.type1Exam = ExamManager.type1Exam;
        save.type2Exam = ExamManager.type2Exam;
        save.currentExamType = ExamManager.currentExamType;
        save.currentExam = ExamManager.currentExam;
        save.studentCardPatternColor = StudentCard.patternColor;
        save.worldBookUnlocked = worldBookUnlocked;
        save.universityCount = UniversityManager.universityCount;
        save.admissionType = UniversityManager.admissionType;
        save.appliedUniversities = UniversityManager.appliedUniversities;
        save.appliedUniversityCount = UniversityManager.appliedUniversityCount;
        save.applicationPassed = UniversityManager.applicationPassed;
        save.universityAdmissionInfo = UniversityManager.universityAdmissionInfo;
        save.announcementOpened = UniversityManager.announcementOpened;
        save.finalUniversity = UniversityManager.finalUniversity;
        save.startGrade = startGrade;
        File.WriteAllText(Path.Join(Application.persistentDataPath, "saves", saveName), JsonUtility.ToJson(save));
    }
    public static void giveStudyExp(int sub, int min, int max)
    {
        float bonus = studyLvBonus * UniversityManager.GetStudyBonusSubject(sub);
        int amount = Random.Range((int)(min * bonus), (int)(max * bonus) + 1);
        studyExp[sub] += amount;
        if (player != null) player.SendMessage($"{Util.subjectName[sub]} 능력치가 {Mathf.Abs(amount)} {(amount >= 0 ? "증가" : "감소")}했습니다");
        for (int i = quest.Count - 1; i >= 0; i--)
        {
            Quest q = quest[i];
            bool complete = true;
            for (int j = 0; j < 5; j++)
            {
                if (studyExp[j] < q.req[j])
                {
                    complete = false;
                    break;
                }
            }
            if (complete)
            {
                if (player != null)
                {
                    player.SendMessage($"퀘스트를 성공하여 {(long)(q.reward * UniversityManager.questRewardMul)} XP를 획득했습니다");
                }
                GiveExp((long)(q.reward * UniversityManager.questRewardMul), false);
                quest.RemoveAt(i);
            }
        }
        if (player != null)
        {
            player.UpdateQuestList();
        }
        if (questPreview != null) questPreview.UpdatePreview();
    }
    public static void GiveExp(long amount, bool msg = true)
    {
        exp += amount;
        if (msg)
        {
            if (player != null) player.SendMessage($"{amount} 경험치를 획득했습니다");
        }
        if (uiManager != null) uiManager.UpdateXPDisplay();
        if (hiddenLevelMode)
        {
            while (exp >= needExpForLvUP)
            {
                exp -= needExpForLvUP;
                for (int i = 0; i < stat.Length; i++)
                {
                    stat[i]++;
                }
                if (player != null)
                {
                    player.SendMessage($"레벨 {stat[0] + 1}을 달성했습니다");
                    player.UpdateLv();
                }
            }
        }
    }
    public static bool ExperimentalCheck(Experimental e)
    {
        return experimental.Contains(e);
    }
    public static void NewGame()
    {
        time = default;
        timeSpeed = TimeSpan.Zero;
        playthrough = 1;
        money = 0;
        exp = 0;
        studyExp = new long[5];
        ExamManager.type1Exam = new ExamScore[0];
        ExamManager.type2Exam = new ExamScore[0];
        ExamManager.currentExamType = 0;
        ExamManager.currentExam = 0;
        currentScene = "Home";
        mapArgs = 0;
        x = 0;
        y = 0;
        schedule = 0;
        inClass = false;
        inSchool = true;
        achCompleted = new bool[0];
        clas = -1;
        inventory = new List<int>();
        stat = new int[0];
        experimental = new List<Experimental>();
        startTime = DateTime.Now;
        totalPlayTime = TimeSpan.Zero;
        quest = new List<Quest>();
        tutorialState = 0;
        hiddenLevelMode = false;
        StudentCard.patternColor = "#000064";
        worldBookUnlocked = new bool[worldBookCount];
        UniversityManager.universityCount = new int[0];
        UniversityManager.admissionType = AdmissionType.None;
        UniversityManager.appliedUniversities = new int[0];
        UniversityManager.appliedUniversityCount = 0;
        UniversityManager.applicationPassed = new bool[0];
        UniversityManager.universityAdmissionInfo = new UniversityAdmissionInfo[0];
        UniversityManager.announcementOpened = false;
        UniversityManager.finalUniversity = -1;
        startGrade = new StartGrade[2];
        startGrade[0] = new StartGrade() { studyExp = new int[5], stat = new int[0] };
        startGrade[1] = new StartGrade() { studyExp = new int[5], stat = new int[0] };
        SceneManager.LoadScene("IntroScene");
    }
    public static void NewGamePlus(int grade)
    {
        playthrough++;
        exp = 0;
        money = 0;
        timeSpeed = TimeSpan.Zero;
        inClass = false;
        inSchool = true;
        currentScene = "Home";
        mapArgs = 0;
        if (grade == 1)
        {
            time = firstDay;
            Array.Clear(studyExp, 0, 5);
            Array.Clear(stat, 0, stat.Length);
        }
        else
        {
            time = new DateTime(startYear + grade - 1, 3, 1);
            int[] studyExp1;
            (studyExp1, stat) = startGrade[grade - 2].GetStart();
            studyExp = studyExp1.Select(x => (long)x).ToArray(); // 향후 studyExp는 long[] → int[]로 다시 바꿀 듯
            newGradeStart = true;
            void DecreaseStartGrade(int grade)
            {
                (int[] studyExp, int[] stat) = startGrade[grade].GetStart();
                startGrade[grade].studyExp = studyExp;
                startGrade[grade].stat = stat;
            }
            DecreaseStartGrade(0);
            if (grade == 3)
            {
                DecreaseStartGrade(1);
            }
        }
        schedule = 0;
        clas = Random.Range(0, 10);
        inventory.Clear();
        quest.Clear();
        pendingQuest[0].reward = 0;
        nextDayOnHome = true;

        for (int i = 0; i < ExamManager.type1Exam.Length; i++)
        {
            ExamManager.type1Exam[i] = new ExamScore();
        }
        for (int i = 0; i < ExamManager.type2Exam.Length; i++)
        {
            ExamManager.type2Exam[i] = new ExamScore();
        }

        if (UniversityManager.finalUniversity != -1)
        {
            UniversityManager.universityCount[UniversityManager.finalUniversity]++;
        }
        UniversityManager.admissionType = AdmissionType.None;
        Array.Fill(UniversityManager.appliedUniversities, -1);
        UniversityManager.appliedUniversityCount = 0;
        Array.Clear(UniversityManager.applicationPassed, 0, 3);
        UniversityManager.announcementOpened = false;
        UniversityManager.finalUniversity = -1;
        UniversityManager.UpdateUniversityEffect();
        Save();
        HomeUIManager.newGamePlusStartEffect = true;
        SceneManager.LoadScene("HomeScene");
    }
}
