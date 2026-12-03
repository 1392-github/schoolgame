using System;
using UnityEngine;
using TMPro;

public class TopCanvas : MonoBehaviour
{
    public HoverTextObject hoverText;
    public static TopCanvas instance = null;
    public ChatManager chatManager;
    [SerializeField] GameObject confirm;
    [SerializeField] TextMeshProUGUI confirmText;
    [SerializeField] GameObject message;
    [SerializeField] TextMeshProUGUI messageText;
    Action onConfirm;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            ChatManager.instance = chatManager;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Confirm(string message, Action onConfirm)
    {
        confirmText.text = message;
        this.onConfirm = onConfirm;
        this.message.SetActive(false);
        confirm.SetActive(true);
    }
    public void ConfirmClick()
    {
        confirm.SetActive(false);
        if (onConfirm == null)
        {
            Debug.LogWarning("onConfirm이 null인 상태에서 ConfirmClick이 실행되었습니다.");
        }
        else
        {
            onConfirm();
            onConfirm = null;
        }
    }
    public void Message(string message)
    {
        messageText.text = message;
        confirm.SetActive(false);
        this.message.SetActive(true);
    }
}
