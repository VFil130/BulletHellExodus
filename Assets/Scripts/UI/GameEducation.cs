using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameEducation : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Image buttonImage;
    [SerializeField] private Color colorA = Color.white;
    [SerializeField] private Color colorB = new Color(0.8f, 0.8f, 1f);

    private bool isFirstTime = true;
    private bool isAnimating = false;

    private void Start()
    {
        if (PlayerPrefs.HasKey("PanelShown") && PlayerPrefs.GetInt("PanelShown") == 1)
        {
            isFirstTime = false;
            if (buttonImage != null)
                buttonImage.color = colorA;
        }
        else
        {
            if (buttonImage != null)
                StartCoroutine(AnimateColor());
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
        }
    }

    public void Show()
    {
        if (isFirstTime)
        {
            isFirstTime = false;
            isAnimating = false;
            PlayerPrefs.SetInt("PanelShown", 1);
            PlayerPrefs.Save();

            if (buttonImage != null)
            {
                StopAllCoroutines();
                buttonImage.color = colorA;
            }
        }

        panel.SetActive(true);
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    private IEnumerator AnimateColor()
    {
        isAnimating = true;
        float t = 0;

        while (isAnimating)
        {
            t += Time.deltaTime;
            float pingPong = Mathf.PingPong(t, 1);
            buttonImage.color = Color.Lerp(colorA, colorB, pingPong);
            yield return null;
        }
    }
}