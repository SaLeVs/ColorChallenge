using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Fills the credits text from a CreditsDataSO every time the credits screen opens.
public class CreditsMenu : MonoBehaviour
{
    [SerializeField] private CreditsDataSO creditsData;
    [SerializeField] private TextMeshProUGUI creditsText;
    [SerializeField] private ScrollRect scrollRect;

    [SerializeField] private Color sectionColor = new Color(1f, 0.82f, 0.25f);
    [SerializeField] private Color authorColor = new Color(0.78f, 0.84f, 0.95f);
    [SerializeField] private Color noteColor = new Color(0.7f, 0.7f, 0.7f);

    private void OnEnable()
    {
        Refresh();

        if (scrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    public void Refresh()
    {
        if (creditsText == null || creditsData == null) return;

        string sectionHex = ColorUtility.ToHtmlStringRGB(sectionColor);
        string authorHex = ColorUtility.ToHtmlStringRGB(authorColor);
        string noteHex = ColorUtility.ToHtmlStringRGB(noteColor);

        var builder = new StringBuilder();

        foreach (CreditsDataSO.Section section in creditsData.sections)
        {
            if (section == null || section.entries.Count == 0) continue;

            if (builder.Length > 0) builder.Append('\n');
            builder.Append($"<size=125%><b><color=#{sectionHex}>{section.title}</color></b></size>\n");

            foreach (CreditsDataSO.Entry entry in section.entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.name)) continue;

                builder.Append($"<b>{entry.name}</b>");
                if (!string.IsNullOrWhiteSpace(entry.author))
                    builder.Append($"  <color=#{authorHex}>- {entry.author}</color>");
                builder.Append('\n');

                if (!string.IsNullOrWhiteSpace(entry.note))
                    builder.Append($"<size=75%><color=#{noteHex}>{entry.note}</color></size>\n");
            }
        }

        creditsText.SetText(builder.ToString());
    }
}
