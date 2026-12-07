using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class SaveItem : MonoBehaviour
{
    public string saveName;
    public Image backgroundImage;
    public TextMeshProUGUI saveNameText;
    public TextMeshProUGUI school;
    public TextMeshProUGUI studentName;
    public TextMeshProUGUI birthYear;
    public TextMeshProUGUI date;
    public GameObject edit;
    public TMP_InputField editSaveName;
    public TMP_InputField editSchool;
    public TMP_InputField editStudentName;
    public SelectSaveManager manager;
    T GetSaveFile<T>() where T : SaveFile0
    {
        return JsonUtility.FromJson<T>(File.ReadAllText(Path.Join(Application.persistentDataPath, "saves", saveName)));
    }
    public void Start()
    {
        editSaveName.onSubmit.AddListener(SubmitEdit);
        editSchool.onSubmit.AddListener(SubmitEdit);
        editStudentName.onSubmit.AddListener(SubmitEdit);
    }
    public void Display()
    {
        SaveFile0 save = GetSaveFile<SaveFile0>();
        saveNameText.text = saveName;
        editSaveName.text = saveName;
        school.text = save.school;
        editSchool.text = save.school;
        studentName.text = save.name;
        editStudentName.text = save.name;
        birthYear.text = save.birth.ToString();
        date.text = $"({save.playthrough}){save.time.Substring(0, 10)}";
    }
    public void Edit()
    {
        edit.SetActive(true);
    }
    public void SubmitEdit(string dummy)
    {
        if (editSaveName.text.IndexOfAny(GameData.bannedCharInSaveName) >= 0)
        {
            Util.Message("학생부 이름에는 \\, /, :, *, ?, \", <, >, |를 쓸 수 없습니다.");
            return;
        }
        string oldPath = Path.Join(Application.persistentDataPath, "saves", saveName);
        string newPath = Path.Join(Application.persistentDataPath, "saves", editSaveName.text);
        if (oldPath != newPath && File.Exists(newPath))
        {
            Util.Message("이미 있는 학생부 이름입니다.");
            return;
        }
        JObject save = JObject.Parse(File.ReadAllText(oldPath));
        save["school"] = editSchool.text;
        save["name"] = editStudentName.text;
        File.WriteAllText(newPath, save.ToString(Formatting.None));
        if (oldPath != newPath)
        {
            File.Delete(oldPath);
        }
        string studentCardPhoto = Path.Join(Application.persistentDataPath, "studentCardPhoto", saveName);
        if (File.Exists(studentCardPhoto))
        {
            File.Move(studentCardPhoto, Path.Join(Application.persistentDataPath, "studentCardPhoto", editSaveName.text));
        }
        saveName = editSaveName.text;
        manager.selected = editSaveName.text;
        saveNameText.text = editSaveName.text;
        school.text = editSchool.text;
        studentName.text = editStudentName.text;
        manager.inEdit = false;
        manager.SetButton(true);
        edit.SetActive(false);
    }
    public void Select()
    {
        if (manager.inEdit)
        {
            return;
        }
        if (manager.selectedSave != null)
        {
            manager.selectedSave.backgroundImage.color = Color.white;
        }
        manager.selected = saveName;
        manager.selectedPath = Path.Join(Application.persistentDataPath, "saves", saveName);
        manager.selectedSave = this;
        manager.SetButton(true);
        backgroundImage.color = new Color32(192, 192, 192, 255);
    }
}
