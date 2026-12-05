using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SaveItem : MonoBehaviour
{
    public string saveName;
    public Image backgroundImage;
    public TextMeshProUGUI saveNameText;
    public TextMeshProUGUI school;
    public TextMeshProUGUI studentName;
    public TextMeshProUGUI birthYear;
    public TextMeshProUGUI date;
    public SelectSaveManager manager;
    T GetSaveFile<T>() where T : SaveFile0
    {
        return JsonUtility.FromJson<T>(File.ReadAllText(Path.Join(Application.persistentDataPath, "saves", saveName)));
    }
    public void Display()
    {
        SaveFile0 save = GetSaveFile<SaveFile0>();
        saveNameText.text = saveName;
        school.text = save.school;
        studentName.text = save.name;
        birthYear.text = save.birth.ToString();
        date.text = $"({save.playthrough}){save.time.Substring(0, 10)}";
    }
    public void Select()
    {
        if (manager.selectedSave != null)
        {
            manager.selectedSave.backgroundImage.color = Color.white;
        }
        manager.selected = saveName;
        manager.selectedSave = this;
        manager.SetButton(true);
        backgroundImage.color = new Color32(192, 192, 192, 255);
    }
}
