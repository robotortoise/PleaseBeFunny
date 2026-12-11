using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class BacklogTagFilter : MonoBehaviour
{
    public TMP_Text Target;

    public void SetText(string text)
    {
        Target.text = Regex.Replace(
            text, @"</?(?:shake|wave|wiggle)\b[^>]*>", "",
            RegexOptions.IgnoreCase);
    }
}