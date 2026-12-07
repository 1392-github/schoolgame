using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if UNITY_STANDALONE_WIN
using SFB;
#endif

public class SelectSaveManager : MonoBehaviour
{
    [SerializeField] Transform saveList;
    [SerializeField] GameObject save;
    [SerializeField] Button[] menuButtons;
    public SaveItem selectedSave;
    public string selected;
    public bool inEdit;
    public string selectedPath;
    T GetSaveFile<T>() where T : SaveFile0
    {
        return JsonUtility.FromJson<T>(File.ReadAllText(selectedPath));
    }
    public void SetButton(bool value)
    {
        foreach (Button button in menuButtons)
        {
            button.interactable = value;
        }
    }
    void Start()
    {
        foreach (string file in Directory.GetFiles(Path.Join(Application.persistentDataPath, "saves")))
        {
            SaveItem save = Instantiate(this.save, saveList).GetComponent<SaveItem>();
            save.saveName = Path.GetFileName(file);
            save.manager = this;
            save.Display();
        }
    }
    public void Play()
    {
        GameData.saveName = selected;
        int version = GetSaveFile<SaveFile0>().version;
        SaveFile0 save;
        if (version < 8)
        {
            Util.Message("우리들의 학교생활 1.0~20 - 21~ 간의 호환은 지원되지 않습니다. 해당 파일을 플레이하려면 1.0~20 버전을 이용해 주세요.");
            return;
        }
        else if (version == 8)
        {
            save = GetSaveFile<SaveFile8>();
        }
        else
        {
            Util.Message($"호환되지 않는 버전입니다.\n{GetSaveFile<SaveFile0>().versionName} 이상의 버전으로 플레이해 주세요.");
            return;
        }
        SaveFile8 save2 = (SaveFile8)save;
        GameData.Load(save2);
        string scene;
        if (save2.introCompleted)
        {
            if (GameData.currentScene == "Home")
            {
                scene = "HomeScene";
            }
            else
            {
                scene = "GlobalScene";
            }
        }
        else
        {
            scene = "IntroScene";
        }
        SceneManager.LoadScene(scene);
    }
    public void Edit()
    {
        inEdit = true;
        SetButton(false);
        selectedSave.Edit();
    }
    public void Delete()
    {
        Util.Confirm($"정말로 \"{selected}\" 파일을 삭제하시겠습니까?", () =>
        {
            File.Delete(selectedPath);
            string studentCardPhoto = Path.Join(Application.persistentDataPath, "studentCardPhoto", selected);
            if (File.Exists(studentCardPhoto))
            {
                File.Delete(studentCardPhoto);
            }
            selected = null;
            SetButton(false);
            Destroy(selectedSave.gameObject);
        });
    }
    public void Export()
    {
#if UNITY_STANDALONE_WIN
        string path = StandaloneFileBrowser.SaveFilePanel("내보낼 경로 선택", "", selected, "");
        if (path != "")
        {
            File.Copy(selectedPath, path, true);
        }
#elif UNITY_ANDROID
        NativeFilePicker.ExportFile(selectedPath);
#endif
    }
    public void Import()
    {
        if (inEdit)
        {
            return;
        }
#if UNITY_STANDALONE_WIN
        string[] paths = StandaloneFileBrowser.OpenFilePanel("가져올 경로 선택", "", "", false);
        if (paths.Length > 0)
        {
            string path = paths[0];
            string name = Path.GetFileName(path);
            string newSaveName = name;
            int i = 1;
            while (File.Exists(Path.Join(Application.persistentDataPath, "saves", newSaveName)))
            {
                i++;
                newSaveName = name + i.ToString();
            }
            File.Copy(path, Path.Join(Application.persistentDataPath, "saves", newSaveName));
            SaveItem save = Instantiate(this.save, saveList).GetComponent<SaveItem>();
            save.saveName = newSaveName;
            save.manager = this;
            save.Display();
            save.Select();
        }
#elif UNITY_ANDROID
        NativeFilePicker.PickFile((path) =>
        {
            if (path != null)
            {
                string name = Path.GetFileName(path);
                string newSaveName = name;
                int i = 1;
                while (File.Exists(Path.Join(Application.persistentDataPath, "saves", newSaveName)))
                {
                    i++;
                    newSaveName = name + i.ToString();
                }
                File.Copy(path, Path.Join(Application.persistentDataPath, "saves", newSaveName));
                SaveItem save = Instantiate(this.save, saveList).GetComponent<SaveItem>();
                save.saveName = newSaveName;
                save.manager = this;
                save.Display();
                save.Select();
            }
        });
#endif
    }
}
