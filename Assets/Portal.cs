using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Portal : MonoBehaviour
{
    [SerializeField] private string fightSceneName = "SampleScene";
    [SerializeField] private string lockedMessage = "Portal jest zablokowany. Potrzebujesz czarodzieja, aby go otworzyc.";
    [SerializeField] private float messageHeight = 2.5f;
    [SerializeField] private float messageDuration = 3f;
    [SerializeField] private Vector2 messageSize = new Vector2(4.4f, 1f);

    private GameObject messageBubble;
    private TextMeshProUGUI messageText;
    private float hideAt;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name != "Player")
        {
            return;
        }

        if (NPC.hasSpoken)
        {
            SceneManager.LoadScene(fightSceneName);
            return;
        }

        ShowLockedMessage();
    }

    private void LateUpdate()
    {
        if (messageBubble == null || !messageBubble.activeSelf)
        {
            return;
        }

        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            Vector3 direction = messageBubble.transform.position - mainCamera.transform.position;
            messageBubble.transform.rotation = Quaternion.LookRotation(direction);
        }

        if (Time.time >= hideAt)
        {
            messageBubble.SetActive(false);
        }
    }

    private void ShowLockedMessage()
    {
        if (messageBubble == null)
        {
            CreateMessageBubble();
        }

        messageText.text = lockedMessage;
        messageBubble.transform.position = transform.position + Vector3.up * messageHeight;
        messageBubble.SetActive(true);
        hideAt = Time.time + messageDuration;
    }

    private void CreateMessageBubble()
    {
        messageBubble = new GameObject("Portal Locked Message");
        messageBubble.transform.SetParent(transform, false);
        messageBubble.transform.localPosition = Vector3.up * messageHeight;
        messageBubble.transform.localScale = Vector3.one * 0.01f;

        Canvas canvas = messageBubble.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 60;

        RectTransform canvasRect = messageBubble.GetComponent<RectTransform>();
        canvasRect.sizeDelta = messageSize * 100f;

        GameObject panel = new GameObject("Panel");
        panel.transform.SetParent(messageBubble.transform, false);

        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.07f, 0.02f, 0.03f, 0.92f);

        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(0.95f, 0.28f, 0.18f, 0.95f);
        outline.effectDistance = new Vector2(3f, -3f);

        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(panel.transform, false);

        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(18f, 12f);
        textRect.offsetMax = new Vector2(-18f, -12f);

        messageText = textObject.AddComponent<TextMeshProUGUI>();
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.color = new Color(1f, 0.88f, 0.72f, 1f);
        messageText.fontSize = 26f;
        messageText.enableWordWrapping = true;
        messageText.text = lockedMessage;

        messageBubble.SetActive(false);
    }
}
