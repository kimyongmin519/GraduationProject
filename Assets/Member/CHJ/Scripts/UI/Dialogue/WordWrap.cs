using TMPro;

namespace Member.CHJ.Scripts.UI.Dialogue
{
    // 낱말 가운데서 줄이 바뀌지 않게 한다. TMP 설정을 켜면 게임의 모든 글자가 바뀐다.
    public class WordWrap : ITextPreprocessor
    {
        public string PreprocessText(string text) => $"<nobr>{text.Replace(" ", "</nobr> <nobr>")}</nobr>";
    }
}
