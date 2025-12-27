using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TalkManager : Singleton<TalkManager>
{
    [SerializeField] private GameObject talkPanelA;
    [SerializeField] private GameObject talkPanelB;

    private void Start()
    {
        talkPanelA.SetActive(false);
        talkPanelB.SetActive(false);
    }

    public void Talk(string text, PlayerName playerName)
    {
        if (playerName == PlayerName.A)
        {
            StopCoroutine(nameof(StartTalkingA));
            StartCoroutine(StartTalkingA(text));
        }
        else
        {
            StopCoroutine(nameof(StartTalkingB));
            StartCoroutine(StartTalkingB(text));
        }
    }

    public IEnumerator StartTalkingA(string text)
    {
        talkPanelA.SetActive(true);
        talkPanelA.GetComponentInChildren<TextMeshProUGUI>().text = text;

        yield return new WaitForSeconds(5f);
        talkPanelA.SetActive(false);
    }

    public IEnumerator StartTalkingB(string text)
    {
        talkPanelB.SetActive(true);
        talkPanelB.GetComponentInChildren<TextMeshProUGUI>().text = text;

        yield return new WaitForSeconds(5f);
        talkPanelB.SetActive(false);
    }
}
