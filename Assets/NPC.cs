using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
    public static bool hasSpoken = false;

    [SerializeField] private string dialogueText = "Portal jest otwarty. Idz, zanim mrok znowu zamknie przejscie.";
    [SerializeField] private float bubbleHeight = 2.35f;
    [SerializeField] private float bubbleDuration = 3f;
    [SerializeField] private Vector2 bubbleSize = new Vector2(3.8f, 0.9f);

    private GameObject bubble;
    private TextMeshProUGUI bubbleText;
    private float hideAt;

    private void OnMouseDown()
    {
        hasSpoken = true;
        ShowSpeechBubble();
    }

    private void LateUpdate()
    {
        if (bubble == null || !bubble.activeSelf)
        {
            return;
        }

        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            Vector3 direction = bubble.transform.position - mainCamera.transform.position;
            bubble.transform.rotation = Quaternion.LookRotation(direction);
        }

        if (Time.time >= hideAt)
        {
            bubble.SetActive(false);
        }
    }

    private void ShowSpeechBubble()
    {
        if (bubble == null)
        {
            CreateSpeechBubble();
        }

        bubbleText.text = dialogueText;
        bubble.transform.position = transform.position + Vector3.up * bubbleHeight;
        bubble.SetActive(true);
        hideAt = Time.time + bubbleDuration;
    }

    private void CreateSpeechBubble()
    {
        bubble = new GameObject("NPC Speech Bubble");
        bubble.transform.SetParent(transform, false);
        bubble.transform.localPosition = Vector3.up * bubbleHeight;
        bubble.transform.localScale = Vector3.one * 0.01f;

        Canvas canvas = bubble.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 50;

        RectTransform canvasRect = bubble.GetComponent<RectTransform>();
        canvasRect.sizeDelta = bubbleSize * 100f;

        GameObject panel = new GameObject("Panel");
        panel.transform.SetParent(bubble.transform, false);

        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.05f, 0.04f, 0.03f, 0.9f);

        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 0.78f, 0.28f, 0.95f);
        outline.effectDistance = new Vector2(3f, -3f);

        GameObject tail = new GameObject("Tail");
        tail.transform.SetParent(bubble.transform, false);

        RectTransform tailRect = tail.AddComponent<RectTransform>();
        tailRect.anchorMin = new Vector2(0.5f, 0f);
        tailRect.anchorMax = new Vector2(0.5f, 0f);
        tailRect.anchoredPosition = new Vector2(0f, -18f);
        tailRect.sizeDelta = new Vector2(34f, 34f);
        tailRect.localRotation = Quaternion.Euler(0f, 0f, 45f);

        Image tailImage = tail.AddComponent<Image>();
        tailImage.color = panelImage.color;

        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(panel.transform, false);

        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(18f, 12f);
        textRect.offsetMax = new Vector2(-18f, -12f);

        bubbleText = textObject.AddComponent<TextMeshProUGUI>();
        bubbleText.alignment = TextAlignmentOptions.Center;
        bubbleText.color = new Color(1f, 0.95f, 0.82f, 1f);
        bubbleText.fontSize = 28f;
        bubbleText.enableWordWrapping = true;
        bubbleText.text = dialogueText;

        bubble.SetActive(false);
    }
}
